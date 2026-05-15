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
    public partial class FormAccuracySet : Form
    {
        public int index = 0;

        public FormAccuracySet()
        {
            InitializeComponent();
            //numericUpDown_count1.Value = (decimal)ToolsFactory.DevParam.fitCount1;
            tagPos2 posGlass = new tagPos2();
            tagPos2 posMo = new tagPos2();

            label_default_posX.Text = posGlass.X.ToString("f2");
            label_default_posY.Text = posGlass.Y.ToString("f2");
            label_default_posR.Text = posGlass.R.ToString("f3");

            label_mo_X.Text = posMo.X.ToString("f2");
            label_mo_Y.Text = posMo.Y.ToString("f2");
            label_mo_R.Text = posMo.R.ToString("f3");

            Init();
        }

        private void  Init()
        {
            //numericUpDown_marginleft.Value = (decimal)ToolsFactory.DevParam[index].disMarginLeft;
            //numericUpDown_marginUp.Value = (decimal)ToolsFactory.DevParam[index].disMarginUp;
            //numericUpDown1.Value = (decimal)ToolsFactory.DevParam[index].disOffsetR;//

            //numericUpDown_count2.Value = (decimal)ToolsFactory.DevParam[index].fitCount2;
            //Accur_X.Value = (decimal)ToolsFactory.DevParam[index].accurX;
            //Accur_Y.Value = (decimal)ToolsFactory.DevParam[index].accurY;
            //Accur_R.Value = (decimal)ToolsFactory.DevParam[index].accurR;

            //numericUpDown_offsetX.Value = (decimal)ToolsFactory.DevParam[index].offsetX;
            //numericUpDown_offsetY.Value = (decimal)ToolsFactory.DevParam[index].offsetY;
            //numericUpDown_offsetR.Value = (decimal)ToolsFactory.DevParam[index].offsetR;

            //comboBox_fitmode.SelectedIndex = (int)ToolsFactory.DevParam[index].fitmode;

            //label_chaX.Text = ToolsFactory.DevParam[index].glass2MoWidth.ToString("f2");
            //label_chaY.Text = ToolsFactory.DevParam[index].glass2MoHeight.ToString("f3");


        }

        private void button1_Clear_Click(object sender, EventArgs e)
        {
            //ToolsFactory.GtPos.glassDefaultPos2.X = 0.0;
            //ToolsFactory.GtPos.glassDefaultPos2.Y = 0.0;
            //ToolsFactory.GtPos.glassDefaultPos2.R = 0.0;
            //ToolsFactory.GtPos.moDefaultPos2.X = 0.0;
            //ToolsFactory.GtPos.moDefaultPos2.Y = 0.0;
            //ToolsFactory.GtPos.moDefaultPos2.R = 0.0;

            //ToolsFactory.DevParam[index].glass2MoWidth = 0.0;
            //ToolsFactory.DevParam[index].glass2MoHeight = 0.0;
           Init();
        }

        //膜与硅胶角度补偿
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            //ToolsFactory.DevParam[index].disOffsetR = (double)numericUpDown1.Value;
        }

        private void numericUpDown_count1_ValueChanged(object sender, EventArgs e)
        {
            //ToolsFactory.DevParam.fitCount1 = (int)numericUpDown_count1.Value;
        }


        private void numericUpDown_marginleft_ValueChanged(object sender, EventArgs e)
        {
//             ToolsFactory.DevParam[index].disMarginLeft = (double)numericUpDown_marginleft.Value;
        }

        private void numericUpDown_marginUp_ValueChanged(object sender, EventArgs e)
        {
//             ToolsFactory.DevParam[index].disMarginUp = (double)numericUpDown_marginUp.Value;
        }

        private void numericUpDown_count2_ValueChanged(object sender, EventArgs e)
        {
//             Tools.ToolsFactory.DevParam[index].fitCount2 = (int)numericUpDown_count2.Value;

        }
        private void Accur_X_ValueChanged(object sender, EventArgs e)
        {
//             Tools.ToolsFactory.DevParam[index].accurX = (double)Accur_X.Value;

        }

        private void Accur_Y_ValueChanged(object sender, EventArgs e)
        {
//             Tools.ToolsFactory.DevParam[index].accurY= (double)Accur_Y.Value;

        }

        private void Accur_R_ValueChanged(object sender, EventArgs e)
        {
//             Tools.ToolsFactory.DevParam[index].accurR = (double)Accur_R.Value;
        }

        private void numericUpDown_offsetX_ValueChanged(object sender, EventArgs e)
        {
//             ToolsFactory.DevParam[index].offsetX = (double)numericUpDown_offsetX.Value;

        }

        private void numericUpDown_offsetY_ValueChanged(object sender, EventArgs e)
        {
//             ToolsFactory.DevParam[index].offsetY = (double)numericUpDown_offsetY.Value;
        }

        private void numericUpDown_offsetR_ValueChanged(object sender, EventArgs e)
        {
//             ToolsFactory.DevParam[index].offsetR = (double)numericUpDown_offsetR.Value;
        }

        private void comboBox_fitmode_SelectedIndexChanged(object sender, EventArgs e)
        {
//             ToolsFactory.DevParam[index].fitmode = (FitMode)comboBox_fitmode.SelectedIndex;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            index = 0;
            Init();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            index = 1;
            Init();
        }
    }
}
