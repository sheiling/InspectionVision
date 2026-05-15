/*
参考halcon示例:find_text_dongle.hdev
    
当前正邦软件ocr参数有 
1.字符宽度 
2.字符高度
3.笔画宽度
4.最小片段
5.行最大数量
6.字符数量
7.基线公差
8.黑色背景
9.存在标点符号
10.全大写
11.联通片段
12.去除背景横线

*/


using System;
using HalconDotNet;
using Yoga.ImageControl;
/// <summary>
/// ocr工具
/// </summary>
namespace Yoga.Tools.OcrHand
{
    [Serializable]
    public class OcrHandTool : ToolBase, IToolRun, IToolEnable, IOCRTool
    {
        #region 字段

        /// <summary>
        /// ocr字库文件路径
        /// </summary>
        string ocrClassifierPath;
        private static string toolType = "OCR分割识别";

        /// <summary>
        /// ocr分类器
        /// </summary>
        [NonSerialized]
        HOCRMlp ocrMpl = new HOCRMlp();
        [NonSerialized]
        HOCRCnn ocrCnn = new HOCRCnn();
        [NonSerialized]
        Classifier classifier;
        /// <summary>
        /// 查找到的文字结果
        /// </summary>
        [NonSerialized]
        private HObject textHObject;

        [NonSerialized]
        private HObject textOneHObject;

        [NonSerialized]
        private HObject textAnthoerHobject;//识别的字符多出来的

        [NonSerialized]
        private string resultText = "";

        HHomMat2D mat2dMatching;
        HHomMat2D mat2dRotate;


        double dynThreadVal = 13;
        double closeCircleRadius=5;
        double openCircleRadius=1;
        double minCharArea = 10;
        double maxCharArea = 99999;



        private int charHeight = 100;
        /// <summary>
        /// 文字极性 默认为both
        /// </summary>
        private string polarity = "dark_on_light";
        /// <summary>
        /// 最小文字高度 
        /// </summary>
        private int minCharHeight =8;

        private int minCharWidth = 5;

        private int maxCharWidth = 150;

        private int charWidth = 40;

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        /// <summary>
        /// 模板图像上的要查找的的区域region
        /// </summary>
        private HRegion modelRegion = new HRegion();

        private HObject hRegionCharacterObj = new HObject();

        private HShapeModel[] shapeCharacterModel;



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

       

        public string ResultText
        {
            get
            {
                return resultText;
            }
        }

        public string OcrClassPath
        {
            get
            {
                return ocrClassifierPath;
            }

            set
            {
                ocrClassifierPath = value;
            }
        }


        public int MinCharHeight
        {
            get
            {
                return minCharHeight;
            }

            set
            {
                minCharHeight = value;
            }
        }

    
        /// <summary>
        /// 正则表达式
        /// </summary>
        public string Expression
        {
            get
            {
                return expression;
            }

            set
            {
                expression = value;
            }
        }


        public int CharHeight
        {
            get
            {
                return charHeight;
            }

            set
            {
                charHeight = value;
            }
        }



        public int MinCharWidth
        {
            get
            {
                return minCharWidth;
            }

            set
            {
                minCharWidth = value;
            }
        }

        public int MaxCharWidth
        {
            get
            {
                return maxCharWidth;
            }

            set
            {
                maxCharWidth = value;
            }
        }

        public double DynThreadVal
        {
            get
            {
                return dynThreadVal;
            }

            set
            {
                dynThreadVal = value;
            }
        }

        public double CloseCircleRadius
        {
            get
            {
                return closeCircleRadius;
            }

            set
            {
                closeCircleRadius = value;
            }
        }

        public double OpenCircleRadius
        {
            get
            {
                return openCircleRadius;
            }

            set
            {
                openCircleRadius = value;
            }
        }

        public double MinCharArea
        {
            get
            {
                return minCharArea;
            }

            set
            {
                minCharArea = value;
            }
        }

        public double MaxCharArea
        {
            get
            {
                return maxCharArea;
            }

            set
            {
                maxCharArea = value;
            }
        }

        public int CharWidth
        {
            get
            {
                return charWidth;
            }

            set
            {
                charWidth = value;
            }
        }


        #endregion
        public OcrHandTool(int settingIndex)
        {
            base.settingIndex = settingIndex;

            Min = 0.6;
        }
        public void CreateOCRTool()
        {
            if (ocrClassifierPath == null || ocrClassifierPath.Length < 1||System.IO.File.Exists(ocrClassifierPath)==false)
            {
                throw new Exception("字库文件加载异常");
            }
            if (ocrClassifierPath.EndsWith("omc"))
            {
                classifier = Classifier.MPL;
            }
            else if (ocrClassifierPath.EndsWith("occ"))
            {
                classifier = Classifier.CNN;
            }
            else
            {
                throw new Exception("字库文件加载异常");

            }

            switch (classifier)
            {
                case Classifier.MPL:
                    if (ocrMpl != null)
                    {

                        ocrMpl.Dispose();
                    }
                    ocrMpl = new HOCRMlp();
                    ocrMpl.ReadOcrClassMlp(ocrClassifierPath);
                    break;
                case Classifier.CNN:
                    if (ocrCnn != null)
                    {

                        ocrCnn.Dispose();
                    }
                    ocrCnn = new HOCRCnn();
                    ocrCnn.ReadOcrClassCnn(ocrClassifierPath);
                    break;
                default:
                    break;
            }

        }

        public void FindMark()
        {

            if (ModelRegion == null || ModelRegion.IsInitialized() == false)
            {
                RegionAffine = null;
            }

        }
        /// <summary>
        /// ////////////////////////////////////////////
        /// </summary>
        /// <param name="useMatching"></param>
        /// 
        public void TrainingCharacter(HImage image,bool useMatching)
        {
            base.Run(image);

            base.TestImage = image;
            HImage findImage;
            resultText = "";
            textHObject = null;
            textOneHObject = null;
            //GenSearchRegion();
            mat2dMatching = null;
            mat2dRotate = null;
            if (ModelRegion == null || ModelRegion.IsInitialized() == false)
            {
                findImage = testImage.CopyImage();
                RegionAffine = null;
            }
            else
            {
                if (useMatching && testImage != TrainImage)
                {
                    IMatching matchingTool = mat2dManger.MatchingTool;
                    mat2dMatching = matchingTool.RefImageToTestImage();

                    if (matchingTool != null && mat2dMatching != null && ModelRegion != null)
                    {

                        RegionAffine = ModelRegion.AffineTransRegion(mat2dMatching, "nearest_neighbor");

                        mat2dMatching = matchingTool.TestimageToRefImage();
                        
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
                findImage = TestImage.Clone();
                if (findImage.CountChannels() == 3)
                {
                    HImage tmp = findImage.Rgb1ToGray();
                    findImage.Dispose();
                    findImage = tmp;
                }
                HImage angleImg = null;
                if (Polarity == "light_on_dark")
                {
                    angleImg = findImage.InvertImage();
                }
                else
                {
                    angleImg = findImage.Clone();
                }
                findImage = findImage.ReduceDomain(RegionAffine);
            }
            /////////////
            //动态阈值
            HImage meanImage = RegionAffine.RegionToMean(findImage);

            string lightDark = "light";
            if (Polarity != "light_on_dark")
            {
                lightDark = "dark";
            }
            HRegion regionDynThresh = findImage.DynThreshold(meanImage, dynThreadVal, lightDark);
            meanImage.Dispose();
            //形态筛选
            HRegion regionClosing = regionDynThresh.ClosingRectangle1(1,5);
            regionDynThresh.Dispose();

            HRegion ConnectedRegions1 = regionClosing.Connection();
            regionClosing.Dispose();
            HRegion hSelectRegion =  ConnectedRegions1.SelectShape("area", "and", MinCharArea, MaxCharArea);
            ConnectedRegions1.Dispose();

            HRegion selectShape3 = hSelectRegion.SelectShape("height", "and", minCharHeight, charHeight);
            hSelectRegion.Dispose();
            HRegion sortRegion = selectShape3.SortRegion("upper_left", "true", "column");
            selectShape3.Dispose();
            int num = sortRegion.CountObj();

            shapeCharacterModel = new HShapeModel[num];
         
            if (null != hRegionCharacterObj)
                hRegionCharacterObj.Dispose();
            hRegionCharacterObj = new HObject();
            hRegionCharacterObj.GenEmptyObj();
            //rectangle = new HRegion();
            //rectangle.GenEmptyRegion();

            double row, col, phi, len1, len2 = 0.00;
            for (int idx = 1; idx <= num; idx++)
            {
                HRegion hselectOne = sortRegion.SelectObj(idx);
                hselectOne.SmallestRectangle2(out row, out col, out phi, out len1, out len2);
                HRegion hTempRegion = new HRegion();
                hTempRegion.GenEmptyRegion();
                hTempRegion.GenRectangle2(row, col, phi, len1, len2);
                hTempRegion = hTempRegion.DilationRectangle1(2, 2);
        
                HOperatorSet.ConcatObj(hRegionCharacterObj, hTempRegion, out hRegionCharacterObj);
                int nn = hRegionCharacterObj.CountObj();

                HImage hReduce = findImage.ReduceDomain(hTempRegion);
                hselectOne.Dispose();
                hTempRegion.Dispose();

                shapeCharacterModel[idx-1] = hReduce.CreateScaledShapeModel(4,
                                          -((new HTuple(60))).TupleRad(),
                                          ((new HTuple(120))).TupleRad(),
                                         "auto",
                                         0.9,
                                         1.1,
                                        "auto",
                                          "auto",
                                          "use_polarity",
                                           "auto",
                                           "auto");
                hReduce.Dispose();
                HXLDCont hContour = shapeCharacterModel[idx-1].GetShapeModelContours(1);
                hContour.Dispose();

            }

            textOneHObject = hRegionCharacterObj;
            sortRegion.Dispose();
            findImage.Dispose();
            RuningFinish = true;
        }


        public bool FindText2( bool useMatching)
        {
            if("([A-Z]{2}[0-9]{6}/[0-9]{4})" == expression)
            {
                System.Windows.Forms.MessageBox.Show("请输入正则表达式");
                return false;
            }
            HImage findImage;
            HImage findSubImage =new HImage();
            HObject RegionAffine2 = new HObject();
            resultText = "";
            textHObject = null;
            textOneHObject = null;
            if (textAnthoerHobject != null && textAnthoerHobject.IsInitialized())
            {
                textAnthoerHobject.Dispose();
            }
            mat2dMatching = null;
            mat2dRotate = null;
            if (ModelRegion == null || ModelRegion.IsInitialized() == false)
            {
                findImage = testImage.CopyImage();
                RegionAffine = null;
                Common.Util.Notify("ModelRegion is null");
                return false;
            }
            else
            {
                if (useMatching /*&& testImage != TrainImage*/)
                {
                    IMatching matchingTool = mat2dManger.MatchingTool;
                    mat2dMatching = matchingTool.RefImageToTestImage();

                    if (matchingTool != null && mat2dMatching != null && ModelRegion != null)
                    {
                        RegionAffine = ModelRegion.AffineTransRegion(mat2dMatching, "nearest_neighbor");
                        HOperatorSet.AffineTransRegion(hRegionCharacterObj, out RegionAffine2, mat2dMatching, "nearest_neighbor");
                        mat2dMatching = matchingTool.TestimageToRefImage();
                        //////////////////解决识别的字符两头还有其他不需要识别的字符的问题///////////////////////////////////////////////////
                        HRegion hRegionAffine2 = new HRegion(RegionAffine2);
                        HRegion hUnion = hRegionAffine2.Union1();
                        HRegion hClosing = hUnion.ClosingRectangle1(100, 1);
                        HRegion hDalitation = hClosing.DilationRectangle1(2, 2);
                        findImage = TestImage.Clone();

                        HImage hReduceDiff = findImage.ReduceDomain(RegionAffine);

                        string lightdark = "light";
                        if (Polarity != "light_on_dark")
                        {
                            lightdark = "dark";
                        }
                        HImage hMeanImage = RegionAffine.RegionToMean(hReduceDiff);

                        HRegion regionDynThresh = hReduceDiff.DynThreshold(hMeanImage, dynThreadVal, lightdark);

                        HRegion hDifference = regionDynThresh.Difference(hDalitation);

                        HRegion ConnectedRegions1 = hDifference.Connection();

                        HRegion selectShape = ConnectedRegions1.SelectShape("height", "and", minCharHeight, charHeight);
                        hMeanImage.Dispose();

                        hUnion.Dispose();
                        hClosing.Dispose();
                        hDalitation.Dispose();
                        hDifference.Dispose();
                        hDifference.Dispose();
                        hReduceDiff.Dispose();
                        regionDynThresh.Dispose();
                        ConnectedRegions1.Dispose();

                        if (selectShape.Area > MinCharArea)//
                        {
                            textAnthoerHobject =  new HObject(selectShape);
                            selectShape.Dispose();
                            RegionAffine2.Dispose();
                            findImage.Dispose();

                            Common.Util.Notify("OCR RegionSide has Character");

                            return false;
                        }
                        else
                        {
                            selectShape.Dispose();
                        }
                        ////////////////////////////////////////////////////////////////////

                    }
                    else
                    {
                        Common.Util.Notify("matchingTool is null");
                        return false;
                    }
                }
                else
                {
                    RegionAffine = ModelRegion.Clone();
                    Common.Util.Notify("not use matchingTool ");

                    return false;
                }

                //findImage = TestImage.Clone();
                if (findImage.CountChannels() == 3)
                {
                    HImage tmp = findImage.Rgb1ToGray();
                    findImage.Dispose();
                    findImage = tmp;
                }


            //    HTuple angle;

            //    HImage angleImg = null;
            //    if (Polarity == "light_on_dark")
            //    {
            //        angleImg = findImage.InvertImage();
            //    }
            //    else
            //    {
            //        angleImg = findImage.Clone();
            //    }
            //    HOperatorSet.TextLineOrientation(RegionAffine, angleImg, CharHeight, (new HTuple(-30)).TupleRad()
            //, (new HTuple(30)).TupleRad(), out angle);

            //    angleImg.Dispose();

            //    mat2dRotate = new HHomMat2D();
            //    HTuple t = angle.TupleDeg();
            //    Common.Util.Notify(string.Format("{0}文字角度{1:f2}°", Name, t.D));
            //    mat2dRotate.VectorAngleToRigid(0, 0, 0, 0, 0, -angle);

            //    RegionAffine = RegionAffine.AffineTransRegion(mat2dRotate, "nearest_neighbor");
            //    HOperatorSet.AffineTransRegion(RegionAffine2, out RegionAffine2, mat2dMatching, "nearest_neighbor");

            //    findImage = findImage.AffineTransImage(mat2dRotate, "constant", "false");
                //findImage = findImage.ReduceDomain(RegionAffine);

                findSubImage = findImage.ReduceDomain(RegionAffine);

                //mat2dRotate.VectorAngleToRigid(0, 0, -angle, 0, 0, 0);
            }

            HTuple Row, Col, Angle, ScaleRow, Score;

            HTuple row1, col1;
            HHomMat2D homMat2d = new HHomMat2D();
            if (hOcrRegion != null && hOcrRegion.IsInitialized())
            {
                hOcrRegion.Dispose();
            }
            hOcrRegion = new HObject();
            hOcrRegion.GenEmptyObj();
            string strFind="";
            HTuple hScore=new HTuple();
            int nlen = hRegionCharacterObj.CountObj();

            for (int idx = 0; idx < nlen;idx++)
            {
                //if(null != rectangleCharacter[idx])
                {

                    HObject  hSelectOne = RegionAffine2.SelectObj(idx+1);
                    HRegion hSelectOneRegion = new HRegion(hSelectOne);
                    HRegion hDilation = hSelectOneRegion.DilationRectangle1(15, 15);

                    HImage hFind = findSubImage.ReduceDomain(hDilation);
                    hDilation.Dispose();
                    HXLDCont hContour = shapeCharacterModel[idx].GetShapeModelContours(1);
                    hFind.FindScaledShapeModel(shapeCharacterModel[idx],
                            -((new HTuple(60))).TupleRad(),
                           ((new HTuple(120))).TupleRad(),
                            0.9,
                            1.1,
                           0.25,
                             1,
                           0.5,
                            "least_squares",
                            0,
                             0.75,
                            out Row,
                            out Col,
                            out Angle,
                            out ScaleRow,
                            out Score);

                    hFind.Dispose();
                    hContour.Dispose();
                    HImage hReduce = null;
                    HImage hAffineImage = null;
                    if (Score.TupleLength() > 0)
                    {
                        hSelectOneRegion.AreaCenter(out row1, out col1);
                        homMat2d.VectorAngleToRigid(Row, Col, Angle, row1, col1, 0);
                        hAffineImage = findImage.AffineTransImage(homMat2d, "constant", "false");


                        hReduce = Score.D > 0.68 ? hAffineImage.ReduceDomain(hSelectOneRegion) : findImage.ReduceDomain(hSelectOneRegion);
                        ///////
                    }
                    else
                    {
                        Score = 0.88;
                        hReduce =  findImage.ReduceDomain(hSelectOneRegion);

                        //Score = 0.0;
                        //strFind += "?";
                        //hScore.Append(Score);

                    }

                    HImage hMeanImage =  hSelectOneRegion.RegionToMean(hReduce);

                        string lightdark = "light";
                        if(Polarity != "light_on_dark")
                        {
                            lightdark = "dark";
                        }

                        hSelectOne.Dispose();
                        HRegion regionDynThresh = hReduce.DynThreshold(hMeanImage, dynThreadVal, lightdark);
                        hMeanImage.Dispose();
                        if(hAffineImage!=null && hAffineImage.IsInitialized())
                           hAffineImage.Dispose();
                        //形态筛选
                        HRegion regionClosing = regionDynThresh.ClosingCircle(closeCircleRadius);

                        HRegion ConnectedRegions1 = regionClosing.Connection();
                        regionClosing.Dispose();

                        HRegion selectShape3 = ConnectedRegions1.SelectShape("height", "and", minCharHeight, charHeight);
                        ConnectedRegions1.Dispose();

                        HRegion hSelectMaxArea = selectShape3.SelectShapeStd("max_area", 70);
                        HRegion hSelect = hSelectMaxArea.Intersection(regionDynThresh);
                        regionDynThresh.Dispose();
                        hSelectMaxArea.Dispose();
                        selectShape3.Dispose();

                        if (hSelect.Area > 0)
                             HOperatorSet.ConcatObj(hOcrRegion, hSelect, out hOcrRegion);
                        else
                        {
                            HOperatorSet.ConcatObj(hOcrRegion, hSelectOneRegion, out hOcrRegion);
                            strFind += "?";
                            continue;
                        }
                        int nlen1 = hOcrRegion.CountObj();

                        HTuple confidence = null;
                        HTuple classVal = null;

                        HImage ocrImg = null;
                        if (Polarity == "light_on_dark")
                        {
                            ocrImg = hReduce.InvertImage();
                        }
                        else
                        {
                            ocrImg = hReduce.Clone();
                        }

                        switch (classifier)
                        {
                            case Classifier.MPL:
                                HOperatorSet.DoOcrSingleClassMlp(hSelect, ocrImg, ocrMpl, 1, out classVal, out confidence);
                                break;
                            case Classifier.CNN:
                                HOperatorSet.DoOcrSingleClassCnn(hSelect, ocrImg, ocrCnn, 1, out classVal, out confidence);
                                break;
                            default:
                                break;
                        }


                        hReduce.Dispose();
                        ocrImg.Dispose();
                        string s = classVal;
                        if (expression.Substring(idx, 1) == s)
                        {
                            strFind += s;
                            if (Score.D <= 0.65) Score = 0.85;

                        }
                        else//特殊处理
                        {
                            if( ("o" == s || "O" == s) && ("0" == expression.Substring(idx, 1)))
                            {
                                if (Score.D <= 0.65) Score = 0.85;

                                strFind += "0";
                                Common.Util.Notify("000000");
                            }
                            else if(("0" == s ) && ("o" == expression.Substring(idx, 1) || "O" == expression.Substring(idx, 1)))
                            {
                                strFind += expression.Substring(idx, 1);
                                Common.Util.Notify("000000");
                            }
                            else
                                strFind += "?";                      
                        }

                    hScore.Append(Score);
                    hSelect.Dispose();
                    hSelectOneRegion.Dispose();
                }
            }
            //mat2dMatching = matchingTool.TestimageToRefImage();

            if (textHObject != null && textHObject.IsInitialized())
            {
                textHObject.Dispose();
            }
            textHObject = hOcrRegion;

            resultText = strFind;
            Message = string.Format("识别结果{0}", resultText);

            //结果分数
            Result = hScore.TupleMin().D.ToString("f2");


            RegionAffine2.Dispose();
            findImage.Dispose();
            findSubImage.Dispose();
            return true;
            //hOcrRegion.Dispose();
        }

        ///////////////////////////////////////////////////////////////////////

        public void FindText(bool useMatching)
        {
            //if (testImage.CountChannels() != 1)
            //{
            //    throw new Exception("图像不为单通道图像");
            //}
            HImage findImage;
            resultText = "";
            textHObject = null;
            //GenSearchRegion();
            mat2dMatching = null;
            mat2dRotate = null;
            if (ModelRegion == null || ModelRegion.IsInitialized() == false)
            {
                findImage = testImage.CopyImage();
                RegionAffine = null;
            }
            else
            {
                if (useMatching && testImage != TrainImage)
                {
                    IMatching matchingTool = mat2dManger.MatchingTool;
                    mat2dMatching = matchingTool.RefImageToTestImage();

                    if (matchingTool != null && mat2dMatching !=null && ModelRegion != null)
                    {
                        
                        RegionAffine = ModelRegion.AffineTransRegion(mat2dMatching, "nearest_neighbor");

                        mat2dMatching = matchingTool.TestimageToRefImage();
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

                findImage = TestImage.Clone();
                HTuple angle;
                if (findImage.CountChannels()==3)
                {
                    HImage tmp = findImage.Rgb1ToGray();
                    findImage.Dispose();
                    findImage = tmp;
                }
                HImage angleImg = null;
                if (Polarity == "light_on_dark")
                {
                    angleImg = findImage.InvertImage();
                }
                else
                {
                    angleImg = findImage.Clone();
                }
                HOperatorSet.TextLineOrientation(RegionAffine, angleImg, CharHeight, (new HTuple(-30)).TupleRad()
            , (new HTuple(30)).TupleRad(), out angle);

                angleImg.Dispose();

                mat2dRotate = new HHomMat2D();
                HTuple t = angle.TupleDeg();
                Common.Util.Notify(string.Format("{0}文字角度{1:f2}°",Name,t.D));
                mat2dRotate.VectorAngleToRigid(0, 0, 0, 0, 0, -angle);

                RegionAffine = RegionAffine.AffineTransRegion(mat2dRotate, "nearest_neighbor");

                findImage = findImage.AffineTransImage(mat2dRotate, "constant", "false");
                findImage = findImage.ReduceDomain(RegionAffine);

                mat2dRotate.VectorAngleToRigid(0, 0, -angle, 0, 0, 0);

            }
            //动态阈值
            HImage meanImage= RegionAffine.RegionToMean(findImage);

            string lightDark = "light";
            if (Polarity != "light_on_dark")
            {
                lightDark = "dark";
            }
           HRegion regionDynThresh =findImage.DynThreshold(meanImage, dynThreadVal, lightDark);
           meanImage.Dispose();
            //形态筛选
            HRegion regionClosing = regionDynThresh.ClosingCircle(closeCircleRadius);
            regionDynThresh.Dispose();
            HRegion regionOpening = regionClosing.OpeningCircle(OpenCircleRadius);
            regionClosing.Dispose();
            HRegion ConnectedRegions1 = regionOpening.Connection();
            regionOpening.Dispose();
            //特征筛选
            HRegion SelectShape1 = ConnectedRegions1.SelectShape("area", "and", MinCharArea, MaxCharArea);
            ConnectedRegions1.Dispose();
            HRegion selectShape2 = SelectShape1.SelectShape("width", "and",minCharWidth,maxCharWidth);
            SelectShape1.Dispose();
            HRegion selectShape3 = selectShape2.SelectShape("height", "and", minCharHeight, charHeight);
            selectShape2.Dispose();
            HRegion shaprUnion = selectShape3.Union1();
            selectShape3.Dispose();
            HTuple ho_row1, ho_column1, ho_row2, ho_column2, ho_width, ho_height;
            RegionAffine.SmallestRectangle1(out ho_row1, out ho_column1, out ho_row2, out ho_column2);
            ho_width = ho_column2 - ho_column1;
            ho_height = ho_row2 - ho_row1;

            HRegion RegionDilation1 = shaprUnion.DilationRectangle1(ho_width / 2, 1);
            HRegion RegionDilation2 = shaprUnion.DilationRectangle1(1, ho_height / 2);

            HRegion RegionIntersection1 = RegionDilation1.Intersection(RegionDilation2);

            RegionDilation1.Dispose();
            RegionDilation2.Dispose();
            //文字粘连
            HRegion ConnectedRegions = RegionIntersection1.Connection();
            RegionIntersection1.Dispose();
            HRegion Partitioned= ConnectedRegions.PartitionDynamic(CharWidth, 20);
            ConnectedRegions.Dispose();
            HRegion RegionIntersection2 = Partitioned.Intersection(shaprUnion);
            Partitioned.Dispose();
            shaprUnion.Dispose();

            //判断查找到的文字的行数来判断是否找到文字
            if (textHObject != null && textHObject.IsInitialized())
            {
                textHObject.Dispose();
            }
            //使用正则表达式来筛选文字
            textHObject = RegionIntersection2.SortRegion("upper_left", "true", "column");
            RegionIntersection2.Dispose();
            HTuple confidence=null;
            //查找到的字符串
            HTuple resultClass=null;
            HTuple word=null, score=null;
            //  HImage imgtt = findImage.InvertImage();


            HImage ocrImg = null;
            if (Polarity == "light_on_dark")
            {
                ocrImg = findImage.InvertImage();
            }
            else
            {
                ocrImg = findImage.Clone();
            }


            switch (classifier)
            {
                case Classifier.MPL:
                    HOperatorSet.DoOcrWordMlp(textHObject, ocrImg, ocrMpl, expression.Trim(),
           3, 5, out resultClass, out confidence, out word, out score);
                    break;
                case Classifier.CNN:
                    HOperatorSet.DoOcrWordCnn(textHObject, ocrImg, ocrCnn,expression.Trim(),
           3, 5, out resultClass, out confidence, out word, out score);
                    break;
                default:
                    break;
            }
            ocrImg.Dispose();
            //imgtt.Dispose();
            //取信心与正则表达式的最小值来作为最后识别结果的分值
            HTuple scoreTmp = new HTuple( confidence, score);

            //结果分数
            Result = scoreTmp.TupleMin().D.ToString("f2");
            if (word.Length > 0)
            {
                resultText = word;
            }
            //////////////////////Add by willion ////////////////////////

            for (int i = 0; i < ResultText.Length; i++)
            {
                if (expression.Substring(i,1) != resultText.Substring(i,1))
                {
                    resultText = resultText.Replace(ResultText.Substring(i,1), "?");
                }
            }

            ///////////////////////////////////////////////////////////////////
            Message = string.Format("识别结果{0}", resultText);
            findImage.Dispose();

        }
        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            return new OcrHandToolUnit(this);
        }

        public override string GetToolType()
        {
            return toolType;
        }

        public override void LoadTool()
        {
            base.LoadTool();
            CreateOCRTool();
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
#if false
            FindText(mat2dManger.UseMat2D);
            if (resultText != null && resultText.Length > 0)
            {
                double score = double.Parse(Result);
                if (score >= Min)
                {
                    this.IsOk = true;
                    this.isRealOk = true;
                }

            }
#else
            bool bFind = FindText2(mat2dManger.UseMat2D);

            if (bFind && (resultText != null) && resultText.Length > 0)
            {
                double score = double.Parse(Result);
                if ((score > Min) && (ResultText == expression))
                {
                    this.IsOk = true;
                    this.isRealOk = true;
                }
            }
            if(false == this.IsOk)
            {
                if ((0 == ResultText.Length) )
                {
                    resultType = RESULTTYPE.s_OCR_NULL;
                }
                else
                {
                    resultType = RESULTTYPE.s_OCR_WRONG;

                }

             }


#endif


            HOperatorSet.CountSeconds(out t2);
            double tt = (t2 - t1) * 1000.0;
            RuningFinish = true;
            executionTime = tt;
        }

        public override bool SerializeCheck()
        {
            if (TrainImage == null || TrainImage.IsInitialized() == false)
            {
                ExceptionText = "模板图形未设置";
                return false;
            }
            if (ocrClassifierPath == null || ocrClassifierPath == "")
            {
                ExceptionText = "字库未选择";
                return false;
            }
            if (ModelRegion==null||ModelRegion.IsInitialized()==false)
            {
                 ExceptionText = "查找区域未设置";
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
            if (RegionAffine != null)
            {
                if (mat2dRotate != null)
                {
                    RegionAffine = RegionAffine.AffineTransRegion(mat2dRotate, "nearest_neighbor");
                }
                //if (mat2dMatching != null)
                //{
                //    RegionAffine = RegionAffine.AffineTransRegion(mat2dMatching, "nearest_neighbor");
                //}
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                viewCtrl.AddIconicVar(RegionAffine);
                if ((null != textOneHObject) && textOneHObject.IsInitialized()) viewCtrl.AddIconicVar(textOneHObject);
                if ((null != textAnthoerHobject) && textAnthoerHobject.IsInitialized()) viewCtrl.AddIconicVar(textAnthoerHobject);
                
            }


            if (textHObject != null)
            {
                if (mat2dRotate != null)
                {
                    HOperatorSet.AffineTransRegion(textHObject, out textHObject, mat2dRotate, "nearest_neighbor");
                }

                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "green");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                viewCtrl.AddIconicVar(textHObject);

                HTuple r1, c1, r2, c2, num;
                HOperatorSet.SmallestRectangle1(textHObject, out r1, out c1, out r2, out c2);
                HOperatorSet.CountObj(textHObject, out num);

                if(resultText.Length > 0)
                {
                    HWndMessage message = new HWndMessage(resultText, 10, 100, Math.Abs(c2[0] - c1[0]), "blue");
                    viewCtrl.AddIconicVar(message);
                }

                //for (int i = 0; i < num; i++)
                //{
                //    if (resultText.Length < i)
                //    {
                //        break;
                //    }

                //    //HWndMessage message = new HWndMessage(resultText.Substring(i, 1), r2[i] + 3, c1[i] - 3, Math.Abs(c2[0] - c1[0]), "blue");
                //   

                //    viewCtrl.AddIconicVar(message);
                //}

            }
        }

        public override void SetTrainingImage(HImage image)
        {
            TrainImage = image;
        }

        public string GetOCRResultText()
        {
            return resultText;
        }
    }
}
