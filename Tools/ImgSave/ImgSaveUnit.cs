using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Yoga.Tools.ImgSave
{
    public partial class ImgSaveUnit : ToolsSettingUnit
    {
        public bool locked = false;
        private ImageSave tool;


        public ImgSaveUnit(ImageSave tool)
        {
            InitializeComponent();
            this.tool = tool;
            locked = true;
            Init();
            base.Init(tool.Name, tool);
            locked = false;
        }

        private void Init()
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "请选择文件路径";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
               tool.Path= dialog.SelectedPath;
               textBox1.Text = tool.Path;
                //DirectoryInfo theFolder = new DirectoryInfo(tool.Path);
                ////theFolder 包含文件路径
                //FileInfo[] dirInfo = theFolder.GetFiles();
                ////遍历文件夹
                //foreach (FileInfo file in dirInfo)
                //{
                //    MessageBox.Show(file.ToString());
                //}
            }
        }
    }
}
