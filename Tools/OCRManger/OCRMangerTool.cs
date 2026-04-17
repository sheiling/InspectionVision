using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using Yoga.ImageControl;
using System.ComponentModel;

namespace Yoga.Tools.OCRManger
{
    [Serializable]
    public class OCRMangerTool : ToolBase, IToolRun/*, IToolEnable*/
    {
        private static string toolType = "OCR管理";

        public OCRMangerTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
        }
        public static string ToolType
        {
            get
            {
                return toolType;
            }
        }
        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            return null;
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

            BindingList<ToolBase> tools = ToolsFactory.GetToolBindingList(settingIndex);
            StringBuilder sb = new StringBuilder("");

            string s = sb.ToString();
            foreach (var item in tools)
            {
                if (item is IOCRTool && item.IsOk)
                {
                    sb.Append(((IOCRTool)item).GetOCRResultText());
                }
            }
            this.Result = sb.ToString();
            if (this.Result == this.Target)
            {
                this.IsOk = true;
                this.isRealOk = true;
            }
            HOperatorSet.CountSeconds(out t2);
            double tt = (t2 - t1) * 1000.0;
            RuningFinish = true;
            executionTime = tt;


        }
        public override string GetToolType()
        {
            return toolType;
        }

        public override bool SerializeCheck()
        {
            return true;
        }

        public override void SetTrainingImage(HImage image)
        {
        }

        public override void ShowResult(HWndCtrl viewCtrl)
        {
            ;
        }
    }
}
