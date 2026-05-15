using System;
using System.Windows.Forms;
using unvell.ReoScript.Editor;
using unvell.ReoScript;

namespace Yoga.Tools.Script
{
    public partial class ScriptToolUnit : ToolsSettingUnit
    {

        public bool locked = false;
        private ScriptTool tool;

        public ScriptToolUnit(ScriptTool tool)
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
            foreach (var item in ToolsFactory.ToolsDic[tool.SettingIndex])
            {
                    lstAllVariable.Items.Add(item.Name);
            }

            if (tool.VariableNameList != null)
            {
                foreach (var item in tool.VariableNameList)
                {
                    lstUseVariable.Items.Add(item);
                }
            }
        }
        private void btnAddVariable_Click(object sender, EventArgs e)
        {
            if (lstAllVariable.SelectedItems.Count==0)
            {
                MessageBox.Show("请选择变量", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            foreach (ListViewItem item in lstAllVariable.SelectedItems)
            {
                ListViewItem tmp= lstUseVariable.FindItemWithText(item.Text);
                if (tmp == null)
                {
                    lstUseVariable.Items.Add(item.Text);
                }              
            }

            ListViewItem tmp1 = lstUseVariable.FindItemWithText(tool.Name);
            if (tmp1 == null)
            {
                lstUseVariable.Items.Add(tool.Name);
            }

            tool.VariableNameList.Clear();
            foreach (ListViewItem item in lstUseVariable.Items)
            {
                tool.VariableNameList.Add(item.Text);
            }
        }

        private void btnSubVariable_Click(object sender, EventArgs e)
        {
            if (lstUseVariable.SelectedItems.Count == 0)
            {
                MessageBox.Show("请选择变量", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            foreach (ListViewItem item in lstUseVariable.SelectedItems)
            {
                if (item.Text!=tool.Name)
                {
                    lstUseVariable.Items.Remove(item);
                }              
            }
        }


       
        private void btnEditScript_Click(object sender, EventArgs e)
        {
            using (ReoScriptEditor editor = new ReoScriptEditor())
            {
                if (tool.Script.Length > 1)
                {
                    editor.Script = tool.Script;
                }
                ScriptRunningMachine srm=new ScriptRunningMachine();
                tool.InitScript(ref srm);
                
                editor.Srm=srm;
                editor.ShowDialog();


                tool.Script = editor.Script;
                ScriptRunningMachine srm1 = new ScriptRunningMachine();
                tool.InitScript(ref srm1);
                tool.Srm = srm1;
            }
        }
    }
}

