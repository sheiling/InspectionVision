using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.ImageControl;
using Yoga.Tools.Matching;
using Yoga.Common;


namespace Yoga.Tools.Convert3DTo2D
{
    [Serializable]
    public class Convert3DTo2DTool : ToolBase,IToolEnable, IToolRun
    {
        #region 字段

        private static string toolType = "3D转换2D";

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        double minGray = -20;
        double maxGray = 20;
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

        private void scale_image_range(HObject ho_Image, out HObject ho_ImageScaled, HTuple hv_Min, HTuple hv_Max)
        {
            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_ImageSelected = null, ho_SelectedChannel = null;
            HObject ho_LowerRegion = null, ho_UpperRegion = null, ho_ImageSelectedScaled = null;
            //HObject ExpTmpOutVar_0;

            // Local copy input parameter variables 
            HObject ho_Image_COPY_INP_TMP;
            ho_Image_COPY_INP_TMP = ho_Image.CopyObj(1, -1);



            // Local control variables 

            HTuple hv_LowerLimit = new HTuple(), hv_UpperLimit = new HTuple();
            HTuple hv_Mult = null, hv_Add = null, hv_NumImages = null;
            HTuple hv_ImageIndex = null, hv_Channels = new HTuple();
            HTuple hv_ChannelIndex = new HTuple(), hv_MinGray = new HTuple();
            HTuple hv_MaxGray = new HTuple(), hv_Range = new HTuple();
            HTuple hv_Max_COPY_INP_TMP = hv_Max.Clone();
            HTuple hv_Min_COPY_INP_TMP = hv_Min.Clone();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageScaled);
            HOperatorSet.GenEmptyObj(out ho_ImageSelected);
            HOperatorSet.GenEmptyObj(out ho_SelectedChannel);
            HOperatorSet.GenEmptyObj(out ho_LowerRegion);
            HOperatorSet.GenEmptyObj(out ho_UpperRegion);
            HOperatorSet.GenEmptyObj(out ho_ImageSelectedScaled);
            //HOperatorSet.GenEmptyObj(out ExpTmpOutVar_0);
            //HOperatorSet.GenEmptyObj(out ExpTmpOutVar_1);
            //HOperatorSet.GenEmptyObj(out ExpTmpOutVar_2);
            //HOperatorSet.GenEmptyObj(out ExpTmpOutVar_3);

            try
            {
                //Convenience procedure to scale the gray values of the
                //input image Image from the interval [Min,Max]
                //to the interval [0,255] (default).
                //Gray values < 0 or > 255 (after scaling) are clipped.
                //
                //If the image shall be scaled to an interval different from [0,255],
                //this can be achieved by passing tuples with 2 values [From, To]
                //as Min and Max.
                //Example:
                //scale_image_range(Image:ImageScaled:[100,50],[200,250])
                //maps the gray values of Image from the interval [100,200] to [50,250].
                //All other gray values will be clipped.
                //
                //input parameters:
                //Image: the input image
                //Min: the minimum gray value which will be mapped to 0
                //     If a tuple with two values is given, the first value will
                //     be mapped to the second value.
                //Max: The maximum gray value which will be mapped to 255
                //     If a tuple with two values is given, the first value will
                //     be mapped to the second value.
                //
                //Output parameter:
                //ImageScale: the resulting scaled image.
                //
                if ((int)(new HTuple((new HTuple(hv_Min_COPY_INP_TMP.TupleLength())).TupleEqual(
                    2))) != 0)
                {
                    hv_LowerLimit = hv_Min_COPY_INP_TMP.TupleSelect(1);
                    hv_Min_COPY_INP_TMP = hv_Min_COPY_INP_TMP.TupleSelect(0);
                }
                else
                {
                    hv_LowerLimit = 0.0;
                }
                if ((int)(new HTuple((new HTuple(hv_Max_COPY_INP_TMP.TupleLength())).TupleEqual(
                    2))) != 0)
                {
                    hv_UpperLimit = hv_Max_COPY_INP_TMP.TupleSelect(1);
                    hv_Max_COPY_INP_TMP = hv_Max_COPY_INP_TMP.TupleSelect(0);
                }
                else
                {
                    hv_UpperLimit = 255.0;
                }
                //
                //Calculate scaling parameters.
                hv_Mult = (((hv_UpperLimit - hv_LowerLimit)).TupleReal()) / (hv_Max_COPY_INP_TMP - hv_Min_COPY_INP_TMP);
                hv_Add = ((-hv_Mult) * hv_Min_COPY_INP_TMP) + hv_LowerLimit;
                //
                //Scale image.
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.GenEmptyObj(out ExpTmpOutVar_0);

                    ExpTmpOutVar_0.Dispose();
                    HOperatorSet.ScaleImage(ho_Image_COPY_INP_TMP, out ExpTmpOutVar_0, hv_Mult,
                        hv_Add);
                    ho_Image_COPY_INP_TMP.Dispose();
                    ho_Image_COPY_INP_TMP = ExpTmpOutVar_0;
                }
                //
                //Clip gray values if necessary.
                //This must be done for each image and channel separately.
                ho_ImageScaled.Dispose();
                HOperatorSet.GenEmptyObj(out ho_ImageScaled);
                HOperatorSet.CountObj(ho_Image_COPY_INP_TMP, out hv_NumImages);
                HTuple end_val49 = hv_NumImages;
                HTuple step_val49 = 1;
                for (hv_ImageIndex = 1; hv_ImageIndex.Continue(end_val49, step_val49); hv_ImageIndex = hv_ImageIndex.TupleAdd(step_val49))
                {
                    ho_ImageSelected.Dispose();
                    HOperatorSet.SelectObj(ho_Image_COPY_INP_TMP, out ho_ImageSelected, hv_ImageIndex);
                    HOperatorSet.CountChannels(ho_ImageSelected, out hv_Channels);
                    HTuple end_val52 = hv_Channels;
                    HTuple step_val52 = 1;
                    for (hv_ChannelIndex = 1; hv_ChannelIndex.Continue(end_val52, step_val52); hv_ChannelIndex = hv_ChannelIndex.TupleAdd(step_val52))
                    {
                        ho_SelectedChannel.Dispose();
                        HOperatorSet.AccessChannel(ho_ImageSelected, out ho_SelectedChannel, hv_ChannelIndex);
                        HOperatorSet.MinMaxGray(ho_SelectedChannel, ho_SelectedChannel, 0, out hv_MinGray,
                            out hv_MaxGray, out hv_Range);
                        ho_LowerRegion.Dispose();
                        HOperatorSet.Threshold(ho_SelectedChannel, out ho_LowerRegion, ((hv_MinGray.TupleConcat(
                            hv_LowerLimit))).TupleMin(), hv_LowerLimit);
                        ho_UpperRegion.Dispose();
                        HOperatorSet.Threshold(ho_SelectedChannel, out ho_UpperRegion, hv_UpperLimit,
                            ((hv_UpperLimit.TupleConcat(hv_MaxGray))).TupleMax());
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.GenEmptyObj(out ExpTmpOutVar_0);

                            ExpTmpOutVar_0.Dispose();
                            HOperatorSet.PaintRegion(ho_LowerRegion, ho_SelectedChannel, out ExpTmpOutVar_0,
                                hv_LowerLimit, "fill");
                            ho_SelectedChannel.Dispose();
                            ho_SelectedChannel = ExpTmpOutVar_0;
                        }
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.GenEmptyObj(out ExpTmpOutVar_0);

                            ExpTmpOutVar_0.Dispose();
                            HOperatorSet.PaintRegion(ho_UpperRegion, ho_SelectedChannel, out ExpTmpOutVar_0,
                                hv_UpperLimit, "fill");
                            ho_SelectedChannel.Dispose();
                            ho_SelectedChannel = ExpTmpOutVar_0;
                        }
                        if ((int)(new HTuple(hv_ChannelIndex.TupleEqual(1))) != 0)
                        {
                            ho_ImageSelectedScaled.Dispose();
                            HOperatorSet.CopyObj(ho_SelectedChannel, out ho_ImageSelectedScaled,
                                1, 1);
                        }
                        else
                        {
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.GenEmptyObj(out ExpTmpOutVar_0);

                                ExpTmpOutVar_0.Dispose();
                                HOperatorSet.AppendChannel(ho_ImageSelectedScaled, ho_SelectedChannel,
                                    out ExpTmpOutVar_0);
                                ho_ImageSelectedScaled.Dispose();
                                ho_ImageSelectedScaled = ExpTmpOutVar_0;
                            }
                        }
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.GenEmptyObj(out ExpTmpOutVar_0);

                        ExpTmpOutVar_0.Dispose();

                        HOperatorSet.ConcatObj(ho_ImageScaled, ho_ImageSelectedScaled, out ExpTmpOutVar_0
                            );
                        ho_ImageScaled.Dispose();
                        ho_ImageScaled = ExpTmpOutVar_0;
                    }
                }
                ho_Image_COPY_INP_TMP.Dispose();
                ho_ImageSelected.Dispose();
                ho_SelectedChannel.Dispose();
                ho_LowerRegion.Dispose();
                ho_UpperRegion.Dispose();
                ho_ImageSelectedScaled.Dispose();
                //ExpTmpOutVar_0.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Image_COPY_INP_TMP.Dispose();
                ho_ImageSelected.Dispose();
                ho_SelectedChannel.Dispose();
                ho_LowerRegion.Dispose();
                ho_UpperRegion.Dispose();
                ho_ImageSelectedScaled.Dispose();

                throw HDevExpDefaultException;
            }
        }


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
        public Convert3DTo2DTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
            this.Max = 9999999;
            this.Min = 10;
        }
        /// <summary>
        /// 依据文件路径设置注册图像
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public bool SetImage(string filename)
        {
            HImage image;

            try
            {
                image = new HImage(filename);

                SetTrainingImage(image);
            }
            catch (HOperatorException ex)
            {
                ExceptionText = ex.Message;
                Util.writelogsss(ex.Message);
                //if (NotifyIconObserver != null)
                //{
                //    NotifyIconObserver(MatchingStatus.ErrReadingImage);
                //}

                return false;
            }

            return true;
        }
        public override string GetToolType()
        {
            return toolType;
        }
        //函数原型 
        private void HobjectToHimage(HObject hobject, ref HImage image)
        {
            HTuple pointer, type, width, height;
            HOperatorSet.GetImagePointer1(hobject, out pointer, out type, out width, out height);
            image.GenImage1(type, width, height, pointer);
        }
        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new Convert3DTo2DToolUnit(this);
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

            this.Count = 1;
            this.AllName = "";
            this.Target = "";
            this.AllName = "," + this.Name;
            MaxLimit = ",1";
            MinLimit = ",0";
            this.Standar = ",0";

            HObject ho_Image, ho_Domain, ho_ImageScaled2, ho_ImageConverted1, ho_RegionReduced, ho_imageSurface, ho_ImageSub;
            HImage ho_ImageOUT = new HImage();
            HTuple hv_Value, hv_Alpha, hv_Beta, hv_Gamma, hv_Area,hv_RowFit, hv_ColumnFit, hv_Width, hv_Height;

            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_Domain);
            HOperatorSet.GenEmptyObj(out ho_ImageScaled2);
            HOperatorSet.GenEmptyObj(out ho_ImageConverted1);
            HOperatorSet.GenEmptyObj(out ho_RegionReduced);
            HOperatorSet.GenEmptyObj(out ho_imageSurface);
            HOperatorSet.GenEmptyObj(out ho_ImageSub);
            //HOperatorSet.GenEmptyObj(out ho_ImageOUT);

            if (ModelRegion!=null)
            {
                ho_RegionReduced.Dispose();
                HOperatorSet.ReduceDomain(image, ModelRegion, out ho_RegionReduced
                    );
                HOperatorSet.AreaCenter(ho_RegionReduced, out hv_Area, out hv_RowFit, out hv_ColumnFit);
                HOperatorSet.FitSurfaceFirstOrder(ModelRegion, image, "regression",
                    5, 2, out hv_Alpha, out hv_Beta, out hv_Gamma);
                HOperatorSet.GetImageSize(ho_RegionReduced, out hv_Width, out hv_Height);
                ho_imageSurface.Dispose();
                HOperatorSet.GenImageSurfaceFirstOrder(out ho_imageSurface, "real", hv_Alpha,
                    hv_Beta, hv_Gamma, hv_RowFit, hv_ColumnFit, hv_Width, hv_Height);
                ho_ImageSub.Dispose();
                HOperatorSet.SubImage(image, ho_imageSurface, out ho_ImageSub, 1, 0);
                HobjectToHimage(ho_ImageSub, ref ho_ImageOUT);
                the3DImage = ho_ImageOUT;
                the3DuseImage = ho_ImageOUT;
            }
            else
            {
                the3DImage = image;
                the3DuseImage = image;
            }


            //HOperatorSet.WriteImage(the3DImage, "tiff", 0, "E:/Image_2029.tif");



            ho_Domain.Dispose();
            HOperatorSet.GetDomain(the3DImage, out ho_Domain);
            //HOperatorSet.GrayFeatures(ho_Domain, the3DImage, "median", out hv_Value);
            ho_ImageScaled2.Dispose();
            //scale_image_range(the3DImage, out ho_ImageScaled2, hv_Value + MinGray, hv_Value + MaxGray);
            scale_image_range(the3DImage, out ho_ImageScaled2, MinGray, MaxGray);

            ho_ImageConverted1.Dispose();
            HOperatorSet.ConvertImageType(ho_ImageScaled2, out ho_ImageConverted1, "byte");





            the3Dto2DImage = HObjectToHImage(ho_ImageConverted1);
            base.TestImage = HObjectToHImage(ho_ImageConverted1);

            //thresholdImage(image);
            if (null == everyIsOk) everyIsOk = new bool[100];

            //int count = 0;
            //int regionCount = ModelRegion.CountObj();
            //for (int i = 0; i < regionCount; i++) everyIsOk[i] = false;
            //if (null!=hArea && hArea.TupleLength()>0)
            //{
            //    count = hArea.TupleLength();
            //}

            //this.IsOk =(count>0) ? true:false;

            //for (int i = 0; i < count; i++)
            //{
            //    //double dat = double.Parse(Result);
            //    double dat = hArea[i].I;
            //    if (dat > base.Min && dat < base.Max)
            //    {
            //       everyIsOk[i]= bReverseJudgement ? false : true;
            //       this.IsOk &= everyIsOk[i];
            //    }
            //    else
            //    {
            //       everyIsOk[i] =  bReverseJudgement ? true : false;
            //       this.IsOk &= everyIsOk[i];
            //    }

            //    this.Result += dat.ToString() + "/";
            //}

            this.IsOk = true;

            this.isRealOk = this.IsOk;
            this.Result = "OK";
            //this.Target = "OK";
            this.Target += ",0";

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

            //if (RegionAffine != null )
            //{
            //    int count = RegionAffine.CountObj();
            //    for(int i = 0; i < count; i++)
            //    {
            //        string color = everyIsOk[i] ? "blue" : "red";
            //        HRegion obj =  RegionAffine.SelectObj(i + 1);
            //        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
            //        viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
            //        viewCtrl.AddIconicVar(obj);
            //    }
            //}

            //if (judgmentRegion != null && judgmentRegion.IsInitialized())
            //{
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "fill");
            //    viewCtrl.AddIconicVar(judgmentRegion);
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            //}
        }
        private HImage HObjectToHImage(HObject obj)
        {
            HImage img = new HImage();
            HTuple pointer, type, width, height;
            HOperatorSet.GetImagePointer1(obj, out pointer, out type, out width, out height);
            img.GenImage1(type, width, height, pointer);
            return img;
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
