using System;
using System.Linq;
using HalconDotNet;
using Yoga.ImageControl;
using Yoga.Tools.Matching;
using Yoga.Common;
using System.Runtime.Serialization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Generic;
using Yoga.Tools.Metrology;
using System.Windows.Forms;

namespace Yoga.Tools.FitMark
{ 
    [Serializable]
    public class FitMarkTool : ToolBase, /*IToolEnable,*/ IToolRun
    {
        #region 字段
        [NonSerialized]
        public const string FIT_SHAPE= "fit_shape_model";
        [NonSerialized]
        public const string FIT_CORNER_POINT = "fit_corner_point";
        [NonSerialized]
        public const string FIT_CIRCLE = "fit_circle";

        [NonSerialized]
        public const string FIT_LINE= "fit_Line";

        [NonSerialized]
        public const string FIT_ARC = "fit_Arc";


        [NonSerialized]
        public const string FIT_CIRCLE2 = "fit_two_circle";

        [NonSerialized]
        public const string FIT_LEFT_UP = "fit_left_up";
        [NonSerialized]
        public const string FIT_RIGHT_UP = "fit_right_up";
        [NonSerialized]
        public const string FIT_LEFT_DOWN = "fit_left_down";
        [NonSerialized]
        public const string FIT_RIGHT_DOWN = "fit_right_down";

        [NonSerialized]
        public HTuple hv_row11 = 0;
        [NonSerialized]
        public HTuple hv_col11 = 0;
        [NonSerialized]
        public HTuple hv_row12 = 0;
        [NonSerialized]
        public HTuple hv_col12 = 0;
        [NonSerialized]
        public HTuple hv_resultR1 = 0;
        [NonSerialized]
        public HTuple hv_resultC1 = 0;

        public string  lineFrom;
        private static string toolType = "几何查找";
        private string fitMarkType = "查找模板";
        private string fitCornerType = "查找右上角";
        private string polarity = "dark_on_light";
        private int startIndex = 0;
        //private int length = 30;
        private bool bUseCalib=false;
        private bool bGetLineIntersection=false;
        private bool bFitMidPoint;
        private string fitMidPointFrom;
        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        private HRegion modelRegion = new HRegion();
        public MetrologyParam Param = new MetrologyParam();

        [NonSerialized]
        private int minArea = 2000;

        [NonSerialized]
        public HTuple hMidPntRow;
        public HTuple hMidPntCol;

        [NonSerialized]
        public HImage TrainMapedImage= new HImage();

        [NonSerialized]
        HHomMat2D mat2dMatching;

        public HRegion ModelRegion
        {
            get { return modelRegion; }
            set { modelRegion = value; }
        }
        #endregion
        [NonSerialized]
        HObject ho_Line1, ho_Line2, ho_cross, ho_Circle;
        public HObject ho_regions1, ho_regions2;

        #region 属性
        /// <summary>
        /// 条码类型
        /// </summary>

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

        public  string FitMarkType
        {
            get
            {
                return fitMarkType;
            }
            set
            {
                fitMarkType = value;
            }
        }
        public string FitCornerType
        {
            get
            {
                return fitCornerType;
            }
            set
            {
                fitCornerType = value;
            }
        }

        public bool IsUseCalib
        {
            get
            {
                return bUseCalib;
            }
            set
            {
                bUseCalib = value;
            }
        }
        public bool IsGetLineIntersection
        {
            get
            {
                return bGetLineIntersection;
            }
            set
            {
                bGetLineIntersection = value;
            }
        }
        public int StartIndex
        {
            get
            {
                return startIndex;
            }

            set
            {
                startIndex = value;
            }
        }
        public string Polarity
        {
            get
            {
                return polarity;
            }

            set
            {
                polarity = value;
            }
        }
        public int MinArea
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
        public bool IsFitMidPnt
        {
            get { return bFitMidPoint; }
            set { bFitMidPoint = value; }
        }
        public string FitMidPointFrom
        {
            get { return fitMidPointFrom; }
            set { fitMidPointFrom = value; }
        }
        #endregion
        public void SetNumInstances(int val)
        {

            Param.NumInstances = val;
        }

        /// <summary>高斯平滑参数设置
        /// 
        /// </summary>
        /// <param name="val"></param>
        public void SetSigma(double val)
        {

            Param.Sigma = val;
           
        }
        /// <summary>
        /// 明暗变化设置
        /// </summary>
        /// <param name="val"></param>
        public void SetTransition(string val)
        {
            Param.Transition = val;
        }

        /// <summary>
        /// 点数选择
        /// </summary>
        /// <param name="val"></param>
        public void SetMeasureSelect(string val)
        {
            Param.MeasureSelect = val;
        }
        //最小分数设置
        public void SetMinScore(double val)
        {
            //if (ActivedRoiIndex == -1)
            //    return;
            //ParamList[ActivedRoiIndex].MinScore = val;
            //CreateMetrologyModel();
        }
        /// <summary>
        /// 设置测量矩形长度1
        /// </summary>
        /// <param name="val"></param>
        public void SetMeasureLength1(double val)
        {
            Param.Length1 = val;
        }

        /// <summary>
        /// 设置测量矩形长度2
        /// </summary>
        /// <param name="val"></param>
        public void SetMeasureLength2(double val)
        {
            Param.Length2 = val;
        }

        public void SetNumMeasures(int val)
        {
            Param.NumMeasures = val;
        }
        /// <summary>设置最小边缘灰度值幅度
        /// 
        /// </summary>
        /// <param name="val"></param>
        public void SetMinEdgeAmpl(double val)
        {
            Param.Threshold = val;
        }


        public FitMarkTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
            Param.Sigma = 0.4;
            Param.Threshold = 20;
            Param.Length1 = 200;
            Param.Length2 =15;
            Param.NumMeasures = 60;
            Param.Transition = MetrologyParam.TRANSITION_POSTTIVE;
            Param.MeasureSelect = MetrologyParam.SELECT_ALL;
            TrainMapedImage.GenEmptyObj();
        }

        public bool  FindMark(HImage image,bool useMatching= false)
        {
            //Util.Notify("FindMark");
            if (ModelRegion == null)
                return false;
            HObject hFindImage;
            if (null == TestImage)
            {
                base.TestImage = image;
            }
            if (ModelRegion == null || ModelRegion.IsInitialized() == false)
            {
                hFindImage = testImage.CopyImage();
                RegionAffine = null;
            }
            else
            {
                if (useMatching && testImage != TrainImage)
                {
                    IMatching matchingTool = mat2dManger.MatchingTool;
                    mat2dMatching = matchingTool.RefImageToTestImage();

                    if (matchingTool != null && mat2dMatching != null)
                    {
                        RegionAffine = ModelRegion.AffineTransRegion(mat2dMatching, "nearest_neighbor");
                        mat2dMatching = matchingTool.TestimageToRefImage();
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    RegionAffine = ModelRegion;
//                     Util.Notify("ModelRegion.Clone!!!!!!");
                }
            }

            matchRow = matchCol  = defaultXY;
            if(null!= ho_regions1) ho_regions1.Dispose();
            if (null != ho_regions2)  ho_regions2.Dispose();
            if (null != ho_Line1) ho_Line1.Dispose();
            if (null != ho_Line2) ho_Line2.Dispose();
            if (null != ho_cross) ho_cross.Dispose();
            //
            hFindImage = new HObject(image);

            HTuple hv_cornerC = 0, hv_cornerR = 0, hv_resultR2 = 0, hv_resultC2 = 0;
            HTuple hv_interR = 0.0, hv_interC = 0.0, hv_radius = 0.0;

            HObject imageReduced, thresRegion, regionFillup, connectedRegions, selectRegions;
            HTuple usedThreshold;
            HTuple  angle = 0.0;

            if (FIT_LINE == FitMarkType)
            {
                HTuple row1, col1, row2, col2;
                RegionAffine.SmallestRectangle1(out row1, out col1, out row2,out col2);
                HDevelopExport.rake(hFindImage, out ho_regions1, Param.NumMeasures, Param.Length1, Param.Length2, 
                    Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, row1, col1, row2, col2, out hv_resultR1, out hv_resultC1);
                int len11 = hv_resultR1.TupleLength();
                if (hv_resultR1.TupleLength() > 0)
                {
                    HObject hcross1;
                    HOperatorSet.GenCrossContourXld(out hcross1, hv_resultR1, hv_resultC1, 26, 0.0);
                    HDevelopExport.pts_to_best_line(out ho_Line1, hv_resultR1, hv_resultC1, len11, out hv_row11, out hv_col11, out hv_row12, out hv_col12);

                    if ((hv_row12 - hv_row11).TupleAbs() > (hv_col12 - hv_col11).TupleAbs())
                    {
                        HOperatorSet.AngleLx(hv_row12, hv_col12, hv_row11, hv_col11, out angle);
                    }
                    else HOperatorSet.AngleLx(hv_row11, hv_col11, hv_row12, hv_col12, out angle);

                    HOperatorSet.TupleDeg(angle, out angle);

                    matchPhi = angle;
                    Util.Notify(Name.ToString() + "找边θ=" + len11.ToString() + "/" + matchPhi.D.ToString("f3") + "/" + hv_row11.D.ToString("f2") + "/" + hv_col11.D.ToString("f2") + "/" + hv_row12.D.ToString("f2") + "/" + hv_col12.D.ToString("f2"));


                    if (IsUseCalib && hom9PMat2D.TupleLength()>0)
                    {
                        HTuple qx, qy;
                        HObject ho_tempLine;
                        HOperatorSet.AffineTransPoint2d(hom9PMat2D, hv_resultR1, hv_resultC1, out qx, out qy);
                        HDevelopExport.pts_to_best_line(out ho_tempLine, qx, qy, len11, out hv_row11, out hv_col11, out hv_row12, out hv_col12);
                    }


                    matchRow = matchCol = 0.0;
                    if(IsGetLineIntersection)//拟合交点
                    {
                        FitMarkTool fit1 = ToolsFactory.ToolsDic[SettingIndex].ToList().Find(x =>(lineFrom== x.Name)) as FitMarkTool;
                        
                        if (null != fit1)
                        {
                            if (testImage == TrainImage)
                            {
                                fit1.Run(image);
                            }

                            HTuple isPara = new HTuple();
                            HOperatorSet.IntersectionLl(fit1.hv_row11, fit1.hv_col11, fit1.hv_row12, fit1.hv_col12, hv_row11, hv_col11, hv_row12, hv_col12, out hv_interR, out hv_interC, out isPara);

                            if (hv_interR.TupleLength() > 0)
                            {
                                matchRow = hv_interR;
                                matchCol = hv_interC;
                                Util.Notify(Name.ToString() + "线交点:" + matchRow.D.ToString("f2") + "/" + matchCol.D.ToString("f2") );
                            }
                        }
                    }
                }
                else
                {
                    matchPhi = defaultPhi;
                    return false;
                }
                return true;
            }


            HOperatorSet.ReduceDomain(hFindImage, RegionAffine, out imageReduced);
            string lightDark = "light";
            if (Polarity != "light_on_dark")
            {
                lightDark = "dark";
            }

            HDevelopExport hDpExport = new HDevelopExport();

            HOperatorSet.BinaryThreshold(imageReduced, out thresRegion, "max_separability", lightDark, out usedThreshold);
            HOperatorSet.FillUp(thresRegion, out regionFillup);
            HOperatorSet.Connection(regionFillup, out connectedRegions);
            HOperatorSet.SelectShapeStd(connectedRegions, out selectRegions, "max_area", 70);
            HTuple number;
            HOperatorSet.CountObj(selectRegions, out number);
            if(number.TupleLength() ==0)
            {
                return false;
            }

            HTuple row, col, phi, len1, len2, radius;
            HTuple hv_row21=0, hv_col21=0, hv_row22=0, hv_col22=0;
            HTuple isParallel, hv_arctype;

            switch (FitMarkType)
            {
                case FIT_CORNER_POINT:
                    {
                        HOperatorSet.SmallestRectangle2(selectRegions, out row, out col, out phi, out len1, out len2);
                        //HDevelopExport.circle_corner_point(row, col, phi, out hv_cornerR, out hv_cornerC);
                        HDevelopExport.rectangle_corner_point(row, col, phi, len1, len2, out hv_cornerR, out hv_cornerC);
                        switch (FitCornerType)
                        {
                            case FIT_LEFT_UP:
                                HDevelopExport.rake(imageReduced, out ho_regions1, Param.NumMeasures, Param.Length1, Param.Length2, Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, hv_cornerR[0], hv_cornerC[0], hv_cornerR[1], hv_cornerC[1], out hv_resultR1, out hv_resultC1);
                                HDevelopExport.rake(imageReduced, out ho_regions2, Param.NumMeasures, Param.Length1, Param.Length2, Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, hv_cornerR[3], hv_cornerC[3], hv_cornerR[0], hv_cornerC[0], out hv_resultR2, out hv_resultC2);

                                break;
                            case FIT_RIGHT_UP:
                                HDevelopExport.rake(imageReduced, out ho_regions1, Param.NumMeasures, Param.Length1, Param.Length2, Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, hv_cornerR[0], hv_cornerC[0], hv_cornerR[1], hv_cornerC[1], out hv_resultR1, out hv_resultC1);
                                HDevelopExport.rake(imageReduced, out ho_regions2, Param.NumMeasures, Param.Length1, Param.Length2, Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, hv_cornerR[1], hv_cornerC[1], hv_cornerR[2], hv_cornerC[2], out hv_resultR2, out hv_resultC2);
                                break;
                            case FIT_LEFT_DOWN:
                                HDevelopExport.rake(imageReduced, out ho_regions1, Param.NumMeasures, Param.Length1, Param.Length2, Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, hv_cornerR[2], hv_cornerC[2], hv_cornerR[3], hv_cornerC[3], out hv_resultR1, out hv_resultC1);
                                HDevelopExport.rake(imageReduced, out ho_regions2, Param.NumMeasures, Param.Length1, Param.Length2, Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, hv_cornerR[3], hv_cornerC[3], hv_cornerR[0], hv_cornerC[0], out hv_resultR2, out hv_resultC2);

                                break;
                            case FIT_RIGHT_DOWN:
                                HDevelopExport.rake(imageReduced, out ho_regions1, Param.NumMeasures, Param.Length1, Param.Length2, Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, hv_cornerR[2], hv_cornerC[2], hv_cornerR[3], hv_cornerC[3], out hv_resultR1, out hv_resultC1);
                                HDevelopExport.rake(imageReduced, out ho_regions2, Param.NumMeasures, Param.Length1, Param.Length2, Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, hv_cornerR[1], hv_cornerC[1], hv_cornerR[2], hv_cornerC[2], out hv_resultR2, out hv_resultC2);
                                break;
                        }

                        int len11 = hv_resultR1.TupleLength();
                        int len22 = hv_resultR2.TupleLength();
                        if (ho_Line1 != null && ho_Line1.IsInitialized())
                            ho_Line1.Dispose();
                        if (ho_Line2 != null && ho_Line2.IsInitialized())
                            ho_Line2.Dispose();
                        if (len1 > 0)
                        {
                            HDevelopExport.pts_to_best_line(out ho_Line1, hv_resultR1, hv_resultC1, len11 , out hv_row11, out hv_col11, out hv_row12, out hv_col12);
                        }
                        if (len2 > 0)
                        {
                            HDevelopExport.pts_to_best_line(out ho_Line2, hv_resultR2, hv_resultC2, len22 , out hv_row21, out hv_col21, out hv_row22, out hv_col22);
                        }

                        if (hv_row21.D > 0.0 && hv_row11.D > 0.0)
                        {
                            HOperatorSet.IntersectionLl(hv_row11, hv_col11, hv_row12, hv_col12, hv_row21, hv_col21, hv_row22, hv_col22, out hv_interR, out hv_interC, out isParallel);
                            if (FIT_LEFT_UP == FitCornerType || FIT_RIGHT_UP == FitCornerType)
                            {
                                HOperatorSet.AngleLx(hv_row11, hv_col11, hv_row12, hv_col12, out angle);
                            }
                            else
                            {
                                HOperatorSet.AngleLx(hv_row12, hv_col12, hv_row11, hv_col11, out angle);
                            }
                            HOperatorSet.GenCrossContourXld(out ho_cross, hv_interR, hv_interC, 36, angle);
                        }

                        matchRow = hv_interR;
                        matchCol = hv_interC;
                        matchPhi = angle;

                        if (IsFitMidPnt)
                        {
                            FitMarkTool fit1 = ToolsFactory.ToolsDic[SettingIndex].ToList().Find(x => (fitMidPointFrom == x.Name)) as FitMarkTool;
                            if (testImage == TrainImage)
                            {
                                fit1.Run(image);
                            }

                            hMidPntRow = (fit1.matchRow + matchRow) / 2.0;
                            hMidPntCol = (fit1.matchCol + matchCol) / 2.0;
                            //HOperatorSet.AngleLx(fit1.matchRow, fit1.matchCol, matchRow, matchCol, out angle);
                            HOperatorSet.AngleLx(matchRow, matchCol, fit1.matchRow, fit1.matchCol, out angle);

                            matchRow = hMidPntRow;
                            matchCol = hMidPntCol;
                            matchPhi = angle;
                        }

                    }
                    break;

                case FIT_CIRCLE:
                    HOperatorSet.SmallestCircle(selectRegions, out row, out col, out radius);
                    HDevelopExport.circle_corner_point(row, col, radius, out hv_cornerR, out hv_cornerC);
                    HDevelopExport.spoke(imageReduced, out ho_regions1, Param.NumMeasures, Param.Length1, Param.Length2, Param.Sigma, Param.Threshold, Param.Transition, Param.MeasureSelect, hv_cornerR, hv_cornerC, "inner", out hv_resultR1, out hv_resultC1, out hv_arctype);
                    if (ho_Circle != null && ho_Circle.IsInitialized())
                        ho_Circle.Dispose();
                    if (hv_resultR1.TupleLength() > 0)
                    {
                        HDevelopExport.pts_to_best_circle(out ho_Circle, hv_resultR1, hv_resultC1, Param.NumMeasures, "circle", out hv_interR, out hv_interC, out hv_radius);
                        HOperatorSet.GenCrossContourXld(out ho_cross, hv_interR, hv_interC, 36, 0.0);
                        matchRow = hv_interR;
                        matchCol = hv_interC;
                        matchPhi = defaultPhi;
                        Util.Notify("找圆R=" + matchRow.D.ToString("f2") + " C=" + matchCol.D.ToString("f2") + "Radius=" + hv_radius.D.ToString("f2"));
                        if (defaultXY == matchRow) return false;

                        if (IsUseCalib && hom9PMat2D.TupleLength() > 0)
                        {
                            HTuple qx, qy;
                            HOperatorSet.AffineTransPoint2d(hom9PMat2D, matchRow, matchCol, out qx, out qy);
                            matchRow = qx;
                            matchCol = qy;
                        }
                        if (IsFitMidPnt)
                        {
                            FitMarkTool fit1 = ToolsFactory.ToolsDic[SettingIndex].ToList().Find(x => (fitMidPointFrom == x.Name)) as FitMarkTool;
                            if (testImage == TrainImage)
                            {
                                fit1.Run(image);
                            }

                            hMidPntRow = (fit1.matchRow + matchRow) / 2.0;
                            hMidPntCol = (fit1.matchCol + matchCol) / 2.0;
                            //HOperatorSet.AngleLx(fit1.matchRow, fit1.matchCol, matchRow, matchCol, out angle);
                            HOperatorSet.AngleLx(matchRow, matchCol, fit1.matchRow, fit1.matchCol, out angle);

                            matchRow = hMidPntRow;
                            matchCol = hMidPntCol;
                            matchPhi = angle;
                        }
                    }
                    else
                    {
                        matchRow = defaultXY;
                        matchCol = defaultXY;
                        matchPhi = defaultPhi;
                        return false;
                    }
                    break;
                case FIT_LINE:
                    break;
                case FIT_SHAPE:
                    break;
            }

            //Util.Notify("FindMark Finish!!");
            return true;
        }


        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit==null)
            {
                settingUnit = new FitMarkTool1Unit(this);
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
            IsOk = FindMark(image,mat2dManger.UseMat2D);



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
            ////序列化尝试
            //try
            //{
            //    using (Stream objectStream = new MemoryStream())
            //    {
            //        IFormatter formatter = new BinaryFormatter();
            //        formatter.Serialize(objectStream, this);
            //    }

            //}
            //catch (Exception ex)
            //{
            //    Util.writelogsss(ex.Message);
            //    ExceptionText = "模板匹配数据保存失败!,请检查设置.";
            //    return false;
            //}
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
            if (ModelRegion != null)
            {
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                viewCtrl.AddIconicVar(RegionAffine);

                //if ((null != ho_regions1) && ho_regions1.IsInitialized()) viewCtrl.AddIconicVar(ho_regions1);
                //if ((null != ho_regions2) && ho_regions2.IsInitialized()) viewCtrl.AddIconicVar(ho_regions2);

                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "red");
                if ((null != ho_Line1) && ho_Line1.IsInitialized()) viewCtrl.AddIconicVar(ho_Line1);
                if ((null != ho_Line2) && ho_Line2.IsInitialized()) viewCtrl.AddIconicVar(ho_Line2);
                if ((null != ho_Circle) && ho_Circle.IsInitialized()) viewCtrl.AddIconicVar(ho_Circle);

                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "green");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                if ((null != ho_cross) && ho_cross.IsInitialized()) viewCtrl.AddIconicVar(ho_cross);


                if (IsFitMidPnt)
                {
                    HObject cross1;
                    HOperatorSet.GenCrossContourXld(out cross1, hMidPntRow, hMidPntCol, 500, matchPhi);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "green");
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                    viewCtrl.AddIconicVar(cross1);
                }


                HWndMessage message = null;
                string s = "R: " + matchRow.D.ToString("0.00");

                message = new HWndMessage(s, 10, 20 + textColumn*1200, 18, "green");

                viewCtrl.AddIconicVar(message);

                s = "C: " + matchCol.D.ToString("f2");
                message = new HWndMessage(s, 210, 20 + textColumn * 1200, 18, "green");
                viewCtrl.AddIconicVar(message);

                //HTuple deg;
                //HOperatorSet.TupleDeg(matchPhi, out deg);
                if(defaultPhi!= matchPhi)
                {
                    s = "θ: " + matchPhi.D.ToString("f4");
                    message = new HWndMessage(s, 410, 20 + textColumn * 1200, 18, "green");
                    viewCtrl.AddIconicVar(message);
                }
            }
        }

        public override void SetTrainingImage(HImage image)
        {
            TrainImage = image;
        }

    }
}
