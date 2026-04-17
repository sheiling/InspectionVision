using System;
using System.Linq;
using HalconDotNet;
using Yoga.ImageControl;
using Yoga.Tools.Matching;
using System.IO;
using Yoga.Common;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Generic;

namespace Yoga.Tools.BarCode
{
    [Serializable]
    public class BarCodeTool : ToolBase, /*IToolEnable,*/ IToolRun
    {
        #region 字段
        protected HBarCode barCodeTool = new HBarCode();
        private HTuple codeType = new HTuple();

        public const string CodeTypeErr = "CodeTypeErr";
        private static string toolType = "条码识别";


        private int startIndex = 0;
        private int length = 30;

        private HImage trainImage;
        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage
        {
            get
            {
                if (trainImage==null)
                {
                    trainImage = new HImage();
                }
                return trainImage;
            }
            set
            {
                trainImage = value;
            }
        }
        [NonSerialized]
        HTuple barCodeMessage;

        [NonSerialized]
        public HRegion barCodeRegion;

        public const string CodeTypeAuto = "auto";

        private HTuple decodedDataTypes;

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

            set
            {
                codeType = value;
            }
        }

        public static string ToolType
        {
            get
            {
                return toolType;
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

        public HTuple BarCodeMessage
        {
            get
            {
                return barCodeMessage;
            }
        } 
        #endregion

        public BarCodeTool(int settingIndex)
        {
            base.settingIndex = settingIndex;

            barCodeTool.CreateBarCodeModel(new HTuple(), new HTuple());
        }
        private HTuple FindBarCode( bool useMatching, out HTuple decodedDataTypes, out HRegion barCodeRegion)
        {
            decodedDataTypes = CodeTypeErr;
            barCodeRegion = null;
            HTuple codeResult = null;
            barCodeRegion = null;
            decodedDataTypes = CodeTypeErr;
            HImage findImage;
            GenSearchRegion();
            if (SearchRegion == null || SearchRegion.IsInitialized() == false)
            {
                findImage = testImage.CopyImage();
                RegionAffine = null;
            }
            else
            {
                if (useMatching&&testImage!=TrainImage)
                {
                    IMatching matchingTool = mat2dManger.MatchingTool;
                    HHomMat2D mat2d = matchingTool.RefImageToTestImage();
                    if (matchingTool != null && mat2d!=null && SearchRegion != null)
                    {                      
                        RegionAffine = SearchRegion.AffineTransRegion(mat2d, "nearest_neighbor");
                    }
                    else
                    {
                        return codeResult;
                    }
                }
                else
                {
                    RegionAffine = SearchRegion.Clone();
                }
                findImage = testImage.ReduceDomain(RegionAffine);
                SearchRegion.Dispose();
            }
            if (CodeType.Length < 1|| testImage == TrainImage)
            {
                CodeType = CodeTypeAuto;
            }
            HImage hEmphasize =  findImage.Emphasize(17, 17, 1);
            barCodeRegion = barCodeTool.FindBarCode(hEmphasize, CodeType, out codeResult);

            decodedDataTypes = barCodeTool.GetBarCodeResult("all", "decoded_types");
            if (decodedDataTypes.Length>0&&decodedDataTypes != CodeTypeErr && testImage == TrainImage)
            {
                CodeType = decodedDataTypes;
            }
            findImage.Dispose();
            hEmphasize.Dispose();
            return codeResult;
        }
        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new BarCodeToolUnit(this);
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
            decodedDataTypes = CodeTypeErr;
            barCodeRegion = null;
            
            barCodeMessage = FindBarCode(mat2dManger.UseMat2D, out decodedDataTypes,out barCodeRegion);
            if (barCodeMessage != null && barCodeMessage.Length > 0)
            {
                if (barCodeMessage.S.Length < startIndex + length)
                {
                    this.Result = barCodeMessage.S.Substring(startIndex, barCodeMessage.S.Length- startIndex);
                }
                else
                {
                    this.Result = barCodeMessage.S.Substring(startIndex, length);
                }
            }
            else
            {
                this.Result = "";
                this.resultType = RESULTTYPE.s_BARCODE_NULL;
            }
            if (Result==this.Target)
            {
                this.IsOk = true;
                this.isRealOk = true;
            }
            else if(Result.Length > 0)
            {
                this.resultType = RESULTTYPE.s_BARCODE_WRONG;
            }
            HOperatorSet.CountSeconds(out t2);
            double tt = (t2 - t1)*1000.0;
            RuningFinish = true;
            executionTime = tt;
        }

        public override bool SerializeCheck()
        {
            if (TrainImage != null && TrainImage.IsInitialized() == false)
            {
                TrainImage = null;
            }
            if (barCodeTool == null || barCodeTool.IsInitialized() == false)
            {
                ExceptionText = "未生成条码查找工具";
                return false;
            }
            if (mat2dManger.UseMat2D && (mat2dManger.Mat2DToolName ==""|| mat2dManger.Mat2DToolName==null))
            {
                ExceptionText = "定位工具未选择";
                return false;
            }
            if (codeType==null|| codeType.Length<1)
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
                ExceptionText = "条码工具数据保存失败!,请检查设置.";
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
            if (barCodeMessage==null||barCodeMessage.Length<1)
            {
                return;
            }
            if (RegionAffine != null&& barCodeRegion!=null)
            {
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                viewCtrl.AddIconicVar(RegionAffine);
            }
            if (barCodeRegion != null&& barCodeRegion.IsInitialized())
            {
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "green");
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                viewCtrl.AddIconicVar(barCodeRegion);
                if (barCodeMessage != null && barCodeMessage.S != "")
                {
                    double row, col;
                    barCodeRegion.AreaCenter(out row, out col);
                    double width = barCodeRegion.RegionFeatures("width");
                    //HWndMessage message = new HWndMessage(barCodeMessage, (int)(row), (int)(col - width / 2), 20, "blue");
                    HWndMessage message = new HWndMessage(barCodeMessage,5, 10, 30, "blue");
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
