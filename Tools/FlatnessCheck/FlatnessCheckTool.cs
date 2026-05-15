using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using Yoga.Common;

using System.Threading.Tasks;
using Yoga.ImageControl;

namespace Yoga.Tools.FlatnessCheck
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
    public class skewsheightParam
    {
        public int id;
        private double minscore = 0;
        private double score = -0.4;
        private double devMax = 0.0;
        private double meanMax = 100;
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

        public double UpValue
        {
            get { return minscore; }
            set { minscore = value; }
        }

        public double Down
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
        public double Mean
        {
            get { return mean; }
            protected set { mean = value; }
        }

        public double Shift2
        {
            get { return devMax; }
            set { devMax = value; }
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
    public  class FlatnessCheckTool : ToolBase, IToolRun, IToolEnable
    {

        #region 字段
        private static string toolType = "平面度检测";

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        public HImage theshowImage;

        private double circRad = 35;
        private double highTail = 0.25;

        public HRegion modelRegion;
        public BindingList<skewsheightParam> listToolParam = new BindingList<skewsheightParam>();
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
        public FlatnessCheckTool(int settingIndex)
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
                settingUnit = new FlatnessCheckUnit(this);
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
//                    for (int i = 0; i < listToolParam.Count; i++)
//                    {
//                        HRegion regionSelect = RegionAffine.SelectObj(i + 1);
//                        findImage = img.ReduceDomain(regionSelect);
                        
//                        HTuple row, col, angle, scale, score, score2=0.0;
//                        findImage.FindScaledShapeModel(shapemodel, 0, 3.14, 0.9, 1.1, listToolParam[i].MinScore, 1, 0.6,
//                            "none", 4, 0.8, out row, out col, out angle, out scale, out score);

//                        if (score.TupleLength() > 0)
//                        {
//                            listToolParam[i].value = Math.Round(score.D, 2);
//                            listToolParam[i].isOk = score >= listToolParam[i].Score ? true : false;
//                            listToolParam[i].row = row.D;
//                            listToolParam[i].col = col.D;
//                            listToolParam[i].phi = angle.D;

//                            HRegion reion = new HRegion();
//                            reion.GenCircle(listToolParam[i].row, listToolParam[i].col, 20);
//                            HTuple rows, cols, grayval;
//                            reion.GetRegionPoints(out rows,out cols);
//                            HOperatorSet.GetGrayval(findImage, rows, cols, out grayval);
//                            listToolParam[i].mean = Math.Round(grayval.TupleMean().D,2);
//                            grayval = grayval.TupleSort();
//                            grayval = grayval.TupleInverse();
//                            int len = grayval.Length;
//                            len = len > 200 ? 200 : len;//最多200个点参与判定
//                            grayval = grayval.TupleSelectRange(0, len);
//                            grayval = grayval.TupleMean();
//                            listToolParam[i].deviation = Math.Round(grayval.D, 2); 
//                            if (!listToolParam[i].isOk && listToolParam[i].value >= listToolParam[i].Score*0.6)
//                            {
//                                if (listToolParam[i].deviation >listToolParam[i].DevMax /*|| listToolParam[i].Mean >= listToolParam[i].MeanMax*/)
//                                {
//                                    listToolParam[i].isOk = true;
//                                }
//                            }
//                            reion.Dispose();
//                        }
//                        else////////////////////////
//                        {
//                            listToolParam[i].isOk = false;
//                            listToolParam[i].value = 0.0;
//                            listToolParam[i].row = 0.0;
//                            listToolParam[i].col = 0.0;
//                            listToolParam[i].phi = 0.0;
//                        }

//                        if (!listToolParam[i].isOk)
//                        {
//                            findImage = findImage.Emphasize(17, 17, 1);
//                            findImage.FindScaledShapeModel(shapemodel, 0, 3.14, 0.9, 1.0, listToolParam[i].MinScore, 1, 0.6,
//"none", 4, 0.75, out row, out col, out angle, out scale, out score);
//                            if (score.TupleLength() > 0)
//                            {
//                                listToolParam[i].value = Math.Round(score.D, 2);
//                                listToolParam[i].isOk = score >= listToolParam[i].Score ? true : false;
//                                //listToolParam[i].row = row.D;
//                                //listToolParam[i].col = col.D;
//                                //listToolParam[i].phi = angle.D;
//                            }
//                            else
//                            {
//                                listToolParam[i].isOk = false;
//                                listToolParam[i].value = 0.0;
//                                listToolParam[i].row = 0.0;
//                                listToolParam[i].col = 0.0;
//                                listToolParam[i].phi = 0.0;
//                            }
//                        }

//                        findImage.Dispose();
//                    }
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

        public  void Run22(HImage image)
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
            for (int i = 0; i < listToolParam.Count; i++)
            {
                //string s = Name;
                this.AllName += "," + this.Name + "-" + (i + 1).ToString();
            }


            FindModels(image);
            int find = listToolParam.ToList().FindIndex(x => (false == x.isOk));
            thematchre = find >= 0 ? false : true;
            HObject ho_ImageReduced = null, ho_ImageSub = null, ho_TMP_Region = null;
            HObject ho_ROI_1 = null, ho_ROI_0 = null, ho_ImageReduced1 = null;

            HTuple hv_Rows = new HTuple(), hv_Columns = new HTuple();
            HTuple hv_gray = new HTuple(), hv_graySorted = new HTuple();
            HTuple hv_Inverted = new HTuple(), hv_mmm = new HTuple(), hv_Inverted2 = new HTuple();
            HTuple hv_Selected = new HTuple(), hv_hightail = new HTuple(), hv_Selected11 = new HTuple();
            HTuple hv_themedian = new HTuple(), hv_thehigh = new HTuple();
            HTuple hv_X12 = new HTuple(), hv_Y12 = new HTuple(), hv_Z12 = new HTuple();
            HTuple hv_ValFitting = new HTuple(), hv_ObjectModel3DOut = new HTuple();
            HTuple hv_Distances = new HTuple(), hv_VisualizationPlaneSize = new HTuple();
            HTuple hv_ObjectModel3D1 = new HTuple();
            HTuple hv_ParFitting = new HTuple();
            HOperatorSet.GenEmptyObj(out ho_ROI_0);

            HOperatorSet.GenEmptyObj(out ho_TMP_Region);
            HOperatorSet.GenEmptyObj(out ho_ROI_1);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            hv_X12.Dispose();
            hv_X12 = new HTuple();

            hv_Y12.Dispose();
            hv_Y12 = new HTuple();

            hv_Z12.Dispose();
            hv_Z12 = new HTuple();
            Util.writelogsss("listToolParamST.Count:"+ listToolParamST.Count.ToString());

            //if (listToolParamST.Count>0)
            //{
            //    for (int i = 0; i < listToolParamST.Count; i++)
            //    {
            //        ho_ROI_1.Dispose();

            //        ho_ROI_1 = RegionAffine.SelectObj(listToolParam.Count + i + 1);
            //        ho_ImageReduced1.Dispose();
            //        HOperatorSet.ReduceDomain(the3DuseImage, ho_ROI_1, out ho_ImageReduced1);
            //        HOperatorSet.GetRegionPoints(ho_ImageReduced1, out hv_Rows, out hv_Columns);
            //        HOperatorSet.GetGrayval(ho_ImageReduced1, hv_Rows, hv_Columns, out hv_gray);
            //        HOperatorSet.TupleSort(hv_gray, out hv_graySorted);
            //        hv_mmm = (((new HTuple(hv_Inverted.TupleLength())) * 0.5)).TupleInt();

            //        HOperatorSet.TupleSelect(hv_Inverted, hv_mmm, out hv_Selected);

            //        hv_X12[i] = listToolParamST[i].col;
            //        hv_Y12[i] = listToolParamST[i].row;
            //        hv_Z12[i] = hv_Selected;
            //    }

            //    hv_ObjectModel3D1.Dispose();
            //    HOperatorSet.GenObjectModel3dFromPoints(hv_X12, hv_Y12, hv_Z12, out hv_ObjectModel3D1);

            //    hv_ParFitting.Dispose();
            //    hv_ParFitting = new HTuple();
            //    hv_ParFitting[0] = "primitive_type";
            //    hv_ParFitting[1] = "fitting_algorithm";
            //    hv_ParFitting[2] = "output_xyz_mapping";
            //    hv_ValFitting.Dispose();
            //    hv_ValFitting = new HTuple();
            //    hv_ValFitting[0] = "cylinder";
            //    hv_ValFitting[1] = "least_squares_huber";
            //    hv_ValFitting[2] = "true";
            //    hv_ObjectModel3DOut.Dispose();
            //    HOperatorSet.FitPrimitivesObjectModel3d(hv_ObjectModel3D1, "primitive_type",
            //        "plane", out hv_ObjectModel3DOut);

            //    hv_X12.Dispose();
            //    hv_X12 = new HTuple();

            //    hv_Y12.Dispose();
            //    hv_Y12 = new HTuple();

            //    hv_Z12.Dispose();
            //    hv_Z12 = new HTuple();
            //}



            for (int i = 0; i < listToolParam.Count; i++)
            {
                ho_ROI_0.Dispose();
                //HOperatorSet.GenCircle(out ho_ROI_0, listToolParam[i].row, listToolParam[i].col, 35);
                if (null != shapemodel && shapemodel.IsInitialized())
                {
                    HOperatorSet.GenCircle(out ho_ROI_0, listToolParam[i].row, listToolParam[i].col, CircRad);

                    ho_TMP_Region.Dispose();
                    HOperatorSet.GenCircle(out ho_TMP_Region, listToolParam[i].row, listToolParam[i].row, CircRad * 0.83);


                    ho_ROI_1.Dispose();
                    HOperatorSet.Difference(ho_ROI_0, ho_TMP_Region, out ho_ROI_1);
                }
                else
                {
                    ho_ROI_1 = RegionAffine.SelectObj(i + 1);

                }

                ho_ImageReduced1.Dispose();
                HOperatorSet.ReduceDomain(the3DuseImage, ho_ROI_1, out ho_ImageReduced1);
                HOperatorSet.GetRegionPoints(ho_ImageReduced1, out hv_Rows, out hv_Columns);
                HOperatorSet.GetGrayval(ho_ImageReduced1, hv_Rows, hv_Columns, out hv_gray);
                HOperatorSet.TupleSort(hv_gray, out hv_graySorted);
                HOperatorSet.TupleInverse(hv_graySorted, out hv_Inverted);
                //hv_mmm = (((new HTuple(hv_Inverted.TupleLength())) * 0.25)).TupleInt();
                hv_mmm = (((new HTuple(hv_Inverted.TupleLength())) * HighTail)).TupleInt();

                HOperatorSet.TupleSelect(hv_Inverted, hv_mmm, out hv_Selected);
                hv_hightail = hv_Selected.Clone();

                hv_X12[i] = listToolParam[i].col;
                hv_Y12[i] = listToolParam[i].row;
                hv_Z12[i] = hv_Selected;


                ////hv_themedian = hv_Inverted.TupleMedian();
                ////hv_themean = hv_Inverted.TupleMean();

                //ho_ROI_0.Dispose();
                //HOperatorSet.GenCircle(out ho_ROI_0, listToolParamST[i].row, listToolParamST[i].col, 40);
                //HRegion regionSelect = RegionAffine.SelectObj(listToolParamST.Count+ i + 1);
                //ho_ImageReduced1.Dispose();
                //HOperatorSet.ReduceDomain(the3DuseImage, regionSelect, out ho_ImageReduced1);
                //HOperatorSet.GetRegionPoints(ho_ImageReduced1, out hv_Rows, out hv_Columns);
                //HOperatorSet.GetGrayval(ho_ImageReduced1, hv_Rows, hv_Columns, out hv_gray);
                //if(hv_gray.Length>0)
                //{
                //    hv_themedian = hv_gray.TupleMedian();
                //    hv_thehigh = hv_hightail - hv_themedian;

                //}
                //else
                //{
                //    hv_themedian = 99;
                //    hv_thehigh = 99;
                //}
                ////hv_themedian = hv_gray.TupleMedian();
                //listToolParamST[i].value = Math.Round(hv_thehigh.D, 3);
                //listToolParamST[i].hightail = Math.Round(hv_hightail.D, 3);
                //listToolParamST[i].mean = Math.Round(hv_themedian.D, 3);

                //double THESUB = listToolParamST[i].value - listToolParamST[i].Score;
                //if (THESUB < listToolParamST[i].Min|| THESUB > listToolParamST[i].Max)
                //{
                //    listToolParamST[i].isOk = false;
                //}
                //else
                //{
                //    listToolParamST[i].isOk = true;

                //}

            }

            hv_ObjectModel3D1.Dispose();
            HOperatorSet.GenObjectModel3dFromPoints(hv_X12, hv_Y12, hv_Z12, out hv_ObjectModel3D1);

            hv_ParFitting.Dispose();
            hv_ParFitting = new HTuple();
            hv_ParFitting[0] = "primitive_type";
            hv_ParFitting[1] = "fitting_algorithm";
            hv_ParFitting[2] = "output_xyz_mapping";
            hv_ValFitting.Dispose();
            hv_ValFitting = new HTuple();
            hv_ValFitting[0] = "cylinder";
            hv_ValFitting[1] = "least_squares_huber";
            hv_ValFitting[2] = "true";
            //if(listToolParamST.Count<1)
            {

            }
            hv_ObjectModel3DOut.Dispose();
            HOperatorSet.FitPrimitivesObjectModel3d(hv_ObjectModel3D1, "primitive_type",
                "plane", out hv_ObjectModel3DOut);

            HOperatorSet.DistanceObjectModel3d(hv_ObjectModel3D1, hv_ObjectModel3DOut,
                new HTuple(), 0, "signed_distances", "true");

            hv_Distances.Dispose();
            HOperatorSet.GetObjectModel3dParams(hv_ObjectModel3D1, "&distance", out hv_Distances);
            hv_graySorted.Dispose();
            for (int i = 0; i < listToolParam.Count; i++)
            {
                hv_Distances[i] = -hv_Distances[i] + listToolParam[i].Shift2;
            }
            HOperatorSet.TupleSort(hv_Distances, out hv_graySorted);
            hv_Inverted2.Dispose();
            HOperatorSet.TupleSelect(hv_graySorted, 0, out hv_Selected11);

            HOperatorSet.TupleInverse(hv_graySorted, out hv_Inverted2);
            HOperatorSet.TupleSelect(hv_Inverted2, 0, out hv_Selected);
            for (int i = 0; i < listToolParam.Count; i++)
            {
                listToolParam[i].mean = Math.Round(hv_Distances[i].D, 3);
                listToolParam[i].hightail = Math.Round(hv_Z12[i].D, 3);

                listToolParam[i].value = Math.Round(hv_Distances[i].D, 3) - Math.Round(hv_Selected.D, 3);

                double THESUB = listToolParam[i].value;
                if (THESUB < listToolParam[i].Down || THESUB > listToolParam[i].UpValue)
                {
                    listToolParam[i].isOk = false;
                }
                else
                {
                    listToolParam[i].isOk = true;

                }
            }


            Result = "";
            //BlobParam [] blolarry =  listBlobParam.ToArray();
            find = listToolParam.ToList().FindIndex(x => (false == x.isOk));
            bool theree = find >= 0 ? false : true;

            this.IsOk = this.isRealOk = theree & thematchre;

            Target = "";
            MaxLimit = "";
            MinLimit = "";
            this.Standar = "";
            for (int i = 0; i < listToolParam.Count; i++)
            {
                this.Result += "," + listToolParam[i].value.ToString();
                int beokif = 1;
                if (listToolParam[i].IsOK)
                    beokif = 0;
                this.Target += "," + beokif.ToString();
                this.MaxLimit += "," + listToolParam[i].Shift2.ToString();
                this.MinLimit += "," + listToolParam[i].UpValue.ToString();
                this.Standar += "," + listToolParam[i].Down.ToString();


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
            for (int i = 0; i < listToolParam.Count; i++)
            {
                //string s = Name;
                this.AllName += "," + this.Name + "-" + (i + 1).ToString();
            }


            FindModels(image);
            int find = listToolParam.ToList().FindIndex(x => (false == x.isOk));
            thematchre = find >= 0 ? false : true;
            HObject ho_ImageReduced = null, ho_ImageSub = null, ho_TMP_Region = null;
            HObject ho_ROI_1 = null, ho_ROI_0 = null, ho_ImageReduced1 = null;

            HTuple hv_Rows = new HTuple(), hv_Columns = new HTuple();
            HTuple hv_gray = new HTuple(), hv_graySorted = new HTuple();
            HTuple hv_Inverted = new HTuple(), hv_mmm = new HTuple(), hv_Inverted2 = new HTuple();
            HTuple hv_Selected = new HTuple(), hv_hightail = new HTuple(), hv_Selected11 = new HTuple();
            HTuple hv_themedian = new HTuple(), hv_thehigh = new HTuple();
            HTuple hv_X12 = new HTuple(), hv_Y12 = new HTuple(), hv_Z12 = new HTuple();
            HTuple hv_X22 = new HTuple(), hv_Y22 = new HTuple(), hv_Z22 = new HTuple();
            HTuple hv_GenParamValue = new HTuple();
            HTuple hv_ObjectModel3DPlane1 = new HTuple();

            HTuple hv_ValFitting = new HTuple(), hv_ObjectModel3DOut = new HTuple();
            HTuple hv_Distances = new HTuple(), hv_VisualizationPlaneSize = new HTuple();
            HTuple hv_ObjectModel3D1 = new HTuple();
            HTuple hv_ObjectModel3D2 = new HTuple();
            HTuple thearea = new HTuple(), therow = new HTuple(), thecol = new HTuple();

            HTuple hv_ParFitting = new HTuple();
            HOperatorSet.GenEmptyObj(out ho_ROI_0);

            HOperatorSet.GenEmptyObj(out ho_TMP_Region);
            HOperatorSet.GenEmptyObj(out ho_ROI_1);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
            hv_X12.Dispose();
            hv_X12 = new HTuple();

            hv_Y12.Dispose();
            hv_Y12 = new HTuple();

            hv_Z12.Dispose();
            hv_Z12 = new HTuple();

            Util.writelogsss("listToolParamST.Count:" + listToolParamST.Count.ToString());

            if (listToolParamST.Count > 0)
            {
                hv_X22.Dispose();
                hv_X22 = new HTuple();

                hv_Y22.Dispose();
                hv_Y22 = new HTuple();

                hv_Z22.Dispose();
                hv_Z22 = new HTuple();
                for (int i = 0; i < listToolParamST.Count; i++)
                {
                    ho_ROI_1.Dispose();

                    ho_ROI_1 = RegionAffine.SelectObj(listToolParam.Count + i + 1);

                    ho_ImageReduced1.Dispose();
                    HOperatorSet.ReduceDomain(the3DuseImage, ho_ROI_1, out ho_ImageReduced1);
                    HOperatorSet.GetRegionPoints(ho_ImageReduced1, out hv_Rows, out hv_Columns);
                    HOperatorSet.GetGrayval(ho_ImageReduced1, hv_Rows, hv_Columns, out hv_gray);
                    HOperatorSet.TupleSort(hv_gray, out hv_graySorted);
                    hv_mmm = (((new HTuple(hv_graySorted.TupleLength())) * 0.5)).TupleInt();
                    //Util.writelogsss("hv_mmm:" + listToolParamST.Count.ToString());

                    HOperatorSet.TupleSelect(hv_graySorted, hv_mmm, out hv_Selected);

                    HOperatorSet.AreaCenter(ho_ROI_1, out thearea, out therow, out thecol);

                    //hv_X22[i] = listToolParamST[i].col;
                    //hv_Y22[i] = listToolParamST[i].row;

                    hv_X22[i] = thecol;
                    hv_Y22[i] = therow;

                    hv_Z22[i] = hv_Selected;
                    Util.writelogsss("hv_X22[i]:" + listToolParamST[i].col.ToString()+ "---hv_Y22[i]:" + listToolParamST[i].row.ToString());

                    listToolParamST[i].hightail = Math.Round(hv_Z22[i].D, 3);

                }

                hv_ObjectModel3D2.Dispose();
                HOperatorSet.GenObjectModel3dFromPoints(hv_X22, hv_Y22, hv_Z22, out hv_ObjectModel3D2);


                hv_ObjectModel3DPlane1.Dispose();
                //HOperatorSet.FitPrimitivesObjectModel3d(hv_ObjectModel3D2, "primitive_type","plane", out hv_ObjectModel3DOut);
                HOperatorSet.FitPrimitivesObjectModel3d(hv_ObjectModel3D2, "primitive_type", "plane", out hv_ObjectModel3DPlane1);
                hv_GenParamValue.Dispose();
                HOperatorSet.GetObjectModel3dParams(hv_ObjectModel3DPlane1, "primitive_pose", out hv_GenParamValue);
                hv_ObjectModel3DOut.Dispose();
                HOperatorSet.GenPlaneObjectModel3d(hv_GenParamValue, new HTuple(), new HTuple(), out hv_ObjectModel3DOut);

                //hv_X12.Dispose();
                //hv_X12 = new HTuple();

                //hv_Y12.Dispose();
                //hv_Y12 = new HTuple();

                //hv_Z12.Dispose();
                //hv_Z12 = new HTuple();
            }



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
                HOperatorSet.GetRegionPoints(ho_ImageReduced1, out hv_Rows, out hv_Columns);
                HOperatorSet.GetGrayval(ho_ImageReduced1, hv_Rows, hv_Columns, out hv_gray);
                HOperatorSet.TupleSort(hv_gray, out hv_graySorted);
                HOperatorSet.TupleInverse(hv_graySorted, out hv_Inverted);
                //hv_mmm = (((new HTuple(hv_Inverted.TupleLength())) * 0.25)).TupleInt();
                hv_mmm = (((new HTuple(hv_Inverted.TupleLength())) * HighTail)).TupleInt();

                HOperatorSet.TupleSelect(hv_Inverted, hv_mmm, out hv_Selected);
                hv_hightail = hv_Selected.Clone();

                hv_X12[i] = listToolParam[i].col;
                hv_Y12[i] = listToolParam[i].row;
                hv_Z12[i] = hv_Selected;


                ////hv_themedian = hv_Inverted.TupleMedian();
                ////hv_themean = hv_Inverted.TupleMean();

                //ho_ROI_0.Dispose();
                //HOperatorSet.GenCircle(out ho_ROI_0, listToolParamST[i].row, listToolParamST[i].col, 40);
                //HRegion regionSelect = RegionAffine.SelectObj(listToolParamST.Count+ i + 1);
                //ho_ImageReduced1.Dispose();
                //HOperatorSet.ReduceDomain(the3DuseImage, regionSelect, out ho_ImageReduced1);
                //HOperatorSet.GetRegionPoints(ho_ImageReduced1, out hv_Rows, out hv_Columns);
                //HOperatorSet.GetGrayval(ho_ImageReduced1, hv_Rows, hv_Columns, out hv_gray);
                //if(hv_gray.Length>0)
                //{
                //    hv_themedian = hv_gray.TupleMedian();
                //    hv_thehigh = hv_hightail - hv_themedian;

                //}
                //else
                //{
                //    hv_themedian = 99;
                //    hv_thehigh = 99;
                //}
                ////hv_themedian = hv_gray.TupleMedian();
                //listToolParamST[i].value = Math.Round(hv_thehigh.D, 3);
                //listToolParamST[i].hightail = Math.Round(hv_hightail.D, 3);
                //listToolParamST[i].mean = Math.Round(hv_themedian.D, 3);

                //double THESUB = listToolParamST[i].value - listToolParamST[i].Score;
                //if (THESUB < listToolParamST[i].Min|| THESUB > listToolParamST[i].Max)
                //{
                //    listToolParamST[i].isOk = false;
                //}
                //else
                //{
                //    listToolParamST[i].isOk = true;

                //}

            }

            hv_ObjectModel3D1.Dispose();
            HOperatorSet.GenObjectModel3dFromPoints(hv_X12, hv_Y12, hv_Z12, out hv_ObjectModel3D1);
            hv_ParFitting.Dispose();
            hv_ParFitting = new HTuple();
            hv_ParFitting[0] = "primitive_type";
            hv_ParFitting[1] = "fitting_algorithm";
            hv_ParFitting[2] = "output_xyz_mapping";
            hv_ValFitting.Dispose();
            hv_ValFitting = new HTuple();
            hv_ValFitting[0] = "cylinder";
            hv_ValFitting[1] = "least_squares_huber";
            hv_ValFitting[2] = "true";
            //hv_ObjectModel3DOut.Dispose();
            //HOperatorSet.FitPrimitivesObjectModel3d(hv_ObjectModel3D1, "primitive_type",
            //    "plane", out hv_ObjectModel3DOut);

            if (listToolParamST.Count < 1)
            {
                hv_ObjectModel3DOut.Dispose();
                HOperatorSet.FitPrimitivesObjectModel3d(hv_ObjectModel3D1, "primitive_type","plane", out hv_ObjectModel3DOut);
            }




            HOperatorSet.DistanceObjectModel3d(hv_ObjectModel3D1, hv_ObjectModel3DOut,
                new HTuple(), 0, "signed_distances", "true");

            hv_Distances.Dispose();
            HOperatorSet.GetObjectModel3dParams(hv_ObjectModel3D1, "&distance", out hv_Distances);
            hv_graySorted.Dispose();
            for (int i = 0; i < listToolParam.Count; i++)
            {
                hv_Distances[i] = -Math.Round(hv_Distances[i].D, 3) + listToolParam[i].Shift2;
            }
            HOperatorSet.TupleSort(hv_Distances, out hv_graySorted);
            hv_Inverted2.Dispose();
            HOperatorSet.TupleSelect(hv_graySorted, 0, out hv_Selected11);

            HOperatorSet.TupleInverse(hv_graySorted, out hv_Inverted2);
            HOperatorSet.TupleSelect(hv_Inverted2, 0, out hv_Selected);
            for (int i = 0; i < listToolParam.Count; i++)
            {
                listToolParam[i].mean = Math.Round(hv_Distances[i].D, 3);
                listToolParam[i].hightail = Math.Round(hv_Z12[i].D, 3);
                if(listToolParamST.Count < 1)
                {
                    listToolParam[i].value = Math.Round(hv_Distances[i].D, 3) - Math.Round(hv_Selected.D, 3);

                }
                else
                    listToolParam[i].value = Math.Round(hv_Distances[i].D, 3);

                double THESUB = listToolParam[i].value;
                if ((THESUB < listToolParam[i].Down)|| (THESUB > listToolParam[i].UpValue))
                {
                    listToolParam[i].isOk = false;
                }
                else
                {
                    listToolParam[i].isOk = true;

                }
            }


            Result = "";
            //BlobParam [] blolarry =  listBlobParam.ToArray();
            find = listToolParam.ToList().FindIndex(x => (false == x.isOk));
            bool theree = find >= 0 ? false : true;

            this.IsOk = this.isRealOk = theree & thematchre;

            Target = "";
            MaxLimit = "";
            MinLimit = "";
            this.Standar = "";
            for (int i = 0; i < listToolParam.Count; i++)
            {
                this.Result += "," + listToolParam[i].value.ToString();
                int beokif = 1;
                if (listToolParam[i].IsOK)
                    beokif = 0;
                this.Target += "," + beokif.ToString();
                this.MaxLimit += "," + listToolParam[i].Shift2.ToString();
                this.MinLimit += "," + listToolParam[i].UpValue.ToString();
                this.Standar += "," + listToolParam[i].Down.ToString();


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



        public void MatchRun(HImage image)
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
                    string color = listToolParam[i].IsOK ? "blue" : "red";

                    HRegion obj = RegionAffine.SelectObj(i + 1);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");

                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                    viewCtrl.AddIconicVar(obj);


                    color = (listToolParam[i].IsOK) ? "blue" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);

                    if (listToolParam[i].IsOK)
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

                    color = (listToolParam[i].IsOK) ? "#FFAA00" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    if (!betest)
                    {

                        if (count > 1) s = Name + "-" + (i + 1).ToString() + ":" + listToolParam[i].Value.ToString("f3");

                        color = (listToolParam[i].IsOK) ? "#FFAA00" : "red";
                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);

                        color = listToolParam[i].IsOK ? "blue" : "red";

                        HRegion objst = RegionAffine.SelectObj(i + 1);
                        //HRegion objst = RegionAffine.SelectObj(i + 1);

                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");

                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                        viewCtrl.AddIconicVar(objst);
                        if (listToolParam[i].IsOK)
                        {
                            HObject cross;
                            HOperatorSet.GenCrossContourXld(out cross, listToolParam[i].row, listToolParam[i].col, 80, listToolParam[i].phi);
                            viewCtrl.AddIconicVar(cross);
                        }
                        color = (listToolParam[i].IsOK && listToolParam[i].IsOK) ? "#FFAA00" : "red";
                    }
   
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);


                    int sizeee = 10;
                    sizeee = listToolParam[i].IsOK ? 7 : 10;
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
