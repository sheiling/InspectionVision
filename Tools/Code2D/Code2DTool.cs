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
using System.Threading;


namespace Yoga.Tools.Code2D
{
    [Serializable]
    public class Code2DTool : ToolBase, IToolEnable, IToolRun
    {
        #region 字段
        private HDataCode2D dataCode2d = new HDataCode2D();
        private HTuple codeType = new HTuple();

        public static readonly string[] CodsTypes = new string[8] { "Data Matrix ECC 200","QR Code","Aztec Code", 
            "GS1 Aztec Code", "GS1 DataMatrix", "GS1 QR Code", "Micro QR Code", "PDF417"};
        private static string toolType = "二维码识别";

        public int mes_no = 1;
        int channels = 2;
        private double rr = 0.33;
        private double gg = 0.33;
        private double bb = 0.33;

        private int startIndex = 0;
        private int length = 30;
        private bool bUseMes = false;
        private bool bMoreType = false;
        private bool bUseRGB = false;

        private bool bChoose1 = false;
        private bool bChoose2 = false;
        private bool bChoose3 = false;
        private bool bChoose4 = false;
        private bool bChoose5 = false;
        private bool bChoose6 = false;
        private bool bChoose7 = false;
        private bool bChoose8 = false;

        [NonSerialized]
        HTuple barCodeMessage;
        [NonSerialized]
        HXLDCont dataCodexld;
        //HOperatorSet.GenEmptyObj(out ho_SymbolXLDs);
        HObject ho_SymbolXLDs = null;
        [NonSerialized]
        public HImage singleImg;//单通道图像
        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        HTuple hv_DataCodeHandle = null;
        #endregion
        #region 属性
        /// <summary>
        /// 条码类型
        /// </summary>
        public HTuple CodeType
        {
            get
            {
                return codeType;
            }

            protected set
            {
                codeType = value;
            }
        }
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
        public double Rr
        {
            get
            {
                return rr;
            }
            set
            {
                rr = value;
            }
        }
        public double Gg
        {
            get
            {
                return gg;
            }
            set
            {
                gg = value;
            }
        }
        public double Bb
        {
            get
            {
                return bb;
            }
            set
            {
                bb = value;
            }
        }

        public HImage SetSingalImg(HImage img, int channels)
        {
            HImage convertimge = null;
            HImage convertimge2 = null;

            int ch = img.CountChannels();
            if (1 == ch || -1 == channels)
            {
                return img.Clone();
            }
            else if (3 == ch)
            {
                HImage r, g, b, h, s, v;
                r = img.Decompose3(out g, out b);
                h = r.TransFromRgb(g, b, out s, out v, "hsv");
                //HOperatorSet.Decompose3(TrainImage, out r, out g, out b);
                switch (channels)
                {
                    case 0:
                        convertimge = img.Rgb1ToGray();
                        break;
                    case 1:
                        convertimge = r.Clone();
                        break;
                    case 2:
                        convertimge = g.Clone();
                        break;
                    case 3:
                        convertimge = b.Clone();
                        break;
                    case 4:
                        convertimge = h.Clone();
                        break;
                    case 5:
                        convertimge = s.Clone();
                        break;
                    case 6:
                        convertimge = v.Clone();
                        break;
                }

                r.Dispose();
                g.Dispose();
                b.Dispose();
                h.Dispose();
                s.Dispose();
                v.Dispose();
                if(UseRGB)
                {
                    double therrr = Rr * Gg;
                    convertimge2 = convertimge.ScaleImage(Gg, therrr);
                    convertimge = convertimge2;
                }
               
            }
            return convertimge;
        }
        public HImage SetRGBImg(HImage img, double RR, double GG, double BB)
        {
            HImage convertimge = null;

            int ch = img.CountChannels();
            if (1 == ch || -1 == channels)
            {
                return img.Clone();
            }
            else if (3 == ch)
            {
                HImage r, g, b, r2, g2, b2,rgb1;
                r = img.Decompose3(out g, out b);

                r2 = r.ScaleImage(Math.Abs(RR), 0);

                g2 = g.ScaleImage(Math.Abs(GG), 0);
                b2 = b.ScaleImage(Math.Abs(BB), 0);
                rgb1 = null;
                if (GG > 0)
                {
                    rgb1 = r2.AddImage(g2, 1.0, 0);

                }
                else
                {
                    rgb1 = r2.SubImage(g2, 1.0, 0);

                }

                if(BB > 0)
                {
                    convertimge = rgb1.AddImage(b2, 1.0, 0);

                }
                else
                {
                    convertimge = rgb1.SubImage(b2, 1.0, 0);
                }
                r.Dispose();
                g.Dispose();
                b.Dispose();

                r2.Dispose();
                g2.Dispose();
                b2.Dispose();

                rgb1.Dispose();

                //h.Dispose();
                //s.Dispose();
                //v.Dispose();
            }
            return convertimge;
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

        public int Length
        {
            get
            {
                return length;
            }

            set
            {
                length = value;
            }
        }
        public bool IsUseMes
        {
            get { return bUseMes; }
            set { bUseMes = value; }
        }
        public HImage SingleImg
        {
            get { return singleImg; }
            set
            {
                if (null != singleImg)
                    singleImg.Dispose();
                singleImg = value;
            }
        }
        public bool IsMoreType
        {
            get { return bMoreType; }
            set { bMoreType = value; }
        }
        public bool UseRGB
        {
            get { return bUseRGB; }
            set { bUseRGB = value; }
        }
        public bool IsChoose1
        {
            get { return bChoose1; }
            set { bChoose1 = value; }
        }
        public bool IsChoose2
        {
            get { return bChoose2; }
            set { bChoose2 = value; }
        }
        public bool IsChoose3
        {
            get { return bChoose3; }
            set { bChoose3 = value; }
        }
        public bool IsChoose4
        {
            get { return bChoose4; }
            set { bChoose4 = value; }
        }
        public bool IsChoose5
        {
            get { return bChoose5; }
            set { bChoose5 = value; }
        }
        public bool IsChoose6
        {
            get { return bChoose6; }
            set { bChoose6 = value; }
        }
        public bool IsChoose7
        {
            get { return bChoose7; }
            set { bChoose7 = value; }
        }
        public bool IsChoose8
        {
            get { return bChoose8; }
            set { bChoose8 = value; }
        }



        public HTuple BarCodeMessage
        {
            get
            {
                return barCodeMessage;
            }
        } 
        #endregion

        public Code2DTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
        }
        protected HTuple FindBarCode(bool useMatching, out HXLDCont dataCodexld)
        {
            HTuple codeResult = null;
            dataCodexld = null;
            HImage findImage;


            GenSearchRegion();
            if (SearchRegion == null || SearchRegion.IsInitialized() == false)
            {
                findImage = testImage.CopyImage();
            }
            else
            {
                HRegion regionAffine = null;
                if (useMatching && testImage != TrainImage)
                {
                    IMatching matchingTool =mat2dManger.MatchingTool;
                    HHomMat2D mat2d = matchingTool.RefImageToTestImage();
                    if (matchingTool != null && mat2d !=null&& SearchRegion != null)
                    {
                       regionAffine = SearchRegion.AffineTransRegion(mat2d, "nearest_neighbor");
                    }
                    else
                    {
                        return codeResult;
                    }
                }
                else
                {
                    regionAffine = SearchRegion.Clone();
                }
                //Common.Util.Notify(Name+"：" + regionAffine.Area.I.ToString());

                findImage = testImage.ReduceDomain(regionAffine);
                //findImage = SetSingalImg(findImage, channels);

                regionAffine.Dispose();
            }

            if (findImage.CountChannels() == 3)
            {
                //HImage tmp = findImage.Rgb1ToGray();
                //HImage tmp = SetSingalImg(findImage, channels);
                HImage tmp = SetSingalImg(findImage, Channels);
                Util.writelogsss("Channels----" + Channels.ToString());

                findImage.Dispose();
                findImage = tmp;
            }
            //if (UseRGB)
            //{
            //    HImage tmp = SetRGBImg(findImage, Rr, Gg, Bb);
            //    Util.writelogsss("Channels----" + Channels.ToString());

            //    findImage.Dispose();
            //    findImage = tmp;
            //}

            HTuple resultHandles;
            //表示训练模式,会依据当前图像来训练到合适的参数
            if (testImage == TrainImage)
            {
                for (int i = 0; i < CodsTypes.Length; i++)
                {
                    CodeType = CodsTypes[i];
                    dataCode2d = new HDataCode2D();

                    dataCode2d.CreateDataCode2dModel(CodeType, new HTuple(), new HTuple());

                    dataCodexld = dataCode2d.FindDataCode2d(findImage, "train", "all",out resultHandles, out codeResult);
                    if (codeResult.Length > 0)
                    {
                        break;
                    }
                    else
                    {
                        codeResult = "";
                    }
                    dataCode2d.Dispose();
                }
                if (codeResult == "")
                {
                    CodeType = "";
                }
                else
                {
                    //使用utf8可以显示中文---测试失败,不需要转换
                    //codeResult = System.Text.Encoding.UTF8.GetString(System.Text.Encoding.Default.GetBytes(codeResult.S));
                }
            }
            else
            {
                bool IsRunNow = false;
                if(IsMoreType)
                {
                    for(int i=0;i<8;i++)
                    {
                        IsRunNow = false;
                        switch (i)
                        {
                            case 0:
                                if(IsChoose1)
                                    CodeType = CodsTypes[i];
                                IsRunNow = IsChoose1;
                                break;
                            case 1:
                                if (IsChoose2)
                                    CodeType = CodsTypes[i];
                                IsRunNow = IsChoose2;
                                break;
                            case 2:
                                if (IsChoose3)
                                    CodeType = CodsTypes[i];
                                IsRunNow = IsChoose3;

                                break;
                            case 3:
                                if (IsChoose4)
                                    CodeType = CodsTypes[i];
                                IsRunNow = IsChoose4;

                                break;
                            case 4:
                                if (IsChoose5)
                                    CodeType = CodsTypes[i];
                                IsRunNow = IsChoose5;

                                break;
                            case 5:
                                if (IsChoose6)
                                    CodeType = CodsTypes[i];
                                IsRunNow = IsChoose6;

                                break;
                            case 6:
                                if (IsChoose7)
                                    CodeType = CodsTypes[i];
                                IsRunNow = IsChoose7;

                                break;
                            case 7:
                                if (IsChoose8)
                                    CodeType = CodsTypes[i];
                                IsRunNow = IsChoose8;

                                break;

                        }
                        if(IsRunNow)
                        {
                            //dataCode2d = new HDataCode2D();

                            //dataCode2d.CreateDataCode2dModel(CodeType, new HTuple(), new HTuple());
                            HOperatorSet.CreateDataCode2dModel(CodeType, "default_parameters", "enhanced_recognition", out hv_DataCodeHandle);
                            HOperatorSet.FindDataCode2d(findImage, out ho_SymbolXLDs, hv_DataCodeHandle, new HTuple(), new HTuple(), out resultHandles, out codeResult);
                            //dataCodexld = dataCode2d.FindDataCode2d(findImage, "train", "all", out resultHandles, out codeResult);
                            if (codeResult.Length > 0)
                            {
                                break;
                            }
                            else
                            {
                                codeResult = "";
                            }
                            //dataCode2d.Dispose();
                            HOperatorSet.ClearDataCode2dModel(hv_DataCodeHandle);

                        }

                    }

                }
                else
                {
                    //if (dataCode2d == null) Common.Util.Notify("dataCode2d is null",true);
                    try
                    {
                        dataCodexld = dataCode2d.FindDataCode2d(findImage, "train", "all", out resultHandles, out codeResult);

                    }
                    catch (Exception ex)
                    {
                        Util.writelogsss("FindDataCode2d-----" + ex.Message);
                        //Util.writelogsss(regionAffine.);

                        codeResult = null;

                    }
                    if (codeResult.Length < 1)
                    {
                        //Thread.Sleep(100);
                        //try
                        //{
                        //    dataCodexld = dataCode2d.FindDataCode2d(findImage, "train", "all", out resultHandles, out codeResult);

                        //}
                        //catch (Exception ex)
                        //{
                        //    Util.writelogsss("FindDataCode2d-----" + ex.Message);
                        //    codeResult = null;

                        //}

                        if (codeResult.Length < 1)
                        {
                            codeResult = "";
                        }


                        //Util.Notify("code:null");

                    }
                    else
                    {
                        //使用utf8可以显示中文
                        //codeResult = System.Text.Encoding.UTF8.GetString(System.Text.Encoding.Default.GetBytes(codeResult.S));
                    }
                }
            }
            findImage.Dispose();
            Util.writelogsss("codeResult----" + codeResult.S.ToString());

            return codeResult;
        }


        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit==null)
            {
                settingUnit = new Code2DToolUnit(this);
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
            this.Count = 1;

            this.AllName = "";
            this.Target = "";
            this.AllName = "," + this.Name;
            this.MaxLimit = ",1";
            this.MinLimit = ",0";
            this.Standar = ",0";


            this.Target = ",1";
            base.TestImage = image;

            try
            {
                if (dataCodexld != null && dataCodexld.IsInitialized())
                {
                    dataCodexld.Dispose();
                }

                bool thebcd = true;
                try
                {
                    barCodeMessage = FindBarCode(mat2dManger.UseMat2D, out dataCodexld);

                }
                catch (Exception ex)
                {
                    Util.writelogsss("FindDataCode2d-----" + ex.Message);
                    //Util.writelogsss(regionAffine.);
                    thebcd = false;
                    //codeResult = null;

                }
                //if(barCodeMessage=="")
                //{
                //    Thread.Sleep(100);

                //    try
                //    {
                //        barCodeMessage = FindBarCode(mat2dManger.UseMat2D, out dataCodexld);

                //    }
                //    catch (Exception ex)
                //    {
                //        Util.writelogsss("FindDataCode2d-----" + ex.Message);
                //        //Util.writelogsss(regionAffine.);
                //        thebcd = false;
                //        //codeResult = null;

                //    }
                //}

                if (barCodeMessage != null && barCodeMessage.Length > 0)
                {
                    //文字识别可能出现异常,此处直接屏蔽
                    try
                    {
                        //Util.writelogsss("barCodeMessage----" + barCodeMessage.S.ToString());
                        //Util.writelogsss("barCodeMessage.S.Length----" + barCodeMessage.S.Length.ToString());

                        if (barCodeMessage.S.Length > 7)
                        {
                            this.IsOk = true;
                            this.isRealOk = true;
                            this.Target = ",0";
                        }
                        else if (barCodeMessage.S.Length > 0)
                        {
                            this.resultType = RESULTTYPE.s_BARCODE_WRONG;
                            this.IsOk = false;
                            this.isRealOk = false;
                            this.Result = "ng2";

                        }
                        if (barCodeMessage.S.Length < startIndex + length)
                        {
                            this.Result = barCodeMessage.S.Substring(startIndex, barCodeMessage.S.Length - startIndex);
                            //Util.writelogsss("barCodeMessage.S.Substring(startIndex, barCodeMessage.S.Length - startIndex)----" + this.Result);

                        }
                        else
                        {
                            this.Result = barCodeMessage.S.Substring(startIndex, length);
                            //Util.writelogsss("barCodeMessage.S.Substring(startIndex, length)----" + this.Result);

                        }
                    }
                    catch (Exception)
                    {
                        this.IsOk = false;
                        this.isRealOk = false;

                        this.Result = "ng1";
                        this.resultType = RESULTTYPE.s_BARCODE_NULL;
                    }
                }
                else
                {
                    this.IsOk = false;
                    this.isRealOk = false;
                    this.Result = "ng0";
                    this.resultType = RESULTTYPE.s_BARCODE_NULL;
                }
                //if (this.Result == this.Target)
                if (this.Result.Length > 7)
                {
                    this.IsOk = true;
                    this.isRealOk = true;
                }
                else if (Result.Length >= 0)
                {
                    this.resultType = RESULTTYPE.s_BARCODE_WRONG;
                    this.IsOk = false;
                    this.isRealOk = false;
                    this.Result = "ng3";

                }
                HOperatorSet.CountSeconds(out t2);
                double tt = (t2 - t1) * 1000.0;
                RuningFinish = true;
                executionTime = tt;
            }
            catch (Exception)
            {
                this.IsOk = false;
                this.isRealOk = false;

                this.Result = "ng1";
                this.resultType = RESULTTYPE.s_BARCODE_NULL;
            }
            
        }

        public override bool SerializeCheck()
        {
            if (TrainImage == null || TrainImage.IsInitialized() == false)
            {
                ExceptionText = "训练图形未设置";
                return false;
            }
            if (dataCode2d == null || dataCode2d.IsInitialized() == false)
            {
                ExceptionText = "未生成二维码查找工具";
                return false;
            }
            if (mat2dManger.UseMat2D && (mat2dManger.Mat2DToolName == "" || mat2dManger.Mat2DToolName == null))
            {
                ExceptionText = "定位工具未选择";
                return false;
            }
            if (codeType == null || codeType.Length < 1)
            {
                ExceptionText = "条码格式未找到";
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
            if (SearchRegion != null)
            {
                string color = IsOk ? "green" : "red";
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                viewCtrl.AddIconicVar(SearchRegion);
            }
            if (dataCodexld != null)
            {
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "green");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                viewCtrl.AddIconicVar(dataCodexld);
                if (barCodeMessage != null && barCodeMessage.S != "")
                {
                    HObject regionTmp = new HObject();
                    HOperatorSet.GenRegionContourXld(dataCodexld, out regionTmp, "filled");
                    HTuple area, row, col, width;
                    HOperatorSet.AreaCenter(regionTmp, out area, out row, out col);
                    HOperatorSet.RegionFeatures(regionTmp, "width", out width);
                    regionTmp.Dispose();

                    int sizeee = 10;
                    sizeee = IsOk ? 1 : 10;
                    HWndMessage message = new HWndMessage(barCodeMessage, (int)(row.D), (int)(col.D - width.D / 2), sizeee, "blue");
                    //HWndMessage message = new HWndMessage(barCodeMessage, 5, 10, 30, "blue");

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
