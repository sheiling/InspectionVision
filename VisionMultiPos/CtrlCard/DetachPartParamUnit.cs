using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yoga.Tools;

namespace Yoga.CtrlCard
{
    public partial class DetachPartParamUnit : UserControl
    {
        public DetachPartParamUnit()
        {
            InitializeComponent();

        }

        public void InitParam(tagCardParam  p)
        {
            //textBox_axis.Text = axis.ToString();
            textBox_startV.Text = p.startV.ToString();
            textBox_acc.Text = p.acc.ToString();
            textBox_speed.Text = p.speed.ToString();
            textBox_step.Text = p.pluse.ToString();
            textBox_plusedec.Text = p.plusedec.ToString();
            textBox_dec_low_speed.Text = p.decStartV.ToString();
            textBox_dec_high_speed.Text = p.decSpeed.ToString();
            textBox_dec_acc.Text = p.decAcc.ToString();
            textBox_partNum.Text = p.partNum.ToString();
            textBox_part_space.Text = p.partSpace.ToString();

            //textBox_smoothtime.Text = smoothtm.ToString();
            //textBox_dealytm.Text = delaytm.ToString();
        }

        #region 属性


        public int Step()
        {
            return int.Parse(textBox_step.Text);
        }

        public double StartV()
        {
            return double.Parse(textBox_startV.Text);
        }
        public double Speed()
        {
            return double.Parse(textBox_speed.Text);         
        }

        public double Acc()
        {
            return double.Parse(textBox_acc.Text);
        }
        public double Dec()
        {
            return double.Parse(textBox_acc.Text);
        }

        public int DecStep()
        {
            return int.Parse(textBox_plusedec.Text);
        }

        public double DecStartV()
        {
            return double.Parse(textBox_dec_low_speed.Text);
        }

        public double DecSpeed()
        {
            return double.Parse(textBox_dec_high_speed.Text);
        }

        public double DecAcc()
        {
            return double.Parse(textBox_dec_acc.Text);
        }

        public int PartNum()
        {
            return int.Parse(textBox_partNum.Text);
        }

        public double PartSpace()
        {
            return double.Parse(textBox_part_space.Text);
        }

        //public int SmoothTm()
        //{
        //    return int.Parse(textBox_smoothtime.Text);
        //}

        //public int DelayTm()
        //{
        //    return int.Parse(textBox_dealytm.Text);
        //}
        #endregion
    }
}
