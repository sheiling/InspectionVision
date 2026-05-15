using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.ImageControl;

namespace Yoga.Tools.ImgSave
{
    [Serializable]
    public class ImageSave : ToolBase, IToolEnable, IToolRun
    {
        private static string toolType = "图像保存";
        private string path;
        public static string ToolType
        {
            get
            {
                return toolType;
            }
        }

        public  string Path
        {
            get
            {
                return path;
            }
            set
            {
                path = value;
            }
        }

        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new ImgSaveUnit(this);
            }

            return settingUnit;
        }

        public override string GetToolType()
        {
            return toolType;
        }

        public override bool SerializeCheck()
        {
            return true;
        }
        public override void ShowResult(HWndCtrl viewCtrl)
        {
            if (RuningFinish == false)
            {
                return;
            }
        }

        public override void SetTrainingImage(HImage image)
        {
            return;
        }

        public ImageSave(int settingIndex)
        {
            base.settingIndex = settingIndex;
        }

        public override void Run(HImage image)
        {
            if (image!=null && image.IsInitialized())
            {
                DateTime dt = DateTime.Now;
                string timeNow = dt.ToString("HH_mm_ss_fff");

                HImage imgSave = image.CopyImage();
                Task.Run(() =>
                {
                    //Common.FileAct.FileManger.DeleteOverflowFile(Path.GetDirectoryName(path), ngImageCount);
                    string filePath = path + "\\" + timeNow;
                    imgSave.WriteImage("jpeg", 0, filePath);
                    imgSave.Dispose();
                });
            }
        }

    }
}
