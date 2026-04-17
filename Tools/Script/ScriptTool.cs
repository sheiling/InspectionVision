using System;
using Yoga.ImageControl;
using unvell.ReoScript;
using unvell.ReoScript.Editor;
using HalconDotNet;
using System.Collections.Generic;
using System.Linq;
namespace Yoga.Tools.Script
{
    [Serializable]
  public  class ScriptTool : ToolBase,/*IToolEnable, */IToolRun
    {
        [NonSerialized]
        ScriptRunningMachine srm = new ScriptRunningMachine();


        string script = "";

        private static string toolType = "脚本控制";

        private List<string> variableNameList = new List<string>();

        private int count = 0;
        public static string ToolType
        {
            get
            {
                return toolType;
            }
        }

        public string Script
        {
            get
            {
                return script;
            }

            set
            {
                script = value;
            }
        }

        public ScriptRunningMachine Srm
        {
            get
            {
                return srm;
            }

            set
            {
                srm = value;
            }
        }

        public List<string> VariableNameList
        {
            get
            {
                return variableNameList;
            }

            set
            {
                variableNameList = value;
            }
        }

        public int Count
        {
            get
            {
                return count;
            }

            set
            {
                count = value;
            }
        }

        public ScriptTool(int settingIndex)
        {
            base.settingIndex = settingIndex;          
        }

       public void InitScript(ref ScriptRunningMachine srm)
        {
            if (srm==null)
            {
                srm = new ScriptRunningMachine();
            }
            srm.Reset();
            srm.WorkMode |= unvell.ReoScript.MachineWorkMode.AllowDirectAccess
                       | unvell.ReoScript.MachineWorkMode.AllowCLREventBind
                       | unvell.ReoScript.MachineWorkMode.AllowImportTypeInScript;

            //CompiledScript script = srm.Compile("alert('Hello World');");
            //srm.RunCompiledScript(script);

            foreach (var item in variableNameList)
            {
                //表示通用工具注册
                if (item.StartsWith("C"))
                {
                    List<ToolBase> tools = ToolsFactory.ToolsDic[settingIndex].Where(x => x.Name == item).ToList();
                    if (tools==null||tools.Count!=1)
                    {
                        break;
                    }
                    srm.SetGlobalVariable(item, tools[0]);
                }
            }
        }

        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new ScriptToolUnit(this);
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
   
            
            if (srm==null)
            {
                InitScript(ref srm);
            }
            try
            {
                //srm.ex
                srm.Run(script);
            }catch (Exception ex)
            {
                Common.Util.Notify("脚本运行异常"+ex.Message);
            }
            HOperatorSet.CountSeconds(out t2);
            double tt = (t2 - t1) * 1000.0;
            RuningFinish = true;
            executionTime = tt;
        }

        public override void ShowResult(HWndCtrl viewCtrl)
        {
            if (RuningFinish==false)
            {
                return;
            }
        }

        public override void SetTrainingImage(HImage image)
        {
            return;
        }
    }
}
