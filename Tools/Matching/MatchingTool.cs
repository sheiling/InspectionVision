using System;
using HalconDotNet;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Yoga.ImageControl;
using Yoga.Common;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace Yoga.Tools.Matching
{
    public delegate void MatchingDelegate(MatchingStatus value);
    public delegate void AutoParamDelegate(string value);
    [Serializable]
    /// <summary>
    ///模板匹配助手类
    /// </summary>
    public class MatchingTool : ToolBase, IMatching, IToolEnable,IToolRun
    {

        #region 字段
        
        /// <summary>
        /// 模板匹配参数
        /// </summary>
        public MatchingParam ParameterSet;

        /// <summary>
        /// 模板句柄ID
        /// </summary>
        private HShapeModel shapeModel;
        /// <summary>
        /// 原始注册图像
        /// </summary>
        
        protected HImage trainingImage;

        public HShapeModel ShapeModel
        {
            get { return shapeModel; }
        }
        public HImage TrainingImage
        {
            get
            {
                return trainingImage;
            }
            set
            {
                trainingImage = value;

            }
        }
        public bool beUseCon3D = false;
        public HImage theshowimage;


        /// <summary>
        /// 模板图像上的要查找的的区域region
        /// </summary>
        private HRegion modelRegion = new HRegion();
        [NonSerialized]
        private HRegion shapeRegion = new HRegion();


        /// <summary>
        /// 创建的模板的参考坐标系
        /// </summary>
        private HTuple refCoordinates;
        // 显示参数
        private int imageWidth;

        private int imageHeight;
        private double scaleW = 1.0;
        private double scaleH = 1.0;

        private int currentImgLevel = 1;    //mNumLevel
        private int maxPyramidLevel = 6;

        private string toolImageSourceKey = "";

        protected static string toolType = "模板匹配";

        [NonSerialized]
        public int erase_radius = 5;
        [NonSerialized]
        /// <summary>
        /// 模板匹配结果
        /// </summary>
        private MatchingResult matchingResult;
        /// <summary>
        /// 模板匹配结果图形
        /// </summary>
        [NonSerialized]
        HXLDCont detectionContour;
        #region 变量范围字段
        private int contrastLowB;
        private int contrastUpB;
        private double scaleStepLowB;
        private double scaleStepUpB;
        private double angleStepLowB;
        private double angleStepUpB;
        private int pyramLevLowB;
        private int pyramLevUpB;
        private int minContrastLowB;
        private int minContrastUpB;
        #endregion
        [NonSerialized]
        private HImage PyramidImages;
        [NonSerialized]
        private HRegion PyramidROIs;

        [NonSerialized]
        private HHomMat2D homSc2D;
        [NonSerialized]
        /// <summary>
        /// 鼠标画出的要创建的roi模板对象
        /// </summary>
        private HRegion ROIModel;
        [NonSerialized]
        /// <summary> 
        /// 依据ROI裁剪后的图像
        /// </summary>
        private HImage ROIImage;

        // 控制标志
        [NonSerialized]
        private bool findAlways;
        [NonSerialized]
        private bool createNewModelID;

        //flags to control the inspection and recognition process
        [NonSerialized]
        public bool onExternalModelID;
        [NonSerialized]
        public bool onTimer = false;
        #region 辅助值表存储中间状态
        [NonSerialized]
        private int mCachedNumLevel;
        [NonSerialized]
        private double mCachedStartAng;
        [NonSerialized]
        private double mCachedAngExt;
        [NonSerialized]
        private double mCachedAngStep;
        [NonSerialized]
        private double mCachedMinScale;
        [NonSerialized]
        private double mCachedMaxScale;
        [NonSerialized]
        private double mCachedScaleStep;
        [NonSerialized]
        private string mCachedMetric;
        [NonSerialized]
        private int mCachedMinCont;
        #endregion
        [NonSerialized]
        /// <summary>
        /// 图像变量更新委托
        /// </summary>
        public MatchingDelegate NotifyIconObserver;
        [NonSerialized]
        /// <summary>
        /// 参数更新委托
        /// </summary>
		public AutoParamDelegate NotifyParamObserver;
        #endregion
        #region 属性


        /// <summary>
        /// 匹配用模板图像
        /// </summary>

        public HRegion ModelRegion
        {
            get { return modelRegion; }
            set { modelRegion = value; }
        }
        public HRegion ShapeRegion
        {
            get { return shapeRegion; }
            set { shapeRegion = value; }
        }

        public  HTuple RefCoordinates
        {
            get
            {
                return refCoordinates;
            }
        }
        public string ToolImageSourceKey
        {
            get
            {
                return toolImageSourceKey;
            }

            set
            {
                toolImageSourceKey = value;
            }
        }
        public static string ToolType
        {
            get
            {
                return toolType;
            }
        } 
        #endregion

        /// <summary>
        /// 构造函数,并参数初始化
        /// </summary>
        public MatchingTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
            ParameterSet = new MatchingParam();
            homSc2D = new HHomMat2D();
            matchingResult = new MatchingResult();

            contrastLowB = 0;
            contrastUpB = 255;
            scaleStepLowB = 0.0;
            scaleStepUpB = 19.0 / 1000.0;
            angleStepLowB = 0.0;
            angleStepUpB = 112.0 / 10.0 * Math.PI / 180.0;
            pyramLevLowB = 1;
            pyramLevUpB = 6;
            minContrastLowB = 0;
            minContrastUpB = 30;

            findAlways = false;
            createNewModelID = true;
            shapeModel = new HShapeModel();
            onExternalModelID = false;
            Min = 0.5;
        }

        public MatchingParam GetMatchingParam()
        {
            return this.ParameterSet;
        }
        /// <summary>
        /// 设置注册图像
        /// </summary>
        /// <param name="image"></param>
        public override void SetTrainingImage(HImage image)
        {
            string tmp;
            if (image == null || image.IsInitialized() == false)
                return ;
            image.GetImagePointer1(out tmp,
                                   out imageWidth,
                                   out imageHeight);


             trainingImage = image;
            //重置模板查找
            Reset();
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
                if (NotifyIconObserver != null)
                {
                    NotifyIconObserver(MatchingStatus.ErrReadingImage);
                }

                return false;
            }

            return true;
        }
        //int flag;
        /// <summary>
        /// 计算应用ROI的模型图像和模型轮廓。
        /// </summary>
        public void SetModelROI(HRegion roi)
        {
            //flag++;
            //if (null == ROIModel)   ROIModel = roi;
            //else ROIModel = ROIModel.Intersection(roi);
            ROIModel = roi;
            PyramidROIs = null;
            createNewModelID = true;

            if (ROIModel == null)
            {
                ROIImage = null;
                return;
            }
            //图像裁剪
            ROIImage = trainingImage.ReduceDomain(ROIModel);

            DetermineStepRanges();

            if (ParameterSet.IsOnAuto())
                DetermineShapeParameter();

            InspectShapeModel();
        }

        /********************************************************************/
        /*					methods for test image      					*/
        /********************************************************************/


        /// <summary>
        /// 获取当前测试图像
        /// </summary>
        public HImage GetCurrTestImage()
        {
            return testImage;
        }


        /******************************************************************/
        /*							  auto options						  */
        /******************************************************************/

        /// <summary>
        /// 添加自动设置的属性
        /// </summary>
        public void SetAuto(string mode)
        {
            if (ParameterSet.SetAuto(mode))
                DetermineShapeParameter();
        }

        /// <summary>
        /// 移除自动设置的属性
        /// </summary>
        public bool RemoveAuto(string mode)
        {
            return ParameterSet.RemoveAuto(mode);
        }


        /************************  set matching values ********************/
        /******************************************************************/
        #region 匹配参数设置

        /// <summary>
        /// 对比度设置
        /// </summary>
        public void SetContrast(int val)
        {
            ParameterSet.SetContrast(val);
            minContrastUpB = val;

            InspectShapeModel();

            if (ParameterSet.IsOnAuto())
                DetermineShapeParameter();

            createNewModelID = true;
        }

        /// <summary>
        ///设置缩放步长
        /// </summary>
        public void SetScaleStep(double val)
        {
            ParameterSet.SetScaleStep(val);

            if (ParameterSet.IsOnAuto())
                DetermineShapeParameter();

            createNewModelID = true;
        }

        /// <summary>
        /// 设置角度步长
        /// </summary>
        public void SetAngleStep(double val)
        {
            ParameterSet.SetAngleStep(val);

            if (ParameterSet.IsOnAuto())
                DetermineShapeParameter();

            createNewModelID = true;
        }

        /// <summary>
        /// 设置金字塔等级
        /// </summary>
        public void SetPyramidLevel(double val)
        {
            ParameterSet.SetNumLevel(val);

            if (ParameterSet.IsOnAuto())
                DetermineShapeParameter();

            createNewModelID = true;
        }

        /// <summary>
        /// 设置最优化方式
        /// </summary>
       	public void SetOptimization(string val)
        {
            ParameterSet.SetOptimization(val);

            if (ParameterSet.IsOnAuto())
                DetermineShapeParameter();

            createNewModelID = true;
        }

        /// <summary>
        /// 设置最小对比度
        /// </summary>
        public void SetMinContrast(int val)
        {
            ParameterSet.SetMinContrast(val);

            if (ParameterSet.IsOnAuto())
                DetermineShapeParameter();

            createNewModelID = true;
        }

        /// <summary>
        /// 设置度量方式
        /// </summary>
        public void SetMetric(string val)
        {
            ParameterSet.SetMetric(val);
            createNewModelID = true;
        }

        /// <summary>
        /// 设置最小缩放
        /// </summary>
        public void SetMinScale(double val)
        {
            ParameterSet.SetMinScale(val);
            createNewModelID = true;
        }

        /// <summary>
        /// 设置最大缩放
        /// </summary>
        public void SetMaxScale(double val)
        {
            ParameterSet.SetMaxScale(val);
            createNewModelID = true;
        }

        /// <summary>
        /// 设置起始角度
        /// </summary>
        public void SetStartingAngle(double val)
        {
            ParameterSet.SetStartingAngle(val);
            createNewModelID = true;
        }

        /// <summary>
        /// 设置角度范围
        /// </summary>
        public void SetAngleExtent(double val)
        {
            ParameterSet.SetAngleExtent(val);
            createNewModelID = true;
        }

        public void SetUseCon3D(bool val)
        {
            ParameterSet.SetUseCon3D(val);
            createNewModelID = true;
        }
        public void SetUseCon3DImage()
        {
            SetTrainImage(the3Dto2DImage);

        }

        private void SetTrainImage(HImage image)
        {
            string tmp;
            if (image == null || image.IsInitialized() == false)
                return;
            //image.GetImagePointer1(out tmp,
            //                       out imageWidth,
            //                       out imageHeight);


            trainingImage = image;
            //重置模板查找
            //Reset();
        }
        /// <summary>
        /// 设置金字塔显示级别
        /// </summary>
        public void SetDispLevel(int val)
        {
            this.currentImgLevel = val;
            if (NotifyIconObserver != null)
            {
                NotifyIconObserver(MatchingStatus.UpdateDispLevel);
            }
        }

        /// <summary>
        /// 设置查找最小分数,如果一直查找勾选,就查找模板
        /// </summary>
        public void SetMinScore(double val)
        {
            ParameterSet.SetMinScore(val);

            if (findAlways)
                DetectShapeModel(mat2dManger.UseMat2D);
        }

        /// <summary>
        /// 设置查找个数,如果一直查找勾选,就查找模板
        /// </summary>
        public void SetNumMatches(int val)
        {
            ParameterSet.SetNumMatches(val);

            if (findAlways)
                DetectShapeModel(mat2dManger.UseMat2D);
        }

        /// <summary>
        /// 设置贪婪程度,如果一直查找勾选,就查找模板
        /// </summary>
        public void SetGreediness(double val)
        {
            ParameterSet.SetGreediness(val);

            if (findAlways)
                DetectShapeModel(mat2dManger.UseMat2D);
        }

        /// <summary>
        ///设置最大重叠 ,如果椅子查找勾选,就查找模板
        /// </summary>
        public void SetMaxOverlap(double val)
        {
            ParameterSet.SetMaxOverlap(val);

            if (findAlways)
                DetectShapeModel(mat2dManger.UseMat2D);
        }

        /// <summary>
        /// 设置亚像素查找模式,如果椅子查找勾选,就查找模板
        /// </summary>
        public void SetSubPixel(string val)
        {
            ParameterSet.SetSubPixel(val);

            if (findAlways)
                DetectShapeModel(mat2dManger.UseMat2D);
        }

        /// <summary>
        /// S设置最大金字塔级别,如果椅子查找勾选,就查找模板
        /// </summary>
        public void SetLastPyramLevel(int val)
        {
            ParameterSet.SetLastPyramLevel(val);

            if (findAlways)
                DetectShapeModel(mat2dManger.UseMat2D);
        }

        /// <summary>
        /// 设置一直查找模式
        /// </summary>
        public void SetFindAlways(bool flag)
        {
            findAlways = flag;

            if (findAlways && testImage != null)
                DetectShapeModel(mat2dManger.UseMat2D);
        }
        #endregion

        /// <summary>
        /// 如果定义测试图像，则触发模板检测
        /// </summary>
        public bool ApplyFindModel()
        {
            bool success = false;
            if (testImage != null)
            {
                success = DetectShapeModel(mat2dManger.UseMat2D);
                
            }
            else if (NotifyIconObserver != null)
            {
                NotifyIconObserver(MatchingStatus.ErrNoTestImage);
            }

            return success;
        }
        /// <summary>
        /// 测试图像2d映射到模板图像,此处需要查找模板成功
        /// </summary>
        /// <returns></returns>
        public HHomMat2D TestimageToRefImage()
        {
            if (matchingResult == null || matchingResult.Count != 1)
            {
                return null;
            }
            HHomMat2D mat2d = new HHomMat2D();

            mat2d.VectorAngleToRigid(matchingResult.Row, matchingResult.Col, matchingResult.Angle,
               refCoordinates[0], refCoordinates[1], 0);

            return mat2d;
        }
        /// <summary>
        /// 生成原始图像到测试图像的变换矩阵
        /// </summary>
        /// <returns></returns>
        public HHomMat2D RefImageToTestImage()
        {
            HHomMat2D mat2d = new HHomMat2D();
            if (matchingResult==null|| matchingResult.Count!=1)
            {
                return null;
            }
            mat2d.VectorAngleToRigid(refCoordinates[0], refCoordinates[1], 0,
                matchingResult.Row, matchingResult.Col, matchingResult.Angle);

            return mat2d;
        }

        /// <summary>
        ///查找结果
        /// </summary>
        public MatchingResult MatchingResults
        {
            get
            {
                return matchingResult;
            }
        }

        public HXLDCont DetectionContour
        {
            get
            {
                return detectionContour;
            }
            set
            {
                detectionContour = value;
            }

        }

        /********************  optimize recognition speed *****************/
        /******************************************************************/

        /// <summary>
        /// 设置识别率模式
        /// </summary>
        public void SetRecogRateOption(int idx)
        {
            ParameterSet.SetRecogRateOption(idx);
        }
        /// <summary>
        /// 设置识别率
        /// </summary>
        public void SetRecogitionRate(int val)
        {
            ParameterSet.SetRecogitionRate(val);
        }

        /// <summary>
        /// 设置速度优化模式
        /// </summary>
        public void SetRecogSpeedMode(string val)
        {
            ParameterSet.SetRecogSpeedMode(val);
        }

        /// <summary>
        /// 设置要查找的模板数目
        /// </summary>
        public void SetRecogManualSelection(int val)
        {
            ParameterSet.SetRecogManualSelection(val);
        }


        /********************************************************************/
        /*                        getter methods                            */
        /********************************************************************/

        /// <summary>
        /// 获取当前图像级别的模板图形
        /// </summary>
        public HXLDCont GetModelContour()
        {
            if (PyramidROIs == null)
                return null;
            if (homSc2D == null)
            {
                homSc2D = new HHomMat2D();
            }
            homSc2D.HomMat2dIdentity();
            homSc2D = homSc2D.HomMat2dScaleLocal(scaleW, scaleH);

            return ((PyramidROIs.SelectObj(currentImgLevel)).GenContourRegionXld("center")).AffineTransContourXld(homSc2D);
        }

        /// <summary>
        /// 获取由加载的基于形状的模型文件（.shm）提供的模型图像
        /// </summary>
        public HXLDCont GetLoadedModelContour()
        {
            HTuple row1, col1, row2, col2, row, col;
            HHomMat2D homMat2D = new HHomMat2D();

            try
            {
                if (matchingResult.Contour==null)
                {
                    return null;
                }
                matchingResult.Contour.SmallestRectangle1Xld(out row1, out col1, out row2, out col2);
                row2 = row1.TupleMin();
                col2 = col1.TupleMin();
                row = row2.TupleFloor() - 5;
                col = col2.TupleFloor() - 5;
                homMat2D.HomMat2dIdentity();
                homMat2D = homMat2D.HomMat2dTranslate(-row, -col);

                return homMat2D.AffineTransContourXld(matchingResult.Contour);
            }
            catch (HOperatorException ex)
            {
                ExceptionText = ex.Message;
                Util.writelogsss(ex.Message);
                if (NotifyIconObserver != null)
                {
                    NotifyIconObserver(MatchingStatus.ErrReadShapeModel);
                }
                return null;
            }
        }

        /// <summary>
        /// 获取当前图像级别的模型区域。
        /// </summary>
        public HRegion GetModelRegion()
        {
            if (PyramidROIs == null)
                return null;

            HRegion reg = PyramidROIs.SelectObj(currentImgLevel);
            return reg.ZoomRegion(scaleW, scaleH);
        }
        /// <summary>
        /// 获取当前图像级别的模板图形
        /// </summary>
        public HImage GetDispImage()
        {
            int fW, fH;
            string tmp;

            if (PyramidImages == null)
            {
                if(theshowimage!=null)
                {
                    //return theshowimage;
                    return trainingImage;

                }
                else
                {
                    return trainingImage;
                }

            }


            HImage img = PyramidImages.SelectObj(currentImgLevel);
            img.GetImagePointer1(out tmp, out fW, out fH);
            imageWidth = fW;
            imageHeight = fH;
            scaleW = (double)imageWidth / fW;
            scaleH = (double)imageHeight / fH;
            Util.writelogsss("ZoomImageFactor" + ":" + imageWidth.ToString() + "," + imageHeight.ToString() + fW.ToString() + "," + fH.ToString());

            return img.ZoomImageFactor(scaleW, scaleH, "nearest_neighbor");
        }

        /// <summary>
        /// 模板查找重置
        /// </summary>
        public void Reset()
        {
            ROIModel = null;
            currentImgLevel = 1;
            PyramidROIs = null;
            PyramidImages = null;
            ROIImage = null;
            scaleH = 1;
            scaleW = 1;
            createNewModelID = true;
            if (matchingResult != null)
            {
                matchingResult.Reset();
            }

            GC.Collect();
            if (NotifyIconObserver != null)
            {
                NotifyIconObserver(MatchingStatus.UpdateXLD);
            }
        }


        /********************************************************************/
        /********************************************************************/

        /// <summary>
        /// 保存查找模板
        /// </summary>
        public void SaveShapeModel(string fileName)
        {
            if (ROIImage == null)
            {
                if (NotifyIconObserver != null)
                {
                    NotifyIconObserver(MatchingStatus.ErrNoModelDefined);
                }
                return;
            }

            if (createNewModelID)
            {
                if (!CreateShapeModel())
                {
                    return;
                }
            }
            try
            {
                shapeModel.WriteShapeModel(fileName);
            }
            catch (HOperatorException ex)
            {
                ExceptionText = ex.Message;
                Util.writelogsss(ex.Message);
                if (NotifyIconObserver != null)
                {
                    NotifyIconObserver(MatchingStatus.ErrWriteShapeModel);
                }
            }
        }

        /// <summary>
        /// 依据文件路径加载查找模板
        /// </summary>
        public bool LoadShapeModel(string fileName)
        {
            onExternalModelID = false;
            //加载模板
            try
            {
                shapeModel.ReadShapeModel(fileName);
            }
            catch (HOperatorException ex)
            {
                ExceptionText = ex.Message;
                Util.writelogsss(ex.Message);
                if (NotifyIconObserver != null)
                {
                    NotifyIconObserver(MatchingStatus.ErrReadShapeModel);
                }
                return false;
            }

            LoadShapeModel(shapeModel);
            return true;
        }

        public void InitMatchingResult()
        {
            if (shapeModel == null)
            {
                return;
            }
            if (matchingResult == null)
            {
                matchingResult = new MatchingResult();
            }
            try
            {
                matchingResult.Contour = shapeModel.GetShapeModelContours(1);
            }
            catch { }
        }
        /// <summary>
        /// 加载匹配模板数据并读取匹配模板内的参数
        /// </summary>
        /// <param name="shapeModel"></param>
        public void LoadShapeModel(HShapeModel shapeModel)
        {
            this.shapeModel = shapeModel;
            if (shapeModel == null)
            {
                return;
            }
            if (matchingResult==null)
            {
                matchingResult = new MatchingResult();
            }
            try
            {
                matchingResult.Contour = shapeModel.GetShapeModelContours(1);
            }
            catch { }
            if (matchingResult.Contour != null && matchingResult.Contour.IsInitialized())
            {
                onExternalModelID = true;
                cacheModelParams();
                //参数读取
                ParameterSet.PyramidLevel = shapeModel.GetShapeModelParams(out ParameterSet.StartingAngle,
                                                                     out ParameterSet.AngleExtent,
                                                                     out ParameterSet.AngleStep,
                                                                     out ParameterSet.MinScale,
                                                                     out ParameterSet.MaxScale,
                                                                     out ParameterSet.ScaleStep,
                                                                     out ParameterSet.Metric,
                                                                     out ParameterSet.MinContrast);
            }

        }
        /***************************************************************/
        /***************************************************************/

        /// <summary>
        /// 参数缓存
        /// </summary>
        private void cacheModelParams()
        {
            mCachedNumLevel = ParameterSet.PyramidLevel;
            mCachedStartAng = ParameterSet.StartingAngle;
            mCachedAngExt = ParameterSet.AngleExtent;
            mCachedAngStep = ParameterSet.AngleStep;
            mCachedMinScale = ParameterSet.MinScale;
            mCachedMaxScale = ParameterSet.MaxScale;
            mCachedScaleStep = ParameterSet.ScaleStep;
            mCachedMetric = ParameterSet.Metric;
            mCachedMinCont = ParameterSet.MinContrast;
        }

        /// <summary>
        /// 用缓存参数重置查找参数
        /// </summary>
        public void ResetCachedModelParams()
        {
            ParameterSet.PyramidLevel = mCachedNumLevel;
            ParameterSet.StartingAngle = mCachedStartAng;
            ParameterSet.AngleExtent = mCachedAngExt;
            ParameterSet.AngleStep = mCachedAngStep;
            ParameterSet.MinScale = mCachedMinScale;
            ParameterSet.MaxScale = mCachedMaxScale;
            ParameterSet.ScaleStep = mCachedScaleStep;
            ParameterSet.Metric = mCachedMetric;
            ParameterSet.MinContrast = mCachedMinCont;
            createNewModelID = true;
        }

        /// <summary>
        ///创建查找模板
        /// </summary>
        public bool CreateShapeModel()
        {
            if (ROIImage == null)
            {
                if (!onTimer)
                {
                    if (NotifyIconObserver != null)
                    {
                        NotifyIconObserver(MatchingStatus.ErrNoModelDefined);
                    }
                }
                return false;
            }

            try
            {
                shapeModel = ROIImage.CreateScaledShapeModel(ParameterSet.PyramidLevel,
                                                        ParameterSet.StartingAngle,
                                                        ParameterSet.AngleExtent,
                                                        ParameterSet.AngleStep,
                                                        ParameterSet.MinScale,
                                                        ParameterSet.MaxScale,
                                                        ParameterSet.ScaleStep,
                                                        ParameterSet.Optimization,
                                                        ParameterSet.Metric,
                                                        ParameterSet.Contrast,
                                                        ParameterSet.MinContrast);
                double row, col;
                ROIModel.AreaCenter(out row, out col);
                refCoordinates = new HTuple(row, col, 0);
            }
            catch (HOperatorException ex)
            {
                Util.writelogsss(ex.Message);
                if (!onTimer)
                {
                    ExceptionText = ex.Message;
                    if (NotifyParamObserver != null)
                    {
                        NotifyParamObserver(MatchingParam.H_ERR_MESSAGE);
                    }
                }
                return false;
            }
            if (matchingResult == null)
            {
                matchingResult = new MatchingResult();
            }
            matchingResult.Contour = shapeModel.GetShapeModelContours(1);

            createNewModelID = false;
            return true;
        }
        /// <summary>
        /// 查找模板
        /// </summary>
        /// <param name="testImage"></param>
        /// <returns></returns>
        public bool DetectShapeModel(HImage testImage)
        {
            HTuple levels, rtmp;

            rtmp = new HTuple();
            double t2, t1;
            //if (shapeModel == null) Util.Notify("shapeModel is null", true);
            if (createNewModelID && !onExternalModelID)
            {
                if (!CreateShapeModel())
                {
                    return false;
                }
            }
            try
            {
                levels = new HTuple(new int[] {ParameterSet.PyramidLevel,ParameterSet.LastPyramidLevel});
                if (matchingResult == null)
                {
                    matchingResult = new MatchingResult();
                }
                matchingResult.Contour = shapeModel.GetShapeModelContours(1);
                //ShapeModel.WriteShapeModel("D:\\test1.shm");
                t1 = HSystem.CountSeconds();
                testImage.FindScaledShapeModel(shapeModel,
                                            ParameterSet.StartingAngle,
                                            ParameterSet.AngleExtent,
                                            ParameterSet.MinScale,
                                            ParameterSet.MaxScale,
                                            new HTuple(ParameterSet.MinScore),
                                            ParameterSet.NumMatches,
                                            ParameterSet.MaxOverlap,
                                            new HTuple(ParameterSet.Subpixel),
                                            levels,
                                            ParameterSet.Greediness,
                                            out matchingResult.Row,
                                            out matchingResult.Col,
                                            out matchingResult.Angle,
                                            out matchingResult.ScaleRow,
                                            out matchingResult.Score);
                t2 = HSystem.CountSeconds();
                matchingResult.TimeFound = 1000.0 * (t2 - t1);
                matchingResult.Count = matchingResult.Row.Length;
                matchingResult.ScaleCol = matchingResult.ScaleRow;
               
                if (matchingResult.Score.TupleLength()>0)
                {
                    matchRow = matchingResult.Row;
                    matchCol = matchingResult.Col;
                    matchPhi = matchingResult.Angle;
                    HTuple angle = matchPhi.TupleDeg();
                    //Util.Notify(Name+":" + matchRow.D.ToString("f2") + "/" + matchCol.D.ToString("f2") + "/" + angle.D.ToString("f2") + "/" + matchingResult.Score.D.ToString("f2"));
                }
                else
                {
                    matchingResult.Row = matchingResult.Col = matchingResult.Angle = matchingResult.Score = 0.0;
                    matchingResult.Score = 0.0;
                    matchRow = matchCol = matchPhi = 0.00;
                    //Util.Notify(Name+"查找模板失败",true);                                                                                                                                                                                                                                                         
                }
            }
            catch (HOperatorException ex)
            {
                Util.writelogsss(ex.Message);
                if (!onTimer)
                {
                    ExceptionText = ex.Message;
                    matchingResult.Count = 0;
                    if (NotifyParamObserver != null)
                    {
                        NotifyParamObserver(MatchingParam.H_ERR_MESSAGE);
                    }

                }
            }
            return true;
        }
        /// <summary>
        /// 在测试图像中查找模板。 如果模型尚未创建或需要创建
        /// （由于用户对GUI组件所作的更改），则首先创建模型。
        /// </summary>
        public bool DetectShapeModel(bool useMatching)
        {

            if (testImage == null)
                return false;

            HImage reduceImage;
            if (SearchRegion == null || SearchRegion.IsInitialized() == false)
            {
                GenSearchRegion();
            }
            if (SearchRegion == null || SearchRegion.IsInitialized() == false)
            {
                if (NotifyIconObserver != null)
                {
                    NotifyIconObserver(MatchingStatus.ErrNoSearchRegion);
                }

                reduceImage = testImage.Clone();
            }
            else
            {
                //Common.Util.Notify(Name + "SearchRegion：" + SearchRegion.Area.I.ToString());

                reduceImage = testImage.ReduceDomain(SearchRegion);
            }


            ///////////////////////////////////////////////add by willion//////////////////////////////////////////////
            if (useMatching)
            {
                IMatching matchingTool = mat2dManger.MatchingTool;

                HHomMat2D mat2dMatching = matchingTool.RefImageToTestImage();
                if(mat2dMatching==null)  

                if ( matchingTool != null && mat2dMatching != null && ModelRegion != null)
                {

                    RegionAffine = ModelRegion.AffineTransRegion(mat2dMatching, "nearest_neighbor");
                    if (SearchRegion == null)
                    {
                        if (null != reduceImage) reduceImage.Dispose();
                        RegionAffine = RegionAffine.DilationCircle(60.0);

                        reduceImage = testImage.ReduceDomain(RegionAffine);

                    }
                    mat2dMatching = matchingTool.TestimageToRefImage();
                    //System.Windows.Forms.MessageBox.Show("useMatching");
                }
                else
                {
                    Util.Notify(Name + "依赖的定位工具执行失败", true);
                    return false;
                }
            }
            /////////////////////////////////////////////////////////////////////////////////////////////////////////////



            if (DetectShapeModel(reduceImage) == false)
            {
                reduceImage.Dispose();
                return false;
            }
            reduceImage.Dispose();
            RuningFinish = true;
            //查找结果更新
            if (NotifyIconObserver != null)
            {
                NotifyIconObserver(MatchingStatus.UpdateDetectiongResult);
            }

            return true;
        }


        /// <summary>
        /// 创建模板图形
        /// </summary>
        public void InspectShapeModel()
        {
            HRegion tmpReg;
            HImage tmpImg;

            if (ROIImage == null)
            {
                if (NotifyIconObserver != null)
                {
                    NotifyIconObserver(MatchingStatus.ErrNoModelDefined);
                }
                return;
            }

            PyramidImages = trainingImage.InspectShapeModel(out tmpReg,maxPyramidLevel,ParameterSet.Contrast);
            tmpImg = ROIImage.InspectShapeModel(out PyramidROIs, maxPyramidLevel, ParameterSet.Contrast);
            if (NotifyIconObserver != null)
            {
                NotifyIconObserver(MatchingStatus.UpdateXLD);
                NotifyIconObserver(MatchingStatus.UpdatePyramid);
            }
        }

        /// <summary>
        /// 对裁剪后的图像做步长确定
        /// </summary>
        public void DetermineStepRanges()
        {
            double vald = 0.0;
            HTuple paramValue = new HTuple();
            HTuple paramList = new HTuple();
            string[] paramRange = { "scale_step", "angle_step" };

            if (ROIImage == null)
            {
                if (NotifyIconObserver != null)
                {
                    NotifyIconObserver(MatchingStatus.ErrNoModelDefined);
                }
                return;
            }

            try
            {
                //参数定义
                paramList = ROIImage.DetermineShapeModelParams(ParameterSet.PyramidLevel,
                                                            ParameterSet.StartingAngle,
                                                            ParameterSet.AngleExtent,
                                                            ParameterSet.MinScale,
                                                            ParameterSet.MaxScale,
                                                            ParameterSet.Optimization,
                                                            ParameterSet.Metric,
                                                            ParameterSet.Contrast,
                                                            ParameterSet.MinContrast,
                                                            paramRange,
                                                            out paramValue);
            }
            catch (HOperatorException ex)
            {
                ExceptionText = ex.Message;
                Util.writelogsss(ex.Message);
                if (NotifyParamObserver != null)
                {
                    NotifyParamObserver(MatchingParam.H_ERR_MESSAGE);
                }
                return;
            }

            for (int i = 0; i < paramList.Length; i++)
            {
                switch (paramList[i].S)
                {
                    case MatchingParam.AUTO_ANGLE_STEP:
                        vald = paramValue[i].D;

                        angleStepUpB = vald * 5.0;
                        angleStepLowB = vald / 5.0;
                        ParameterSet.AngleStep = vald;
                        if (NotifyParamObserver != null)
                        {
                            NotifyParamObserver(MatchingParam.RANGE_ANGLE_STEP);
                        }
                        break;
                    case MatchingParam.AUTO_SCALE_STEP:
                        vald = paramValue[i].D;

                        scaleStepUpB = vald * 5.0;
                        scaleStepLowB = vald / 5.0;
                        ParameterSet.ScaleStep = vald;
                        if (NotifyParamObserver != null)
                        {
                            NotifyParamObserver(MatchingParam.RANGE_SCALE_STEP);
                        }
                        break;
                    default:
                        break;
                }
            }
        }


        /// <summary>
        /// 对裁剪后的图像确定形状模型的参数
        /// </summary>
        public void DetermineShapeParameter()
        {
            double vald;
            int vali, count;
            HTuple paramValue = new HTuple();
            HTuple paramList = new HTuple();

            if (ROIImage == null)
            {
                if (NotifyIconObserver != null)
                {
                    NotifyIconObserver(MatchingStatus.ErrNoModelDefined);
                }
                return;
            }

            try
            {
                paramList = ROIImage.DetermineShapeModelParams(ParameterSet.PyramidLevel,
                                                             ParameterSet.StartingAngle,
                                                             ParameterSet.AngleExtent,
                                                             ParameterSet.MinScale,
                                                             ParameterSet.MaxScale,
                                                             ParameterSet.Optimization,
                                                             ParameterSet.Metric,
                                                             ParameterSet.Contrast,
                                                             ParameterSet.MinContrast,
                                                             ParameterSet.GetAutoParList(),
                                                             out paramValue);
            }
            catch (HOperatorException ex)
            {
                ExceptionText = ex.Message;
                Util.writelogsss(ex.Message);
                if (NotifyParamObserver != null)
                {
                    NotifyParamObserver(MatchingParam.H_ERR_MESSAGE);
                }
                return;
            }

            count = paramList.Length;

            for (int i = 0; i < count; i++)
            {
                switch (paramList[i].S)
                {
                    case MatchingParam.AUTO_ANGLE_STEP:
                        vald = paramValue[i].D;

                        if (vald > angleStepUpB)
                            vald = angleStepUpB;
                        else if (vald < angleStepLowB)
                            vald = angleStepLowB;

                        ParameterSet.AngleStep = vald;
                        break;
                    case MatchingParam.AUTO_CONTRAST:
                        vali = paramValue[i].I;

                        if (vali > contrastUpB)
                            vali = contrastUpB;
                        else if (vali < contrastLowB)
                            vali = contrastLowB;

                        minContrastUpB = vali;
                        ParameterSet.Contrast = vali;

                        InspectShapeModel();
                        break;
                    case MatchingParam.AUTO_MIN_CONTRAST:
                        vali = paramValue[i].I;

                        if (vali > minContrastUpB)
                            vali = minContrastUpB;
                        else if (vali < minContrastLowB)
                            vali = minContrastLowB;

                        ParameterSet.MinContrast = vali;
                        break;
                    case MatchingParam.AUTO_NUM_LEVEL:
                        vali = paramValue[i].I;

                        if (vali > pyramLevUpB)
                            vali = pyramLevUpB;
                        else if (vali < pyramLevLowB)
                            vali = pyramLevLowB;

                        ParameterSet.PyramidLevel = vali;
                        break;
                    case MatchingParam.AUTO_OPTIMIZATION:
                        ParameterSet.Optimization = paramValue[i].S;
                        break;
                    case MatchingParam.AUTO_SCALE_STEP:
                        vald = paramValue[i].D;

                        if (vald > scaleStepUpB)
                            vald = scaleStepUpB;
                        else if (vald < scaleStepLowB)
                            vald = scaleStepLowB;

                        ParameterSet.ScaleStep = vald;
                        break;
                    default:
                        break;
                }
                if (NotifyParamObserver != null)
                {
                    NotifyParamObserver(paramList[i].S);
                }

            }

            if (count != 0)
                createNewModelID = true;
        }

        /// <summary>
        /// 获取角度/比例步长的范围
        /// </summary>
        public int[] GetStepRange(string param)
        {
            int[] range = new int[2];

            switch (param)
            {
                case MatchingParam.RANGE_ANGLE_STEP:
                    range[0] = (int)(angleStepLowB * 10.0 * 180.0 / Math.PI); //low
                    range[1] = (int)(angleStepUpB * 10.0 * 180.0 / Math.PI);  //up
                    break;
                case MatchingParam.RANGE_SCALE_STEP:
                    range[0] = (int)(scaleStepLowB * 1000.0); //low
                    range[1] = (int)(scaleStepUpB * 1000.0);  //up
                    break;
                default:
                    break;
            }
            return range;
        }

        public void ResetMatchingResult()
        {
            if (matchingResult!=null)
            {
                matchingResult.Reset();
            }
        }
        public override void Run(HImage image)
        {
            if(beUseCon3D)
            {
                image = the3Dto2DImage;
            }
            //theshowimage = image;
            IsOk = true;
            base.Run(image);
            this.AllName = "";
            this.Target = "";
            this.AllName = "," + this.Name;
            this.Target = ",0";
            this.MaxLimit = ",1";
            this.MinLimit = ",0";
            this.Standar = ",0.3";

            HTuple t1, t2;
            HOperatorSet.CountSeconds(out t1);
            testImage = image;
            if (Enable == false)
            {
                IsOk = true;
                return;
            }
            InitMatchingResult();
            matchingResult.Reset();

            bool bret = true;
            if (null == mat2dManger) bret = DetectShapeModel(false);
            else bret = DetectShapeModel(mat2dManger.UseMat2D);

            if (bret && matchingResult.Score != null && matchingResult.Score.Length > 0)
            {
                base.Result = matchingResult.Score.TupleMin().D.ToString("f2");
            }
            else
            {
                matchingResult.Score = 0.0;
                base.Result = "0";
            }
            this.Target = ","+ matchingResult.Score.TupleMin().D.ToString("f3");

            int ncount = matchingResult.Score.TupleLength();
            if (ncount!= ParameterSet.NumMatches)
            {
                base.IsOk = base.isRealOk= false;
                base.Result = "查找个数不匹配-"+ ncount.ToString();
            }
            else
            {
                if (double.Parse(base.Result) > base.Min)
                {
                    base.IsOk = true;
                    base.isRealOk = true;
                }
                else
                {
                    base.IsOk = false;
                    if (base.Result == "0")
                    {
                        resultType = RESULTTYPE.s_SCORE_0;
                    }
                    else resultType = RESULTTYPE.s_SCORE_LOW;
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
            if (viewCtrl != null)
            {
                if (matchingResult!=null)
                {
                    DetectionContour = matchingResult.GetDetectionResults();
                }
               
                if (DetectionContour != null)
                {
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH,1);
                    viewCtrl.AddIconicVar(detectionContour);
                }
                if (SearchRegion != null)
                {
                    string color = IsOk ? "blue" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                    viewCtrl.AddIconicVar(SearchRegion);
                }
                else if (RegionAffine != null)
                {
                    string color = IsOk ? "blue" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                    viewCtrl.AddIconicVar(RegionAffine);
                }
                if ((null!=matchingResult.Row) && (matchingResult.Row.D>0.0))
                {
                    HObject cross=null;
                   string  color = IsOk ? "#FFAA00" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);

                    HTuple row = matchingResult.Row;
                    HTuple col = matchingResult.Col- 100;
                    int x = row.TupleInt();
                    int y = col.TupleInt();
                    HWndMessage message = new HWndMessage(Name, x, y , 10, color);
                    viewCtrl.AddIconicVar(message);


                    //int ncount = matchingResult.Score.TupleLength();
                    //string color;
                    //for (int i = 0; i < ncount; i++)
                    //{
                    //    color = matchingResult.Score[i].D > base.Min ? "green" : "red";
                    //    if (null!= cross)
                    //    {
                    //        cross.Dispose();
                    //    }
                    //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    //    viewCtrl.AddIconicVar(cross);

                    //}
                    if (IsOk)
                    {
                        HOperatorSet.GenCrossContourXld(out cross, matchRow, matchCol, 100, matchPhi);
                        if (cross != null)
                        {
                            viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                            color = IsOk ? "blue" : "red";

                            viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                            viewCtrl.AddIconicVar(cross);
                        }
                    }

                }


                //HWndMessage message = null;
                //string s = "R: " + matchRow.D.ToString("0.00");

                //message = new HWndMessage(s, 10, 20 + textColumn * 1200, 18, "green");

                //viewCtrl.AddIconicVar(message);

                //s = "C: " + matchCol.D.ToString("f2");
                //message = new HWndMessage(s, 210, 20 + textColumn * 1200, 18, "green");
                //viewCtrl.AddIconicVar(message);

                //s = "θ: " + matchPhi.D.ToString("f2");
                //message = new HWndMessage(s, 410, 20 + textColumn * 1200, 18, "green");
                //viewCtrl.AddIconicVar(message);


            }
        }
        public override bool SerializeCheck()
        {
            if (trainingImage == null || trainingImage.IsInitialized() == false)
            {
                ExceptionText = "图像未注册";
                return false;
            }
            if (ParameterSet == null)
            {
                ExceptionText = "匹配参数异常";
                return false;
            }
            if (ROIList == null || ROIList.Count < 1)
            {
                ExceptionText = "未定义模板区域";
                return false;
            }
            if (createNewModelID)
            {
                if (!CreateShapeModel())
                {
                    ExceptionText = "模板未生成";
                    return false;
                }
            }
            if (shapeModel == null || shapeModel.IsInitialized() == false)
            {
                ExceptionText = "模板未生成";
                return false;
            }
            ////序列化尝试
            try
            {
                using (Stream objectStream = new MemoryStream())
                {
                    IFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(objectStream, this);
                }

            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                ExceptionText = "模板匹配数据保存失败!,请检查设置.";
                return false;
            }
            return true;
        }

        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit==null)
            {
                settingUnit = new MatchingToolUnit(this);
            }
            return settingUnit;
        }

        public override string GetToolType()
        {
            return toolType;
        }
        public override void ClearTestData()
        {
            base.ClearTestData();
            NotifyIconObserver = null;
            NotifyParamObserver = null;
        }
        public override void Close()
        {
            try
            {
                base.Close();
                DisposeHobject(trainingImage);
                ParameterSet = null;
                if (shapeModel != null && shapeModel.IsInitialized())
                {
                    shapeModel.Dispose();
                }
                refCoordinates = null;

                DisposeHobject(ROIModel);
                DisposeHobject(ROIImage);
                NotifyIconObserver = null;
                NotifyParamObserver = null;
            }
            catch (Exception ex)
            {
                Util.writelogsss(ex.Message);
                Util.Notify("匹配工具删除异常");
            }

        }

        public HTuple GetRefPoint()
        {
            return refCoordinates;
        }

        public HTuple GetMatchingPoint()
        {
            MatchingResult result =matchingResult;
            if (result.Count==0)
            {
                return null;
            }
            HTuple resultPos = new HTuple(result.Row, result.Col, result.Angle);
            return resultPos;
        }

        public HImage GetTrainingImage()
        {
            return trainingImage;
        }
    }
}

