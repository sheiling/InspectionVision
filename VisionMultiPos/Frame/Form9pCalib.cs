using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yoga.Common;
using Yoga.TCP;

namespace Yoga.Frame
{
    public partial class Form9pCalib : Form
    {
        private static Form9pCalib frm = null;

        InovanceModbusTcp  modTcp;

        HTuple homMat2D = new HTuple();//
        HTuple homMat2D1 = new HTuple();//


        public int calibIndex = 0;
        public static Form9pCalib Instrance(InovanceModbusTcp modbusTcp)
        {
            if (frm == null || frm.IsDisposed)
            {
                frm = new Form9pCalib(modbusTcp);
            }
            return frm;
        }

        public Form9pCalib(InovanceModbusTcp modbusTcp)
        {
            InitializeComponent();
            modTcp = modbusTcp;
            CheckForIllegalCrossThreadCalls = false;//线程里面设置控件的值需要加这个
        }


        private void Form9pCalib_Load(object sender, EventArgs e)
        {
            
        }

        public void SetData(double px, double py,double qx, double qy)
        {
            DataGridViewRowCollection rows = dataGridView1.Rows;
            dataGridView1.Rows.Add();
            dataGridView1.Rows[rows.Count - 1].Cells["column_no"].Value = rows.Count;

            dataGridView1.Rows[rows.Count - 1].Cells["column_rx"].Value = qx;
            dataGridView1.Rows[rows.Count - 1].Cells["column_ry"].Value = qy;
            dataGridView1.Rows[rows.Count - 1].Cells["column_px"].Value = px;
            dataGridView1.Rows[rows.Count - 1].Cells["column_py"].Value = py;
            calibIndex++;
            modTcp.EnableReceiveDataEvent(true);
            Util.Notify("calibEvent.set");
        }

        private   void button_calib_Click(object sender, EventArgs e)
        {
            Util.Notify("开始九点标定...");
             modTcp.Write(1, 132);
            calibIndex = 0;
            modTcp.EnableReceiveDataEvent(true);
            modTcp.DoRun(true);

        }

        private void button_do_calib_Click(object sender, EventArgs e)
        {
            DataGridViewRowCollection rows = dataGridView1.Rows;

            if (rows.Count < 8)
            {
                MessageBox.Show("请先生成至少九个点坐标");
                return;
            }

            HTuple realRow = new HTuple(), realCol = new HTuple();
            HTuple imageRow = new HTuple(), imageCol = new HTuple();

            for (int i = 0; i < rows.Count; i++)
            {
                realRow[i] = Convert.ToDouble(dataGridView1.Rows[i].Cells["column_rx"].Value.ToString());
                realCol[i] = Convert.ToDouble(dataGridView1.Rows[i].Cells["column_ry"].Value.ToString());
                imageRow[i] = Convert.ToDouble(dataGridView1.Rows[i].Cells["column_px"].Value.ToString());
                imageCol[i] = Convert.ToDouble(dataGridView1.Rows[i].Cells["column_py"].Value.ToString());
            }

            HOperatorSet.VectorToHomMat2d(imageRow, imageCol, realRow, realCol, out homMat2D);

            HOperatorSet.VectorToHomMat2d(realRow, realCol, imageRow, imageCol, out homMat2D1);

            HTuple checkRow, checkCol;
            HOperatorSet.AffineTransPoint2d(homMat2D, imageRow, imageCol, out checkRow, out checkCol);

            //获取到行及列方向的误差
            HTuple errRow = (realRow - checkRow).TupleAbs();
            HTuple errCol = (realCol - checkCol).TupleAbs();
            HTuple errRowMax = errRow.TupleMax() ;
            HTuple errColMax = errCol.TupleMax() ;

            string s_err = "标定完成,最大误差: 行-" + errRowMax.D.ToString("f4") + "列-" + errColMax.D.ToString("f4");
            MessageBox.Show(s_err);
        }

        private void button_save_CalibFile_Click(object sender, EventArgs e)
        {
            if(homMat2D.TupleLength() <=0)
            {
                MessageBox.Show("请先生成标定文件");
                return;
            }
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string files = saveFileDialog1.FileName;
                try
                {
                    HOperatorSet.WriteTuple(homMat2D, files);
                    //files = saveFileDialog1.FileName+"1";
                    //HOperatorSet.WriteTuple(homMat2D1, files);

                }
                catch (HalconException ex)
                {
                    Common.Util.writelogsss(ex.Message);
                    MessageBox.Show("数据保存失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                MessageBox.Show("保存成功");
            }
            else
            {
                MessageBox.Show("文件未保存");
            }
        }

        private void Form9pCalib_FormClosing(object sender, FormClosingEventArgs e)
        {
            //modTcp.Close();
            modTcp.DoRun(false);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //modTcp.Read(133, ref val);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            for(int i =0;i<25;i++)
            {
                SetData(1.11, 2.11, 0.88, 0.99);
            }
        }
    }
}
