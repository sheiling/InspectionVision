using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Yoga.Camera;
using Yoga.Common;
using Yoga.Common.Comm;
using Yoga.Common.FileAct;
using Yoga;

namespace Yoga.Tools
{
    public enum JobStation
    {
        None=-1,
        左工位,
        右工位,
    }

    public enum tgUseToolsMode
    {
        左右共用=0,
        左右分开,
    }
    public enum FitMode
    {
        FitHoleAndSide=0,
        FitTwoHole,
        FitSides,
    }


    //[Serializable]
    public class tagPos
    {
        public int X=0;
        public int Y=0;
        public int Z=0;
        public int R=0;
    }

    [Serializable]
    public class tagPos2
    {
        public double X = 0.0;
        public double Y = 0.0;
        public double Z= 0.0;
        public double R = 0.0;
        public tagPos2() { }
        public tagPos2(double x,double y, double z,double r)
        {
            X = x;
            Y = y;
            Z = z;
            R = r;
        }
    }

    //[Serializable]
    public class tagCardParam//
    {
        public int axis;
        public int pluse;
        public double startV;
        public double speed;
        public double acc;
        public double dec;
        public int delaytm;

        public int plusedec;//剥料板步长
        public double decStartV;
        public double decSpeed;
        public double decAcc;
        public int partNum;
        public double partSpace;
    }


    [Serializable]
    public class tagDevParam//
    {
        public int putPos;
        public int outPos;
        public int[] shotPos = new int[5] { 0, 0, 0, 0, 0 };
        public int putDelaytm;
        public int outDelaytm;
        public int shotCount;
        public int manualSpeed;
        public int autoSpeed;
        public tagDevParam()
        {
            putPos = outPos=0;
            putDelaytm = 15;
            outDelaytm = 12;
            shotCount = 3;
            manualSpeed = 2000;
            autoSpeed = 5000;
            for (int i =0; i<shotPos.Length; i++)
            {
                shotPos[i] = 0;
            }
        }

    }


    [Serializable]
    public class GT_POS
    {
        //private tagPos2 acurPos1 = new tagPos2();//料1纠偏范围
        //private tagPos2 acurPos2 = new tagPos2();//料1纠偏范围
        //private tagPos2[] testPnt;
        //private tagPos2[] testPnt;
        //private tagPos2[] takePartPnt;

        //public tagPos2 AcurPos1
        //{
        //    get
        //    {
        //        if (null == acurPos1)
        //            acurPos1 = new tagPos2();
        //        return acurPos1;
        //    }
        //    set { acurPos1 = value; }
        //}

        //public tagPos2 AcurPos2
        //{
        //    get
        //    {
        //        if (null == acurPos2)
        //            acurPos2 = new tagPos2();
        //        return acurPos2;
        //    }
        //    set { acurPos2 = value; }
        //}

        //public tagPos2[] TestPnt
        //{
        //    get
        //    {
        //        if (null == testPnt)
        //        {
        //            testPnt = new tagPos2[4];
        //            for (int i = 0; i < testPnt.Length; i++)
        //            {
        //                testPnt[i] = new tagPos2();
        //            }
        //        }
        //        return testPnt;
        //    }
        //    set
        //    {
        //        testPnt = value;
        //    }
        //}

        //public tagPos2[] TakepartPnt
        //{
        //    get
        //    {
        //        if (null == takePartPnt)
        //        {
        //            takePartPnt = new tagPos2[4];
        //            for (int i = 0; i < takePartPnt.Length; i++)
        //            {
        //                takePartPnt[i] = new tagPos2();
        //            }
        //        }
        //        return takePartPnt;
        //    }
        //    set
        //    {
        //        takePartPnt = value;
        //    }
        //}

}


[Serializable]
    public class CameraPram
    {
        /// <summary>
        /// 曝光时间
        /// </summary>
        private long shutter = 500;
        /// <summary>
        /// 增益
        /// </summary>
        private double gain = 0;
        /// <summary>
        /// 外触发延时
        /// </summary>
        private double triggerDelayAbs = 10;
        /// <summary>
        /// 外触发防抖动
        /// </summary>
        private double lineDebouncerTimeAbs = 10;
        /// <summary>
        /// 输出信号输出时间
        /// </summary>
        private double outLineTime = 1000;

        private ImageAngle imageAngle = ImageAngle.角度0;

        private bool useFlag = true;

        private string grab_from_flag = "";

        public ImageAngle ImageAngle
        {
            get
            {
                return imageAngle;
            }
            set
            {
                imageAngle = value;
            }
        }
        public long Shutter
        {
            get
            {
                return shutter;
            }

            set
            {
                shutter = value;
            }
        }

        public double Gain
        {
            get
            {
                return gain;
            }

            set
            {
                gain = value;
            }
        }

        public double TriggerDelayAbs
        {
            get
            {
                return triggerDelayAbs;
            }

            set
            {
                triggerDelayAbs = value;
            }
        }

        public double LineDebouncerTimeAbs
        {
            get
            {
                return lineDebouncerTimeAbs;
            }

            set
            {
                lineDebouncerTimeAbs = value;
            }
        }

        public double OutLineTime
        {
            get
            {
                return outLineTime;
            }

            set
            {
                outLineTime = value;
            }
        }

        public bool UseFlag
        {
            get
            {
                return useFlag;
            }

            set
            {
                useFlag = value;
            }
        }

        public string GrabFromFlag
        {
            get
            {
                return grab_from_flag;
            }
            set
            {
                grab_from_flag = value;
            }
        }
    }


    [Serializable]
    public  class ToolSetting
    {
        public  Dictionary<int, BindingList<ToolBase>> toolsDic;

        public Dictionary<int, CameraPram> cameraPramDic;

        public tagDevParam devParam;

        public Dictionary<int, List<CameraPram>> oneCameraPramsDic;//相机参数

        //public Dictionary<int, List<CameraPram>> oneCameraPramsDic2;//右平台的相机参数

        public Rs232Param rs232Param;

        public string tkeyenceprj1;

        public string tkeyenceprj2;

        //public tagDevParam []devParam;

        //public List<bool> listbStationEnable;
        //public tgUseToolsMode useToolsMode = tgUseToolsMode.左右共用;//左右平台使用工具方式 
    }

    public static class ToolsFactory
    {
        // private static Dictionary<int, BindingList<ToolBase>> toolsDic;
        private static ToolSetting toolSetting = new ToolSetting();
        private static string keyenceprj1;

        private static string keyenceprj2;
        public static Rs232Param Rs232Param
        {
            get
            {
                if (toolSetting.rs232Param == null)
                {
                    toolSetting.rs232Param = new Rs232Param();
                }
                return toolSetting.rs232Param;
            }

            set
            {
                toolSetting.rs232Param = value;
            }
        }



        public static tagDevParam DevParam
        {
            get
            {
                if (null == toolSetting.devParam)
                {
                    toolSetting.devParam = new tagDevParam();

                }
                return toolSetting.devParam;
            }
            set
            {
                toolSetting.devParam = value;
            }
        }

        //public static string Keyenceprj1
        //{
        //    get
        //    {
        //        //if (projectPath == null)
        //        //{
        //        //    projectPath = projectPathInit;
        //        //}
        //        return keyenceprj1;
        //    }

        //    set
        //    {
        //        keyenceprj1 = value;
        //    }
        //}
        //public static string Keyenceprj2
        //{
        //    get
        //    {
        //        //if (projectPath == null)
        //        //{
        //        //    projectPath = projectPathInit;
        //        //}
        //        return keyenceprj2;
        //    }

        //    set
        //    {
        //        keyenceprj2 = value;
        //    }
        //}

        //public static tgUseToolsMode  UseToolsMode
        //{
        //    get
        //    {
        //        return toolSetting.useToolsMode;
        //    }
        //    set
        //    {
        //        toolSetting.useToolsMode = value;
        //    }
        //}

        //public static GT_POS GtPos
        //{
        //    get
        //    {
        //        if (null == toolSetting.gtPos)
        //        {
        //            toolSetting.gtPos = new GT_POS();
        //        }
        //        return toolSetting.gtPos;
        //    }
        //    set
        //    {
        //        toolSetting.gtPos = value;
        //    }
        //}

        //public static List<bool> ListbStationEnable
        //{
        //    get
        //    {
        //        if (null == toolSetting.listbStationEnable)
        //        {
        //            toolSetting.listbStationEnable = new List<bool>();
        //            toolSetting.listbStationEnable.Add(true);
        //            toolSetting.listbStationEnable.Add(true);
        //        }
        //        return toolSetting.listbStationEnable;
        //    }
        //    set
        //    {
        //        toolSetting.listbStationEnable = value;
        //    }
        //}
        public static CameraPram GetCameraPram(int key)
        {
            if (toolSetting.cameraPramDic == null)
            {
                toolSetting.cameraPramDic = new Dictionary<int, CameraPram>();
            }
            if (toolSetting.cameraPramDic.ContainsKey(key) == false)
            {
                CameraPram camera1 = new CameraPram();
                toolSetting.cameraPramDic.Add(key, camera1);
            }

            return toolSetting.cameraPramDic[key];
        }


        public static Dictionary<int, List<CameraPram>> OneCameraPramsDic
        {
            get
            {
                if (toolSetting.oneCameraPramsDic == null)
                {
                    toolSetting.oneCameraPramsDic = new Dictionary<int, List<CameraPram>>();
                }

                return toolSetting.oneCameraPramsDic;
            }
        }

        //public static Dictionary<int, List<CameraPram>> OneCameraPramsDic2
        //{
        //    get
        //    {
        //        if (toolSetting.oneCameraPramsDic2 == null)
        //        {
        //            toolSetting.oneCameraPramsDic2 = new Dictionary<int, List<CameraPram>>();
        //        }

        //        return toolSetting.oneCameraPramsDic2;
        //    }
        //}


        public static List<CameraPram> GetCameraPramsList(int settingKey)
        {
            if (OneCameraPramsDic.ContainsKey(settingKey) == false)
            {
                List<CameraPram> cameraNewPram = new List<CameraPram>();
                OneCameraPramsDic.Add(settingKey, cameraNewPram);
            }
            return OneCameraPramsDic[settingKey];
        }

        //public static List<CameraPram> GetCameraPramsList2(int settingKey)
        //{
        //    if (OneCameraPramsDic2.ContainsKey(settingKey) == false)
        //    {
        //        List<CameraPram> cameraNewPram = new List<CameraPram>();
        //        OneCameraPramsDic2.Add(settingKey, cameraNewPram);
        //    }
        //    return OneCameraPramsDic2[settingKey];
        //}


        public static Dictionary<int, BindingList<ToolBase>> ToolsDic
        {
            get
            {
                if (toolSetting.toolsDic == null)
                {
                    toolSetting.toolsDic = new Dictionary<int, BindingList<ToolBase>>();
                }
                return toolSetting.toolsDic;
            }
        }
        public static BindingList<ToolBase> GetToolBindingList(int settingKey)
        {
            if (ToolsDic.ContainsKey(settingKey) == false)
            {
                BindingList<ToolBase> toolNew = new BindingList<ToolBase>();
                ToolsDic.Add(settingKey, toolNew);
            }
            return ToolsDic[settingKey];
        }

        private static T CreateInstance<T>(string fullName, object[] parameters)
        {
            try
            {
                object ect = Assembly.GetExecutingAssembly().CreateInstance(fullName, true, System.Reflection.BindingFlags.Default, null, parameters, null, null);//加载程序集，创建程序集里面的 命名空间.类型名 实例                
                return (T)ect;//类型转换并返回
            }
            catch (Exception ex)
            {
                Util.WriteLog(typeof(ToolsFactory), ex);
                //发生异常，返回类型的默认值
                return default(T);
            }
        }
        public static void CreateTool(int settingKey, string fullName)
        {
            object[] parameters = new object[1];
            parameters[0] = settingKey;
            ToolBase tool = CreateInstance<ToolBase>(fullName, parameters);
            if (tool == null)
            {
                throw new Exception("工具创建失败");
            }
            int index = -1;
            int name = 1;
            if (ToolsDic.ContainsKey(settingKey) == false)
            {
                BindingList<ToolBase> toolNew = new BindingList<ToolBase>();
                ToolsDic.Add(settingKey, toolNew);
            }
            string nameTmp = string.Format("C{0}{1:00}", settingKey, name);
            index = ToolsDic[settingKey].ToList().FindIndex(
               x => x.Name == nameTmp);
            while (index != -1)
            {
                name++;
                nameTmp = string.Format("C{0}{1:00}", settingKey, name);
                index = ToolsDic[settingKey].ToList().FindIndex(
               x => x.Name == nameTmp);
            }
            tool.SetToolName(nameTmp);
            if (tool != null)
            {
                ToolsDic[settingKey].Add(tool);
            }

        }



        public static void SaveTools(string path)
        {
            bool canSave = true;
            foreach (var item in ToolsDic.Values)
            {
                foreach (var item1 in item)
                {
                    item1.ClearTrainData();
                    if (SerializationFile.TrySerialize(item1) == false)
                    {
                        canSave = false;
                        throw new Exception(item1.Name + "数据异常");
                    }
                }
            }
            //toolSetting.tkeyenceprj1 = Keyenceprj1;
            //toolSetting.tkeyenceprj2 = Keyenceprj2;


            if (canSave)
            {
                SerializationFile.SerializeObject(path, toolSetting);
            }

            //string filepath = path.

            //foreach (var item in ToolsDic.Values)
            //{
            //    foreach (var item1 in item)
            //    {

            //        item1.SaveTrainImage(path);

            //    }
            //}

        }
        public static void ReadTools(string path)
        {
            foreach (var item in ToolsDic.Values)
            {
                foreach (var item1 in item)
                {
                    item1.ClearTestData();
                }
            }

            ToolSetting setting = SerializationFile.DeserializeObject(path) as ToolSetting;

            //Keyenceprj1 = setting.tkeyenceprj1;
            //Keyenceprj2 = setting.tkeyenceprj2;

            //Dictionary<int, BindingList<ToolBase>> tools = SerializationFile.DeserializeObject(
            //    path) as Dictionary<int, BindingList<ToolBase>>;
            if (setting == null)
            {

                Common.Util.Notify("工程数据加载失败,将重新初始化");
                toolSetting.toolsDic.Clear();

            }
            else
            {
                

                toolSetting = setting;
                foreach (var item in toolSetting.toolsDic.Values)
                {
                    foreach (var item1 in item)
                    {
                        item1.LoadTool();
                    }
                }
                Common.Util.Notify("工程数据加载成功");
            }
        }

        public static void DeleteTool(int cameraIndex, int index)
        {
            if (index < 0 || index > ToolsDic[cameraIndex].Count - 1)
            {
                return;
            }
            ToolsDic[cameraIndex].RemoveAt(index);
        }
        public static List<Type> GetAllToolsType()
        {
            List<Type> lstType = new List<Type>();
            Assembly assem = Assembly.GetExecutingAssembly();
            foreach (Type tChild in assem.GetTypes())
            {
                if (tChild.BaseType == (typeof(ToolBase)) && typeof(IToolEnable).IsAssignableFrom(tChild))
                {
                    lstType.Add(tChild);
                }
            }

            return lstType;
        }

        public static List<string> GetAllMatchingTools(int settingIndex)
        {
            List<string> toolNamelist = new List<string>();
            foreach (var item in ToolsDic[settingIndex])
            {
                if (typeof(IMatching).IsAssignableFrom(item.GetType()))
                {
                    toolNamelist.Add(item.Name);
                }
            }
            return toolNamelist;
        }
    }
}

