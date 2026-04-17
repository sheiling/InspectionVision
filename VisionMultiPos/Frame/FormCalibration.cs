using GlassDemo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yoga.Camera;
using System.Threading;
using Yoga.Tools;
using HalconDotNet;
using Yoga.Common;
using Yoga.ImageControl;

namespace Yoga.Frame
{
    public partial class FormCalibration : Form
    {

       public ManualResetEvent calibEvent = new ManualResetEvent(false);

        private static FormCalibration frm = null;

        HImage hImge;
        HImage map;
        HTuple pixelPermm;
        public HWndCtrl mView;

        public static FormCalibration Instrance(HImage img)
        {
            if (frm == null || frm.IsDisposed)
            {
                frm = new FormCalibration(img);
            }
            return frm;
        }

        public FormCalibration(HImage img)
        {
            InitializeComponent();
            hImge = img;
            mView = hWndUnit1.HWndCtrl;
            Control.CheckForIllegalCrossThreadCalls = false;//线程里面设置控件的值需要加这个
        }

        private void FormCalibration_Load(object sender, EventArgs e)
        {
            mView.ClearList();
            mView.AddIconicVar(hImge);
            mView.Repaint();
        }


        public void  SetData(double x, double y)
        {
            //int logpos0, logpos1, actpos, speed;

            Util.Notify("calibEvent.set");
            calibEvent.Set();
        }


        private  async void button_calib_Click(object sender, EventArgs e)
        {
            //tagPos pos = ToolsFactory.Gt_Pos.p3;//指定拍照位置
            button_calib.Enabled = false;
            button_do_calib.Enabled = false;
            button_save_CalibFile.Enabled = false;
            await Task.Run(() => {
                try
                {

                    if (hImge.IsInitialized())
                    {
                        HRegion hGridRegion = hImge.FindRectificationGrid(25.0, 10.0);
                        HImage hReduce = hImge.ReduceDomain(hGridRegion);
                        HTuple row, col;
                        hReduce.SaddlePointsSubPix("facet", 1.5, 5, out row, out col);
                        HXLDCont cross = new HXLDCont();
                        cross.GenCrossContourXld(row, col, 10, 0.785398);


                        HXLD hxldConnectLines = hReduce.ConnectGridPoints(row, col, 0.9, 5.0);

                        int gridSpace = int.Parse(textBox1.Text);
                        HXLD meshes;
                        map = hReduce.GenGridRectificationMap(hxldConnectLines, out meshes, gridSpace, 0, row, col, "bilinear");
                        pixelPermm = 1.0 / gridSpace;

                        mView.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                        mView.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                        mView.AddIconicVar(cross);

                        mView.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "red");
                        mView.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);
                        mView.AddIconicVar(meshes);
                        mView.Repaint();

                    }
                }
                catch(HalconException E)
                {
                    Util.Notify(E.Message);
                }
            });



            button_calib.Enabled = true;
            button_do_calib.Enabled = true;
            button_save_CalibFile.Enabled = true;


        }
        private void button_do_calib_Click(object sender, EventArgs e)
        {
            Button bt = sender as Button;
            if (bt.Text == "显示标定后图像")
            {
                bt.Text = "显示原始图像";
                if (map.IsInitialized())
                {
                    HImage imageMapped = hImge.MapImage(map);
                    mView.ClearList();
                    mView.AddIconicVar(imageMapped);
                    mView.Repaint();
                }
            }
            else 
            {
                bt.Text = "显示标定后图像";

                if (hImge.IsInitialized())
                {
                    mView.ClearList();
                    mView.AddIconicVar(hImge);
                    mView.Repaint();
                }
            }
        }

        private void button_save_CalibFile_Click(object sender, EventArgs e)
        {

            string filePath = Environment.CurrentDirectory + "\\Pixel2mm.tup";

            try
            {
                HOperatorSet.WriteTuple(pixelPermm, filePath);
                filePath = Environment.CurrentDirectory + "\\map";
                map.WriteImage("tiff", 0, filePath);
                MessageBox.Show("保存成功");
            }

            catch (HalconException ex)
            {
                Common.Util.writelogsss(ex.Message);
                MessageBox.Show("数据保存失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
    }
}
