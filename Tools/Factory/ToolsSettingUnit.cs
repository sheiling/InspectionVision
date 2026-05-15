using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using HalconDotNet;

namespace Yoga.Tools
{
    [ToolboxItem(false)]
    public  partial class ToolsSettingUnit : UserControl
    {
        Tools.ToolBase tool;//ToolsSettingUnit
    
        private List<string> listCalibTupFile = new List<string>();

        public ToolBase Tool
        {
            get
            {
                return tool;
            }
        }

        public List<string> ListCalibTupFile
        {
            get
            {
                return listCalibTupFile;
            }
            set
            {
                listCalibTupFile = value;
            }
        }

        public void Init(string name, ToolBase tool)
        {
            this.lblToolsName.Text = name+" "+tool.Note;
            this.tool = tool;
        }

        public ToolsSettingUnit()
        {
            InitializeComponent();
            
        }

        public virtual void ShowTranResult()
        {

        }
        public virtual void Clear()
        {
            if (tool==null)
            {
                return;
            }
            tool.ClearTestData();
            foreach (var item in ToolsFactory.ToolsDic[tool.SettingIndex])
            {
                item.ClearResult();
            }
        }

        public void ReadCalibFile()
        {
            string filePath = Environment.CurrentDirectory + "\\";
            DirectoryInfo dir = new DirectoryInfo(filePath);
            foreach (FileInfo file in dir.GetFiles("*.tup", SearchOption.TopDirectoryOnly))
            {
                string sName = file.Name.Substring(0, file.Name.Length - file.Extension.Length);

                if("CCD1" == sName || "CCD2" == sName || "CCD3" == sName || "CCD4" == sName )
                {
                    listCalibTupFile.Add(sName);
                }
            }
        }
    }
}
