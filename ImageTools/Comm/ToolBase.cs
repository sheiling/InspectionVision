using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.Common;
using Yoga.ImageControl;

namespace Yoga.ImageTools.Comm
{
    [Serializable]
    public abstract class ToolBase
    {


        private string tag = "";
        private string name = "";
        protected int settingIndex = 1;
        protected string note;
        private bool enable = true;
        private string target;
        private double min;
        private double max;
        public List<ROI> ROIList = new List<ROI>();


        [NonSerialized]
        private string result;
        [NonSerialized]
        private bool isOk = false;
        [NonSerialized]
        protected bool isRealOk = false;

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
        public HRegion RegionAffine;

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
        protected frmToolSetting settingUnit;

        public virtual string Name
        {
            get
            {
                return name;
            }
        }
        public virtual string Note
        {
            set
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
        [Browsable(false)]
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
        //[Browsable(false)]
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
        //[Browsable(false)]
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

        public virtual bool IsRealOk()
        {
            return isRealOk;
        }
        public abstract string GetToolType();

        public void SetToolName(string name)
        {
            this.name = name;
        }
        public abstract frmToolSetting GetSettingUnit();
        public virtual void Run(HImage image)
        {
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
                Util.WriteLog(this.GetType(), ex);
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
            isOk = false;
            isRealOk = false;
            RuningFinish = false;
            result = "";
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
            settingUnit = null;
            result = "";
            isOk = false;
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
    }
}
