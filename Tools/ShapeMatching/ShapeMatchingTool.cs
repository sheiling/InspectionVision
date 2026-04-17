using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.ImageControl;

namespace Yoga.Tools.ShapeMatching
{
    [Serializable]
    public class ShapeMatchingTool : ToolBase //, IToolEnable, IToolRun
    {
        private static string toolType = "工具演示";


        public static string ToolType
        {
            get
            {
                return toolType;
            }
        }

        public ShapeMatchingTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
        }

        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new ToolDemoUnit(this);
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
            //decodedDataTypes = CodeTypeErr;
            //barCodeRegion = null;
            //barCodeMessage = FindBarCode(mat2dManger.UseMat2D, out decodedDataTypes, out barCodeRegion);
            //if (barCodeMessage != null && barCodeMessage.Length > 0)
            //{
            //    if (barCodeMessage.S.Length < startIndex + length)
            //    {
            //        this.Result = barCodeMessage.S.Substring(startIndex, barCodeMessage.S.Length - startIndex);
            //    }
            //    else
            //    {
            //        this.Result = barCodeMessage.S.Substring(startIndex, length);
            //    }
            //}
            //else
            //{
            //    this.Result = "";
            //}
            if (Result == this.Target)
            {
                this.IsOk = true;
                this.isRealOk = true;
            }
            HOperatorSet.CountSeconds(out t2);
            double tt = (t2 - t1) * 1000.0;
            RuningFinish = true;
            executionTime = tt;
        }

        public override bool SerializeCheck()
        {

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
        }

        public override void SetTrainingImage(HImage image)
        {
            ;
        }
    }
}
