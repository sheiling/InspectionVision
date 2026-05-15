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

namespace Yoga.Units
{
    public partial class CCDataUnit : UserControl
    {
        public CCDataUnit()
        {
            InitializeComponent();

            dataGridView_CCD_Result.Rows.Add();
            dataGridView_CCD_Result.Rows[0].Cells[0].Value = "左工位";//
            dataGridView_CCD_Result.Rows[0].Cells[1].Value = "CCD1";//
            dataGridView_CCD_Result.Rows.Add();
            dataGridView_CCD_Result.Rows[1].Cells[0].Value = "左工位";//
            dataGridView_CCD_Result.Rows[1].Cells[1].Value = "CCD2";//

            dataGridView_CCD_Result.Rows.Add();
            dataGridView_CCD_Result.Rows[2].Cells[0].Value = "右工位";//
            dataGridView_CCD_Result.Rows[2].Cells[1].Value = "CCD1";//
            dataGridView_CCD_Result.Rows.Add();
            dataGridView_CCD_Result.Rows[3].Cells[0].Value = "右工位";//
            dataGridView_CCD_Result.Rows[3].Cells[1].Value = "CCD2";//


        }

        private void InitData(tagPos2 p1,tagPos2 p2)
        {
            dataGridView_CCD_Result.Rows[0].Cells[1].Value = p1.X.ToString()+"//" + p1.Y.ToString()+"//"+ p1.R.ToString();
            dataGridView_CCD_Result.Rows[1].Cells[1].Value = p2.X.ToString() + "//" + p2.Y.ToString() + "//" + p2.R.ToString();
        }

        public void UpdataData(tagPos2 p1, tagPos2 p2)
        {
            dataGridView_CCD_Result.Rows[0].Cells[4].Value = p1.X.ToString() + "//" + p1.Y.ToString() + "//" + p1.R.ToString();
            dataGridView_CCD_Result.Rows[2].Cells[4].Value = p2.X.ToString() + "//" + p2.Y.ToString() + "//" + p2.R.ToString();

            //dataGridView_CCD_Result.Rows[0].Cells[4].Value = p1.X;
            //dataGridView_CCD_Result.Rows[0].Cells[4].Value = p1.Y;
            //dataGridView_CCD_Result.Rows[0].Cells[4].Value = p1.R;

            //dataGridView_CCD_Result.Rows[2].Cells[4].Value = p2.X;
            //dataGridView_CCD_Result.Rows[2].Cells[4].Value = p2.Y;
            //dataGridView_CCD_Result.Rows[2].Cells[4].Value = p2.R;

        }
    }
}
