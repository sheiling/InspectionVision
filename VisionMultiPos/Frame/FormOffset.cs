using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yoga.Frame
{
    public partial class FormOffset : Form
    {
        public FormOffset()
        {
            InitializeComponent();

            //Offset_X.Value = (decimal)Tools.ToolsFactory.Gt_Pos.offSetPos.X;
            //Offset_Y.Value = (decimal)Tools.ToolsFactory.Gt_Pos.offSetPos.Y;
            //Offset_R.Value = (decimal)Tools.ToolsFactory.Gt_Pos.offSetPos.R;
        }

        private void Offset_X_ValueChanged(object sender, EventArgs e)
        {
            //Tools.ToolsFactory.Gt_Pos.offSetPos.X = (double)Offset_X.Value;
        }


        private void Offset_Y_ValueChanged(object sender, EventArgs e)
        {
            //Tools.ToolsFactory.Gt_Pos.offSetPos.Y = (double)Offset_Y.Value;
        }

        private void Offset_Z_ValueChanged(object sender, EventArgs e)
        {
            //Tools.ToolsFactory.Gt_Pos.offSetPos.R = (double)Offset_R.Value;

        }

    }
}
