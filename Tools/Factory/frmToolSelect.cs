using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Yoga.Tools
{
    public delegate void NotifyAddDelegate();

    public partial class frmToolSelect : Form
    {
        List<Type> toolsTypeList = ToolsFactory.GetAllToolsType();
        int settingIndex;
        public NotifyAddDelegate Additem;
        public frmToolSelect(int settingIndex)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            this.settingIndex = settingIndex;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            int index = lsbxTools.SelectedIndex;
            if (index > -1)
            {
                try
                {
                    ToolsFactory.CreateTool(settingIndex, toolsTypeList[index].FullName);
                    Additem();
                    //this.DialogResult = DialogResult.OK;
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void frmToolSelect_Load(object sender, EventArgs e)
        {
            lsbxTools.Items.Clear();
            foreach (var item in toolsTypeList)
            {
                ////= item.GetField("toolName", BindingFlags.Static).GetValue(null).ToString();

                var var = item.GetProperty("ToolType");
                if (null != var)
                {
                    string tooltype = item.GetProperty("ToolType").GetValue(null, null).ToString();
                    if (tooltype.Length > 0)
                    {
                        lsbxTools.Items.Add(tooltype);
                    }
                }
            }
            //lsbxTools.Items.Add("图像保存");
        }

        private void lsbxTools_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lsbxTools.SelectedIndex;
            if (index > -1)
            {
                //txtToolName.Text=ToolsFactory.getf
            }
        }

        private void lsbxTools_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int index = this.lsbxTools.IndexFromPoint(e.Location);
            if (index != System.Windows.Forms.ListBox.NoMatches)
            {

                btnSelect_Click(sender, e);
            }
            else
            {
                lsbxTools.SelectedIndex = -1;//不做任何操作，将ListBox的选中项取消
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //int index = this.lsbxTools.IndexFromPoint(e.Location);
            //if (index != System.Windows.Forms.ListBox.NoMatches)
            //{

            //    btnSelect_Click(sender, e);
            //}
            //else
            //{
            //    lsbxTools.SelectedIndex = -1;//不做任何操作，将ListBox的选中项取消
            //}

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
