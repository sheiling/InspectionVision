using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yoga.Tools;

namespace Yoga.Frame
{
    public partial class FormInputTestPos : Form
    {
        public FormInputTestPos()
        {
            InitializeComponent();
        }

        private void FormInputTestPos_Load(object sender, EventArgs e)
        {
            //textBox_row1.Text = ToolsFactory.GtPos.TestPnt[0].X.ToString();
            //textBox_row2.Text = ToolsFactory.GtPos.TestPnt[1].X.ToString();
            //textBox_row3.Text = ToolsFactory.GtPos.TestPnt[2].X.ToString();
            //textBox_row4.Text = ToolsFactory.GtPos.TestPnt[3].X.ToString();

            //textBox_col1.Text = ToolsFactory.GtPos.TestPnt[0].Y.ToString();
            //textBox_col2.Text = ToolsFactory.GtPos.TestPnt[1].Y.ToString();
            //textBox_col3.Text = ToolsFactory.GtPos.TestPnt[2].Y.ToString();
            //textBox_col4.Text = ToolsFactory.GtPos.TestPnt[3].Y.ToString();

        }

        private void FormInputTestPos_FormClosing(object sender, FormClosingEventArgs e)
        {

            //ToolsFactory.GtPos.TestPnt[0].X = double.Parse(textBox_row1.Text);
            //ToolsFactory.GtPos.TestPnt[1].X = double.Parse(textBox_row2.Text);
            //ToolsFactory.GtPos.TestPnt[2].X = double.Parse(textBox_row3.Text);
            //ToolsFactory.GtPos.TestPnt[3].X = double.Parse(textBox_row4.Text);

            //ToolsFactory.GtPos.TestPnt[0].Y = double.Parse(textBox_col1.Text);
            //ToolsFactory.GtPos.TestPnt[1].Y=  double.Parse(textBox_col2.Text);
            //ToolsFactory.GtPos.TestPnt[2].Y=  double.Parse(textBox_col3.Text);
            //ToolsFactory.GtPos.TestPnt[3].Y=  double.Parse(textBox_col4.Text);


        }
    }
}
