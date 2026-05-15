using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Yoga.Common;
using Yoga.Common.Comm;
using Yoga.ImageControl;
using Yoga;
namespace Yoga.Tools
{
    [Serializable]
    public abstract class ToolBase
    {
       public enum RESULTTYPE
        {
           s_OK=0,
           s_SCORE_0,
           s_SCORE_LOW,
           s_BARCODE_NULL,
           s_BARCODE_WRONG,
           s_OCR_NULL,
           s_OCR_WRONG,
        }

        private string tag = "";
        private string name = "";
        private int ccdShotIdx=1;//
        protected Mat2DManger mat2dManger;
        protected int settingIndex = 1;
        protected string note;
        private bool enable = true;
        private string target;
        private double min;
        private double max;
        private string thename="";



        private int count = 1;
        private string allName;
        private string maxLimit;
        private string minLimit;
        private string standar;

        [NonSerialized]
        public const double defaultPhi = 0.00;
        [NonSerialized]
        public const double defaultXY = 0.00;

        //[NonSerialized]
        //public static HImage hMaped;

        public static HImage the3Dto2DImage;
        public static HImage the3DuseImage;

        private HImage the3dimage;

        public List<ROI> ROIList = new List<ROI>();
        [NonSerialized]
        private string result;
        [NonSerialized]
        private bool isOk = true;
        [NonSerialized]
        protected bool isRealOk = false;

        
        [NonSerialized]
        private bool isRuned = false;


        public string traingImagPath;

        #region  对位用字段
        [NonSerialized]
        public HTuple matchRow = 0.0;
        [NonSerialized]
        public HTuple matchCol = 0.0;
        [NonSerialized]
        public HTuple matchPhi = defaultPhi;

        [NonSerialized]
        protected HTuple matchScore;

        //[NonSerialized]
        public tagPos2 markPos= new tagPos2();

        public HTuple hom9PMat2D;//
        //[NonSerialized]
        public  HTuple hom2DWorld2Image;

        [NonSerialized]
        private HTuple homFollowMat2D;//

        [NonSerialized]
        private HTuple homImageMat2D;


        [NonSerialized]
        public string markFrom = "";
        [NonSerialized]
        public string circleFrom = "";

        public string calibFrom = "";
        public string grabImgSelectFrom = "";
        public bool bUseMapImage=true;
        //public bool beUseCon3D = true;
        //public JobStation toolJobSta = JobStation.None;

        [NonSerialized]
        protected int textColumn = 0;

        #endregion
        [NonSerialized]
        public RESULTTYPE resultType =RESULTTYPE.s_OK;

        [NonSerialized]
        private bool runingFinish = false;
        [NonSerialized]
        protected HImage testImage;
        [NonSerialized]
        /// <summary>
        /// 测试图像字典列表
        /// </summary>
        public Dictionary<string, HImage> TestImageDic;

        [NonSerialized]
        public HRegion SearchRegion = new HRegion();

        [NonSerialized]
        public HRegion RegionAffine= new HRegion();

        [NonSerialized]
        public static double Pixel2mm = 0.0;
        [NonSerialized]
        public static HImage hMap = new HImage();


        [NonSerialized]
        public static HTuple hv_rotateCenter = new HTuple();


        //[NonSerialized]
        //public static HTuple[] hom2DTopCam = new HTuple[2];

        /// <summary>
        /// 正则表达式
        /// </summary>
        /// 
        public string expression = "([A-Z]{2}[0-9]{6}/[0-9]{4})";


        [NonSerialized]
        public HObject hOcrRegion = null;

        [NonSerialized]
        public string Message;
        [NonSerialized]
        /// <summary>
        /// 异常内容
        /// </summary>
        public string ExceptionText = "";
        [NonSerialized]
        protected double executionTime = 0;
        [NonSerialized]
        protected ToolsSettingUnit settingUnit;



        //private HImage the3dto2dImage ;

        #region 
        public virtual string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public virtual string Note
        {
            protected set
            {
                note = value;
            }
            get
            {
                if (note == null)
                {
                    note = GetToolType();
                }
                return note;
            }
        }
        /// <summary>
        /// 结果
        /// </summary>
        public virtual string Result
        {
            get
            {
                return result;
            }

            protected set
            {
                result = value;
            }
        }

        public virtual int Count
        {
            get
            {
                return count;
            }

            protected set
            {
                count = value;
            }
        }
        //public virtual bool IsUseMapImage
        //{
        //    get
        //    {
        //        return bUseMapImage;
        //    }
        //    set
        //    {
        //        bUseMapImage = true;
        //    } 
        //}

        #endregion


        public virtual int ShotNo
        {
            get { return ccdShotIdx; }
            set { ccdShotIdx = value; }
        }

        //[Browsable(false)]
        /// <summary>
        /// 是否使能
        /// </summary>
        public virtual bool Enable
        {
            get
            {
                return enable;
            }

            set
            {
                enable = value;
            }
        }
        [Browsable(false)]
        [Description("目标结果")]
        public virtual string Target
        {
            get
            {
                return target;
            }

            set
            {
                target = value;
            }
        }

        [Browsable(false)]

        public virtual double Min
        {
            get
            {
                return min;
            }

            set
            {
                min = value;
            }
        }

        [Browsable(false)]
        public virtual string Names
        {
            get
            {
                return thename;
            }

            set
            {
                thename = value;
            }
        }







        [Browsable(false)]
        public virtual double Max
        {
            get
            {
                return max;
            }

            set
            {
                max = value;
            }
        }

        [Browsable(false)]

        public virtual string MaxLimit
        {
            get
            {
                return maxLimit;
            }

            protected set
            {
                maxLimit = value;
            }
        }
        [Browsable(false)]

        public virtual string MinLimit
        {
            get
            {
                return minLimit;
            }

            protected set
            {
                minLimit = value;
            }
        }

        [Browsable(false)]

        public virtual string Standar
        {
            get
            {
                return standar;
            }

            protected set
            {
                standar = value;
            }
        }

        [Browsable(false)]

        public virtual string AllName
        {
            get
            {
                return allName;
            }

            protected set
            {
                allName = value;
            }
        }

        [Browsable(false)]

        public virtual HImage the3DImage
        {
            get
            {
                return the3dimage;
            }

            protected set
            {
                the3dimage = value;
            }
        }


        public virtual bool IsOk
        {
            get
            {
                return isOk;
            }
            protected set
            {
                isOk = value;
            }
        }

        [Browsable(false)]
        public virtual bool IsRuned
        {
            get
            {
                return isRuned;
            }
             set
            {
                isRuned = value;
            }
        }


        

        public virtual bool IsRealOk()
        {
            return isRealOk;
        }
        public abstract string GetToolType();




        public void SetToolName(string name)
        {
            this.name = name;
        }
        public abstract ToolsSettingUnit GetSettingUnit(HImage image = null);
        public virtual void Run(HImage image)
        {
            IsRuned = true;
            ClearResult();
        }

        public abstract void ShowResult(HWndCtrl viewCtrl);

        public abstract bool SerializeCheck();
        /// <summary>
        /// 依据文件名添加测试图像
        /// </summary>
        public bool AddTestImages(string fileKey)
        {
            if (TestImageDic == null)
            {
                TestImageDic = new Dictionary<string, HImage>();
            }
            if (TestImageDic.ContainsKey(fileKey))
                return false;

            try
            {
                HImage image = new HImage(fileKey);
                TestImageDic.Add(fileKey, image);
            }
            catch (HOperatorException ex)
            {
                Util.writelogsss(ex.Message);
                return false;
            }
            return true;
        }
        [Browsable(false)]
        public double ExecutionTime
        {
            get
            {
                return executionTime;
            }
        }
        /// <summary>
        /// 依据文件名获取测试图像字典中的图像
        /// </summary>
        public HImage GetTestImage(string fileName)
        {
            if ((testImage == null) && (TestImageDic.ContainsKey(fileName)))
                testImage = TestImageDic[fileName];

            return testImage;
        }
        [Browsable(false)]
        public HImage TestImage
        {
            get
            {
                return testImage;
            }
            set
            {
                this.testImage = value;
            }
        }
        /// <summary>
        /// 在图像字典中依据文件名移除测试图片文件
        /// </summary>
        public void RemoveTestImage(string fileName)
        {
            if (TestImageDic.ContainsKey(fileName))
                TestImageDic.Remove(fileName);

            if (TestImageDic.Count == 0)
                testImage = null;
        }
        /// <summary>
        /// 测试图像字典数据清除
        /// </summary>
        public void RemoveTestImage()
        {
            TestImageDic.Clear();
            testImage = null;
        }
        public void SetTestImage(string fileKey)
        {
            testImage = TestImageDic[fileKey];
        }

        public void GenSearchRegion()
        {
            if (SearchRegion == null || SearchRegion.IsInitialized() == false)
            {
                if (ROIList != null)
                {
                    ROI roiSearcch = ROIList.Find(x => x.OperatorFlag == ROIOperation.None);
                    if (roiSearcch != null)
                    {
                        SearchRegion = roiSearcch.GetRegion();
                    }
                }
            }
        }
        /// <summary>
        /// 清除训练过程中产生的资源,例 文字检查训练模型中添加的图像
        /// </summary>
        public virtual void ClearTrainData()
        {

        }
        public virtual void ClearResult()
        {
            //isOk = false;
            isRealOk = false;
            RuningFinish = false;
            //result = "";
            Message = "";
        }
        /// <summary>
        /// 清除测试图像及窗体资源
        /// </summary>
        public virtual void ClearTestData()
        {
            if (TestImageDic != null)
            {
                foreach (var item in TestImageDic)
                {
                    item.Value.Dispose();
                }
            }

            TestImageDic = null;
            if (testImage != null)
            {
                testImage = null;
            }
            if (settingUnit != null)
            {
                settingUnit.Dispose();
            }
            if (mat2dManger != null)
            {
                mat2dManger.SelectMatchingToolObserver = null;
            }
            settingUnit = null;
            //result = "";
            //isOk = false;
        }
        /// <summary>
        /// 删除工具(子类中实现),并清除测试图像资源
        /// </summary>
        public virtual void Close()
        {
            ClearTestData();
        }
        public virtual void LoadTool()
        {

        }

        /// <summary>
        /// 设置训练图像--20171221新增
        /// </summary>
        /// <param name="image"></param>
        public abstract void SetTrainingImage(HImage image);
        public void DisposeHobject(HObject obj)
        {
            if (obj != null && obj.IsInitialized())
            {
                obj.Dispose();
            }
        }

        [Browsable(false)]
        public int SettingIndex
        {
            get
            {
                return settingIndex;
            }
        }
        [Browsable(false)]
        public Mat2DManger Mat2DManger
        {
            get
            {
                if (mat2dManger == null)
                {
                    mat2dManger = new Mat2DManger(this);
                }
                return mat2dManger;
            }
        }
        [Browsable(false)]
        public bool RuningFinish
        {
            get
            {
                return runingFinish;
            }

            set
            {
                runingFinish = value;
            }
        }
        [Browsable(false)]
        public string Tag
        {
            get
            {
                return tag;
            }

            set
            {
                tag = value;
            }
        }


        public  void ReSetTextColumn(int col)
        {
            textColumn = col;
        }

        public  void SetHomMat2D(HTuple mat2d)
        {
            hom9PMat2D = new HHomMat2D(mat2d);
        }
        public void SetHomMatWord2Image2D(HTuple mat2d)
        {
            hom2DWorld2Image = new HHomMat2D(mat2d);
        }



        public static void SetSystem()
        {
            try
            {
                HOperatorSet.SetSystem("clip_region", "false");
                //HOperatorSet.SetSystem("store_empty_region", "true");
                //HOperatorSet.SetSystem("empty_region_result", "true");
                
            }
            catch(HalconException  ex)
            {
                    Util.Notify(ex.GetErrorMessage());
            }
        }

        public static void LoadParameter()
        {
            try
            {
                string filePath = Environment.CurrentDirectory + "\\Pixel2mm.tup";

                HTuple tup;
                HOperatorSet.ReadTuple(filePath, out tup);
                if (tup.TupleLength() > 0)
                {
                    Pixel2mm = tup.D;
                }
                //filePath = Environment.CurrentDirectory + "\\map.tif";
                //hMap.ReadImage(filePath);


                //filePath = Environment.CurrentDirectory  + "\\顶部CCDWorld2Image.tup";
                //HOperatorSet.ReadTuple(filePath, out hom2DTopCamWorld2Image);

            }
            catch (HalconException ex)
            {
                Util.Notify("加载标定文件失败!"+ex.Message);
            }
        }

        public void ShowDetachPartPosCross(HWndCtrl wndCtrl, double qx, double qy, double phi, int idx = 1)
        {
            HTuple row=null , col=null;
            HObject hcross1 = null;
            //HObject hcross2 = null;

            if (null != hom2DWorld2Image)
            {
                if (hom2DWorld2Image.TupleLength() > 0)
                {
                    HOperatorSet.AffineTransPoint2d(hom2DWorld2Image, qx, qy, out col, out row);
                    HOperatorSet.GenCrossContourXld(out hcross1, row, col, 200, phi);
                    wndCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "red");
                    wndCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                    wndCtrl.AddIconicVar(hcross1);
                }

                //if (homImageMat2D.TupleLength() > 0)
                //{
                //    if (ToolsFactory.GtPos.TestPnt[idx - 1].X > 0 && ToolsFactory.GtPos.TestPnt[idx - 1].Y > 0)
                //    {
                //        HOperatorSet.AffineTransPixel(homImageMat2D, ToolsFactory.GtPos.TestPnt[idx - 1].X, ToolsFactory.GtPos.TestPnt[idx - 1].Y, out row, out col);
                //        HOperatorSet.GenCrossContourXld(out hcross2, row, col, 200, phi);
                //        wndCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                //        wndCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                //        wndCtrl.AddIconicVar(hcross2);
                //        if (hom9PMat2D.TupleLength() > 0)
                //        {
                //            HTuple qx1, qy1;
                //            HOperatorSet.AffineTransPoint2d(hom9PMat2D, col, row, out qx1, out qy1);//114.24，447.95
                //            Util.Notify("CCD" + idx.ToString() + "X:" + qx1.D.ToString("f2") + "Y:" + qy1.D.ToString("f2"));

                //        }
                //    }
                //}
            }

            //if (null != hcross1) hcross1.Dispose();
            //if (null != hcross2) hcross2.Dispose();
        }


        public void CalcMarkOffsetTopCam(tagPos2 pos, ref tagPos2 newpos, int idx = 0, bool istest = false)
        {

            HTuple qx1 = 0, qy1 = 0;
            HTuple qx2 = 0, qy2 = 0;
            double offsetX = 0.0;
            double offsetY = 0.0;
            double offsetR = 0.0;
            Result = "";
            newpos.X = offsetX;
            newpos.Y = offsetY;
            newpos.R = offsetR;
            //return;
            if (null == markPos)
            {
                Util.Notify("基准点为空", true);
                newpos.X = newpos.Y = newpos.Z = newpos.R = 0.0;
                return;
            }
            if (null == hom2DWorld2Image)
            {
                Util.Notify("标定文件为空", true);
                newpos.X = newpos.Y = newpos.Z = newpos.R = 0.0;
                return;
            }
            if (hom2DWorld2Image.TupleLength() > 0)
            {
                if ("模板匹配" == GetToolType())
                {
                    HOperatorSet.VectorAngleToRigid(markPos.X, markPos.Y, 0, matchRow, matchCol, matchPhi, out homImageMat2D);
                    offsetR = matchPhi.D - markPos.R;
                }
                else
                {
                    HOperatorSet.VectorAngleToRigid(markPos.X, markPos.Y, markPos.R, matchRow, matchCol, matchPhi, out homImageMat2D);
                    offsetR = matchPhi.D - markPos.R;
                }
                HTuple px1 = 0, py1 = 0;
                HTuple px2 = 0, py2 = 0;

                HTuple newpX = 0.0, newpY = 0.0;
                HTuple newpX2 = 0.0, newpY2 = 0.0;

                HTuple newQX = 0.0, newQY = 0.0;
                HTuple newQX2 = 0.0, newQY2 = 0.0;

                HOperatorSet.AffineTransPoint2d(hom2DWorld2Image, pos.X, pos.Y, out py1, out px1);

                HOperatorSet.AffineTransPixel(homImageMat2D, px1, py1, out newpX, out newpY);

                //HOperatorSet.GenCrossContourXld(out hcross1, newpX, newpY, 36, matchPhi);
                double offsetpx = newpX - px1;
                double offsetpy = newpY - py1;



                if (hom9PMat2D.TupleLength() > 0)
                {
                    HOperatorSet.AffineTransPoint2d(hom9PMat2D, newpY, newpX, out newQX, out newQY);//66.389，447.29
                    Util.Notify("CCD" + idx.ToString() + "X:" + newQX.D.ToString("f2") + "Y:" + newQY.D.ToString("f2"));


                    HOperatorSet.AffineTransPoint2d(hom2DWorld2Image, newQX, newQY, out py2, out px2);//66.389，447.29

                }

                offsetX = Math.Round(newQX.D - pos.X, 2);
                offsetY = Math.Round(newQY.D - pos.Y, 2);
                HTuple deg;
                HOperatorSet.TupleDeg(offsetR, out deg);
                offsetR = Math.Round(deg.D, 3);

                newpos.X = newQX;
                newpos.Y = newQY;
                newpos.R = matchPhi.D;

                if (istest)
                {
                    Util.Notify("CCD" + (idx).ToString() + "料偏移" + (offsetX).ToString("f2") + "/" + (offsetY).ToString("f2") + "/" + offsetR.ToString());
                }
                return;
            }

            if (hom9PMat2D.TupleLength() > 0)
            {


                HOperatorSet.AffineTransPoint2d(hom9PMat2D, markPos.Y, markPos.X, out qx1, out qy1);
                HOperatorSet.AffineTransPoint2d(hom9PMat2D, matchCol, matchRow, out qx2, out qy2);

                if ("模板匹配" == GetToolType())
                {
                    offsetR = matchPhi.D - markPos.R;
                    //if (Math.Abs(offsetR) > 0.0035)//0.2度
                    {
                        //生成图像坐标系的仿射变换
                        HOperatorSet.VectorAngleToRigid(markPos.X, markPos.Y, 0, matchRow, matchCol, matchPhi, out homImageMat2D);

                        //生成机械坐标系的仿射变换
                        HOperatorSet.VectorAngleToRigid(qx1, qy1, 0, qx2, qy2, matchPhi, out homFollowMat2D);
                    }

                    //else
                    //{
                    //    HOperatorSet.VectorAngleToRigid(qx1, qy1, 0, qx2, qy2, 0, out homFollowMat2D);
                    //    //offsetR = 0.0;
                    //}
                }
                else
                {
                    offsetR = matchPhi.D - markPos.R;
                    //if (Math.Abs(offsetR) > 0.0035)//0.2度
                    {
                        HOperatorSet.VectorAngleToRigid(qx1, qy1, markPos.R, qx2, qy2, matchPhi, out homFollowMat2D);
                    }
                    //else
                    //{
                    //    HOperatorSet.VectorAngleToRigid(qx1, qy1, markPos.R, qx2, qy2, markPos.R, out homFollowMat2D);
                    //}
                }

                HTuple newQX = 0.0, newQY = 0.0;
                HTuple newQX2 = 0.0, newQY2 = 0.0;
                HOperatorSet.AffineTransPoint2d(homFollowMat2D, pos.X, pos.Y, out newQX, out newQY);

                offsetX = Math.Round(newQX.D - pos.X, 2);
                offsetY = Math.Round(newQY.D - pos.Y, 2);
                HTuple deg;
                HOperatorSet.TupleDeg(offsetR, out deg);
                offsetR = Math.Round(deg.D, 3);
                Util.Notify("CCD" + idx.ToString() + "X:" + newQX.D.ToString("f2") + "Y:" + newQY.D.ToString("f2")+"R:"+ offsetR.ToString("f2"));

                newpos.X = newQX;
                newpos.Y = newQY;
                newpos.R = matchPhi.D;

                if (istest)
                {
                    Util.Notify("CCD" + (idx ).ToString() + "料偏移" + (offsetX ).ToString("f2") + "/" + (offsetY ).ToString("f2") + "/" + offsetR.ToString());
                }
            }
            else
            {
                offsetX = offsetY = offsetR = 0.0;
                Util.Notify("顶部相机标定文件为空", true);
            }

        }

        public void CalcMarkOffsetBottomCam(ref tagPos2 newpos, bool istest = false)
        {
            HTuple qx1 = 0, qy1 = 0;
            HTuple qx2 = 0, qy2 = 0;
            double offsetX = 0.0;
            double offsetY = 0.0;
            double offsetR = 0.0;
            Result = "";
            //newpos.X = offsetX;
            //newpos.Y = offsetY;
            //newpos.R = offsetR;
            //return;

            if (null == markPos)
            {
                Util.Notify("基准点为空", true);
                newpos.X = newpos.Y = newpos.Z = newpos.R = 0.0;
            }
            if (2 != hv_rotateCenter.TupleLength())
            {
                newpos.X = offsetX;
                newpos.Y = offsetY;
                newpos.R = offsetR;
                Util.Notify("旋转中心数据有误", true);
                return;
            }
            if (hom9PMat2D.TupleLength() > 0)
            {
                HTuple newRow, newCol;
                HTuple homMat2DIdentity, homMat2DRotate;
                HOperatorSet.HomMat2dIdentity(out homMat2DIdentity);
                offsetR = matchPhi.D - markPos.R;
                if (Math.Abs(offsetR) > 0.001)
                {
                    //    Util.Notify("旋转中心" + hv_rotateCenter[0].D.ToString("f2") + "/"+hv_rotateCenter[1].D.ToString("f2"));
                    HOperatorSet.HomMat2dRotate(homMat2DIdentity, -(matchPhi - markPos.R), hv_rotateCenter[0], hv_rotateCenter[1], out homMat2DRotate);
                    HOperatorSet.AffineTransPoint2d(homMat2DRotate, matchRow, matchCol, out newRow, out newCol);
                    offsetR = matchPhi - markPos.R;
                }
                else
                {
                    newRow = matchRow;
                    newCol = matchCol;
                    offsetR = 0.0;
                }

                HOperatorSet.AffineTransPoint2d(hom9PMat2D, markPos.X, markPos.Y, out qx1, out qy1);
                HOperatorSet.AffineTransPoint2d(hom9PMat2D, newRow, newCol, out qx2, out qy2);

                offsetX = qx2.D - qx1.D;
                offsetY = qy2.D - qy1.D;

            }
            else
            {
                Util.Notify("底部相机标定文件为空", true);
            }
            //角度做归一化处理
            HTuple deg;
            HOperatorSet.TupleDeg(offsetR, out deg);
            offsetR = Math.Round(deg.D, 3);

            offsetX = Math.Round(offsetX, 2);
            offsetY = Math.Round(offsetY, 2);

            newpos.X = offsetX;
            newpos.Y = offsetY;
            newpos.R = offsetR;

            if (istest)
                Util.Notify("底部CCD偏移" + (newpos.X / 1000.00).ToString("f2") + "/" + (newpos.Y / 1000.00).ToString("f2") + "/" + newpos.R.ToString());


        }


    }
}
