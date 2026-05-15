using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.ImageControl;
using Yoga.Tools.Matching;


namespace Yoga.Tools.PinCheck
{
    [Serializable]
    public class PinCheckTool : ToolBase,  IToolRun,IToolEnable
    {
        #region 字段

        private static string toolType = "PIN针位置";

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        double minGray = 100;
        double maxGray = 255;
        double minArea = 10;
        double blobArea = 2000;

        int opencir = 0;
        int closecir = 0;
        private int circRad = 20;

        private double pixelscale = 1.0;
        private bool beuseclose = false;

        int channels = 0;
        bool bReverseJudgement = false;
        [NonSerialized]
        public HRegion judgmentRegion = new HRegion();
        private HRegion modelRegion;
        [NonSerialized]
        public HTuple hArea;
        [NonSerialized]
        bool []everyIsOk = new bool[100];
        [NonSerialized]
        public HImage singleImg;//单通道图像
        [NonSerialized]
        public int regionIdx = 0;
        public BindingList<BlobParam> listBlobParam =new  BindingList<BlobParam>();
        public BindingList<PositionParam> listPosParam = new BindingList<PositionParam>();


        //public Dictionary<int, BlobParam> listBlobParam = new Dictionary<int, BlobParam>();


        public bool beUseCon3D = false;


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

        public double MinGray 
        {
            get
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

        public int OpenCir
        {
            get
            {
                return opencir;
            }

            set
            {
                opencir = value;
            }

        }
        public int CloseCir
        {
            get
            {
                return closecir;
            }

            set
            {
                closecir = value;
            }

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
        public double MaxGray
        {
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

        public bool beUSEclose
        {
            get
            {
                return beuseclose;
            }
            set
            {
                beuseclose = value;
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
        public double PixelScale
        {
            get
            {
                return pixelscale;
            }
            set
            {
                pixelscale = value;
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
        public int CircRad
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
        //public void SetUseCon3DImage()
        //{
        //    SetTrainingImage(the3Dto2DImage);

        //}
        public override void SetTrainingImage(HImage image)
        {
            TrainImage = image;
        }

        public HImage  SetSingalImg(HImage img,int channels)
        {
            HImage convertimge = null;

            int ch = img.CountChannels();
            if (1==ch||-1==channels)
            {
                return  img.Clone();
            }
            else if (3 == ch)
            {
                HImage r, g, b, h, s, v;
                r = img.Decompose3(out g, out b);
                h = r.TransFromRgb(g,b,out s,out v,"hsv");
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
                    case 7:
                        convertimge = r.SubImage(b, 1.0, 0.0);
                        break;
                    case 8:
                        convertimge = b.SubImage(r, 1.0, 0.0);
                        break;
                    case 9:
                        convertimge = g.SubImage(r, 1.0, 0.0);
                        break;
                }

                r.Dispose();
                g.Dispose();
                b.Dispose();
                h.Dispose();
                s.Dispose();
                v.Dispose();
            }
            return convertimge;
        }
       public void thresholdImage(HImage img)
        {
            HImage findImage;

            if (null != hArea) hArea = null;
            hArea = new HTuple();
            if (judgmentRegion != null)
            {
                judgmentRegion.Dispose();
                //judgmentRegion.GenEmptyRegion();
            }
            else
            {
                judgmentRegion = new HRegion();
                //judgmentRegion.GenEmptyRegion();
            }
            if (ModelRegion == null || ModelRegion.IsInitialized() == false)
            {
                findImage = img.CopyImage();
                RegionAffine = null;
                Common.Util.Notify(Name+ "Region is null", true);
                return ;
            }
            else
            {
                //Common.Util.Notify("modelRegion area is "+ modelRegion.Area.D.ToString("f2"));

                if (mat2dManger.UseMat2D && img != TrainImage)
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
                        return;
                    }
                }
                else
                {
                    RegionAffine = ModelRegion.Clone();
                }

                //findImage = testImage.ReduceDomain(RegionAffine);
                //SearchRegion.Dispose();
            }
            var newlist = listBlobParam;
            int listidx;
            if (regionIdx > 0)
            {
                RegionAffine = RegionAffine.SelectObj(regionIdx);
                //newlist = (BindingList<BlobParam>)listBlobParam.Where(x => x.序号 == regionIdx);
            }

            img =  SetSingalImg(img, channels);
            int  regionCount = RegionAffine.CountObj();
            //HObject ho_RegionClosing, ho_RegionFillUp, connectRegion;
            //HOperatorSet.GenEmptyObj(out ho_RegionClosing);
            //HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
            //HOperatorSet.GenEmptyObj(out connectRegion);
            for (int i = 0; i < regionCount; i++)
            {
                listidx = regionIdx > 0 ? regionIdx-1: i;
                HRegion regionSelect = RegionAffine.SelectObj(i + 1);
                findImage = img.ReduceDomain(regionSelect);
                MinGray = listBlobParam[listidx].thresmin;
                MaxGray = listBlobParam[listidx].thresmax;
                MinArea = listBlobParam[listidx].minarea;
                HRegion thresRegion = findImage.Threshold(MinGray, MaxGray);
                HRegion connectRegion = null;

                OpenCir = listBlobParam[listidx].opencircle;
                CloseCir = listBlobParam[listidx].closecircle;

                if (OpenCir > 0 || CloseCir > 0)
                {
                    HRegion ho_RegionClosing = null;
                    if (OpenCir > 0)
                    {
                        ho_RegionClosing = thresRegion.OpeningCircle((double)OpenCir);

                    }
                    if(CloseCir > 0)
                    {
                        ho_RegionClosing = thresRegion.ClosingCircle((double)CloseCir);

                    }
                    //HRegion ho_RegionFillUp = ho_RegionClosing.FillUp();

                    connectRegion = ho_RegionClosing.Connection();
                }
                else
                {
                    connectRegion = thresRegion.Connection();

                }
                if (MinArea >= thresRegion.Area) MinArea = thresRegion.Area;
                HRegion hconnectRegion = connectRegion.SelectShape("area", "and", MinArea, 99999999);
                HRegion selectRegion = hconnectRegion.SelectShapeStd("max_area",70);

                hconnectRegion = selectRegion.Union1();
                if ( !judgmentRegion.IsInitialized())
                {
                    judgmentRegion = hconnectRegion.Clone();
                    if (hconnectRegion.Area > 0)
                        hArea.Append(hconnectRegion.Area);
                    else hArea.Append(0);

                    listBlobParam[listidx].Value = hconnectRegion.Area > 0 ? hconnectRegion.Area.I * PixelScale : 0;
                }
                else
                {
                    judgmentRegion = judgmentRegion.ConcatObj(hconnectRegion);
                    if (hconnectRegion.Area > 0)
                        hArea.Append(hconnectRegion.Area);
                    else hArea.Append(0);
                    listBlobParam[listidx].Value = hconnectRegion.Area > 0 ? hconnectRegion.Area.I * PixelScale : 0;
                }

                //Max = listBlobParam[listidx].Max > 0 ? listBlobParam[listidx].Max : 99999999;
                //listBlobParam[listidx].isOk = listBlobParam[listidx].Value >= listBlobParam[listidx].Min ? true : false;
                //listBlobParam[listidx].isOk &= listBlobParam[listidx].Value < Max ? true : false;
                //listBlobParam[listidx].isOk = listBlobParam[listidx].Invert ? !listBlobParam[listidx].isOk : listBlobParam[listidx].isOk;
                if(hconnectRegion.Area > 0)
                {
                    double row1 = 0;
                    double col1 = 0;
                    hconnectRegion.AreaCenter(out row1,out col1);
                    listBlobParam[listidx].row = row1;
                    listBlobParam[listidx].col = col1;

                }
                listBlobParam[listidx].isOk = hconnectRegion.Area > 0 ? true : false;

                hconnectRegion.Dispose();
                thresRegion.Dispose();
                connectRegion.Dispose();
                findImage.Dispose();
            }
        }
        public PinCheckTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
            this.Max = 9999999;
            this.Min = 10;
        }

        public override string GetToolType()
        {
            return toolType;
        }

        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new PinCheckToolUnit(this);
            }

            return settingUnit;
        }

        public override void Run(HImage image)
        {
            if(beUseCon3D)
            {
                image = the3Dto2DImage;
            }
            this.Count = listBlobParam.Count;
            this.AllName = "";
            this.Target = "";
            this.MaxLimit = "";
            this.MinLimit = "";
            this.Standar = "";
            this.Names = "";
            for (int i = 0; i < listBlobParam.Count; i++)
            {
                //string s = Name;
                //this.AllName += "," + this.Name + "-" + (i + 1).ToString();
                if (listBlobParam[i].Name.ToString().Trim() == "")
                {
                    this.AllName += "," + this.Name + "-" + (i + 1).ToString();

                }
                else
                {
                    this.AllName += "," + listBlobParam[i].Name.ToString();

                }
                this.Names += "," + listBlobParam[i].Name.ToString();


            }

            base.Run(image);
            HTuple t1, t2;
            HOperatorSet.CountSeconds(out t1);
            if (Enable == false)
            {
                IsOk = true;
                return;
            }
            if (null ==ModelRegion)
            {
                IsOk = true;
                return;
            }

            base.TestImage = image;
            regionIdx =0;
            thresholdImage(image);
            //if (SingleImg != null) SingleImg.Dispose();

            Result = "";
            //BlobParam [] blolarry =  listBlobParam.ToArray();
            //for (int i =0; i < listBlobParam.Count; i++)
            //{
            //    this.Result += "," + listBlobParam[i].Value.ToString();
            //    if (i < listBlobParam.Count - 1)
            //    {
            //        //this.Result += "/";
            //    }
            //    int beokif = 1;
            //    if (listBlobParam[i].isOk)
            //    {
            //        beokif = 0;
            //    }
            //    this.Target += "," + beokif.ToString();
            //    this.MaxLimit += "," + listBlobParam[i].Max.ToString();
            //    this.MinLimit += "," + listBlobParam[i].Min.ToString();
            //    this.Standar += "," + listBlobParam[i].Min.ToString();
            //    //this.Names += "," + listBlobParam[i].Name.ToString();

            //}

            for (int i = 0; i < listPosParam.Count; i++)
            {
                int p1 = listPosParam[i].P1;
                int p2 = listPosParam[i].P2;
                if(listBlobParam[p1-1].isOk && listBlobParam[p2 - 1].isOk)
                {
                    HTuple pps = null;
                    HOperatorSet.DistancePp(listBlobParam[p1 - 1].row, listBlobParam[p1 - 1].col, listBlobParam[p2 - 1].row, listBlobParam[p2 - 1].col,out pps);
                    listPosParam[i].Value = Math.Round(pps.D* PixelScale, 2);
                    //Math.Round(score.D, 2)
                    double thevalue = listPosParam[i].Value + listPosParam[i].Shilft - listPosParam[i].Score;
                    if (thevalue > listPosParam[i].Up || thevalue< listPosParam[i].Down)
                    {
                        listPosParam[i].isOk = false;
                    }
                    else
                    {
                        listPosParam[i].isOk = true;
                    }
                }
                else
                {
                    listPosParam[i].Value = -1;
                    listPosParam[i].isOk = false;
                }
                this.Result += "," + listPosParam[i].Value.ToString();

                int beokif = 1;
                if (listPosParam[i].isOk)
                {
                    beokif = 0;
                }
                this.Target += "," + beokif.ToString();
                this.MaxLimit += "," + listPosParam[i].Up.ToString();
                this.MinLimit += "," + listPosParam[i].Down.ToString();
                this.Standar += "," + listPosParam[i].Score.ToString();
                //this.Names += "," + listBlobParam[i].Name.ToString();

            }

            int find = listPosParam.ToList().FindIndex(x => (false == x.isOk));
            this.IsOk = this.isRealOk = find >= 0 ? false : true;
            //if (null == everyIsOk) everyIsOk = new bool[100];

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

            //    this.Result += dat.ToString();
            //    if (i<count-1)
            //    {
            //        this.Result += "/";
            //    }
            //}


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

            if (RegionAffine != null )
            {
                int count = RegionAffine.CountObj();
                for(int i = 0; i < count; i++)
                {
                    string color = listBlobParam[i].IsOK ? "blue" : "red";

                    HRegion obj =  RegionAffine.SelectObj(i + 1);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                    viewCtrl.AddIconicVar(obj);

                    double row, col;
                    obj.AreaCenter(out row, out col);
                    double width = obj.RegionFeatures("width");
                    string s = Name ;

                    if(count >0)
                    {
                        //if (listBlobParam[i].Name != "")
                        //{
                        //    s = listBlobParam[i].Name + ":" + listBlobParam[i].Value.ToString("f3");
                        //}
                        //else
                        //{
                        //    s = Name + "-" + (i + 1).ToString() + ":" + listBlobParam[i].Value.ToString("f3");
                        //}
                        s = (i + 1).ToString();

                    }
                    //s = Name + "-" + (i + 1).ToString();


                    color = listBlobParam[i].IsOK ? "#FFAA00" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);

                    HWndMessage message = new HWndMessage(s, (int)(row), (int)(col - width / 2), 5, color);
                    viewCtrl.AddIconicVar(message);
                }
                count = listPosParam.Count;

                for (int i = 0; i < count; i++)
                {
                    string color = listPosParam[i].IsOK ? "blue" : "red";

                    HRegion obj = RegionAffine.SelectObj(listPosParam[i].P1);
                    HRegion obj2 = RegionAffine.SelectObj(listPosParam[i].P2);

                    //viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
                    //viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);
                    //viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                    //viewCtrl.AddIconicVar(obj);

                    double row, col, row2, col2;
                    obj.AreaCenter(out row, out col);
                    obj2.AreaCenter(out row2, out col2);
                    row = (row + row2) / 2;
                    col = (col + col2) / 2;
                    double width = obj.RegionFeatures("width");
                    string s = Name;

                    if (count > 0)
                    {
                        if (listPosParam[i].Name != "")
                        {
                            s = listPosParam[i].Name + ":" + listPosParam[i].Value.ToString("f3");
                        }
                        else
                        {
                            s = Name + "-" + (i + 1).ToString() + ":" + listPosParam[i].Value.ToString("f3");
                        }
                    }
                    //s = Name + "-" + (i + 1).ToString();


                    color = listPosParam[i].IsOK ? "#FFAA00" : "red";
                    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, color);

                    HWndMessage message = new HWndMessage(s, (int)(row), (int)(col), 5, color);
                    viewCtrl.AddIconicVar(message);
                }

            }

            //if (judgmentRegion != null && judgmentRegion.IsInitialized())
            //{
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "fill");
            //    viewCtrl.AddIconicVar(judgmentRegion);
            //    viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            //}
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

        //public override void SetTrainingImage(HImage image)
        //{
        //    TrainImage = image;
        //    SetSingalImg(TrainImage,0);
        //}
    }
}
