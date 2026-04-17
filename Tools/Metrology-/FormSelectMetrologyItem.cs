using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Yoga.Tools.Metrology
{
    public delegate void SelectMetrologyItemDelegate(int mode, string item1, string item2);

    public partial class FormSelectMetrologyItem : Form
    {
        private int mode;
        private int settingIndex;
        public SelectMetrologyItemDelegate NotifySelMeogObserver;
        public FormSelectMetrologyItem(int mode,int SettingIndex)
        {
            InitializeComponent();
            this.mode = mode;
            this.settingIndex = SettingIndex;
        }

        private void NotifySelMetrologyEvent()
        {
            if (comboBox1.SelectedIndex >=0 && comboBox2.SelectedIndex>=0)
            {
                NotifySelMeogObserver(mode,comboBox1.SelectedItem.ToString(), comboBox2.SelectedItem.ToString());

            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            NotifySelMetrologyEvent();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            NotifySelMetrologyEvent();
        }

        private void FormSelectMetrologyItem_Load(object sender, EventArgs e)
        {
            foreach (var item in ToolsFactory.ToolsDic[settingIndex])
            {
                if (item is Matching.MatchingTool || item is NccMatching.NccMatchingTool)
                {
                    if (0 == mode || 1 == mode || 2 == mode)
                    {
                        comboBox1.Items.Add(item.Name);
                        comboBox2.Items.Add(item.Name);
                    }
                    else if (3==mode)
                    {
                        comboBox1.Items.Add(item.Name);
                    }
                }
                if (item is Metrology.MetrologyTool)
                {
                    MetrologyTool tool = item as MetrologyTool;
                    foreach (var item1 in tool.ResultDataWorldList)
                    {
                        if (item1 is Tools.Metrology.MetrologyResultLine)
                        {
                            int idx = tool.ResultDataWorldList.IndexOf(item1);
                            string s = item.Name + ".L" + (idx + 1).ToString();
                            //if (0 == mode || 1 == mode || 2 == mode || 4 == mode)
                            {
                                comboBox1.Items.Add(s);
                                comboBox2.Items.Add(s);
                            }
                        }
                        if (item1 is Tools.Metrology.MetrologyResultCircularArc)
                        {
                            int idx = tool.ResultDataWorldList.IndexOf(item1);
                            string s = item.Name + ".C" + (idx + 1).ToString();
                            if (0 == mode || 1 == mode || 2 == mode  || 3 == mode)
                            {
                                comboBox1.Items.Add(s);
                            }
                        }
                    }
                }
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}
