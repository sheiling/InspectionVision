using System;
using System.Windows.Forms;
using HalconDotNet;
using Yoga.ImageControl;
using System.Collections.Generic;
using Yoga.Tools.Matching;
using System.Linq;

namespace Yoga.Tools.Code2D
{
    public partial class Code2DToolUnit : ToolsSettingUnit
    {
        public bool locked = false;
        private Code2DTool tool;
        /// <summary>halcon窗体控制</summary>
        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
		public ROIController ROIController;
        HRegion hregionl;
        public Code2DToolUnit(Code2DTool tool)
        {
            InitializeComponent();
            mView =hWndUnit1.HWndCtrl;
            this.tool = tool;
            ROIController = new ROIController();

            mView.NotifyIconEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            ROIController.ROINotifyEvent += new EventHandler<ViewEventArgs>(UpdateViewData);

            locked=true;
            mView.useROIController(ROIController);

            ROIController.SetROISign(ROIOperation.Positive);

            Init();
            base.Init(tool.Name, tool);
            
            locked = false;
        }

        private void UpdateViewData(object sender, ViewEventArgs e)
        {
            switch (e.ViewMessage)
            {
                case ViewMessage.ChangedROISign:
                case ViewMessage.DeletedActROI:
                case ViewMessage.DelectedAllROIs:
                case ViewMessage.UpdateROI:
                case ViewMessage.ActivatedROI:
                case ViewMessage.CreatedROI:
                    bool genROI = ROIController.DefineModelROI();
                    hregionl = ROIController.GetModelRegion();
                    ROI searchRoi = ROIController.ROIList.Find(x => x.OperatorFlag == ROIOperation.None);
                    if (searchRoi != null)
                    {
                        tool.SearchRegion = searchRoi.GetRegion();
                        tool.ROIList = ROIController.ROIList;
                        ShowModelGraphics();
                    }
                    if (tool.TrainImage != null)
                    {
                        mView.ClearList();
                        mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());

                        mView.AddIconicVar(tool.TrainImage);
                        mView.Repaint();
                    }
                    break;
                case ViewMessage.ErrReadingImage:
                   
                    break;
                default:
                    break;
            }
        }

        private void Init()
        {
            if (tool.ROIList!=null)
            {
                ROIController.ROIList = tool.ROIList;
            }
           
            mView.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            mat2DMangerUnit1.Init(tool.Mat2DManger);
            tool.Mat2DManger.SelectMatchingToolObserver = new SelectMatchingToolDelegate(On_SelectMatchingTool);

            checkBox_use_MES.Checked = tool.IsUseMes;
            checkBox_MoreType.Checked = tool.IsMoreType;
            groupBox1.Visible = tool.IsMoreType;

            checkBox1.Checked = tool.IsChoose1;
            checkBox2.Checked = tool.IsChoose2;
            checkBox3.Checked = tool.IsChoose3;
            checkBox4.Checked = tool.IsChoose4;
            checkBox5.Checked = tool.IsChoose5;
            checkBox6.Checked = tool.IsChoose6;
            checkBox7.Checked = tool.IsChoose7;
            checkBox8.Checked = tool.IsChoose8;

            switch (tool.Channels)
            {
                case -1:
                    radioButton8.Checked = true;
                    break;

                case 0:
                    radioButton1.Checked = true;
                    break;
                case 1:
                    radioButton2.Checked = true;
                    break;
                case 2:
                    radioButton3.Checked = true;
                    break;
                case 3:
                    radioButton4.Checked = true;
                    break;
                case 4:
                    radioButton5.Checked = true;
                    break;
                case 5:
                    radioButton6.Checked = true;
                    break;
                case 6:
                    radioButton7.Checked = true;
                    break;
            }

            if (tool.mes_no <= 0) tool.mes_no = 1;
            numericUpDown1.Value = tool.mes_no;

            checkBox_RGB.Checked = tool.UseRGB;
            groupBox4.Visible = tool.UseRGB;
            if(tool.UseRGB)
            {
                nud_r.Value = (decimal)tool.Rr;
                nud_g.Value = (decimal)tool.Gg;
                nud_b.Value = (decimal)tool.Bb;

            }

        }
        private void On_SelectMatchingTool(IMatching matchingTool)
        {
            if (matchingTool == null || matchingTool.GetTrainingImage() == null)
            {
                return;
            }
            if (locked)
            {
                return;
            }
            tool.TrainImage = matchingTool.GetTrainingImage();
            if (tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }
        }
        private void reduceRect1Button_Click(object sender, EventArgs e)
        {
            ROIController.SetROIShapeNoOperator(new ROIRectangle2());
        }

        //private void button1_Click(object s;ender, EventArgs e)
        //{
        //    ROIController.SetROIShape(new ROIRectangle1());
        //}
        private void loadTestImgButton_Click(object sender, EventArgs e)
        {
            string file;

            if (openFileDialog2.ShowDialog() == DialogResult.OK)
            {
                file = openFileDialog2.FileName;
                tool.TrainImage = new HImage(file);
                if (tool.TrainImage != null)
                {
                    mView.ClearList();
                    mView.AddIconicVar(tool.TrainImage);
                    mView.Repaint();
                }
            }
        }

        private void ShowModelGraphics()
        {
            mView.ClearList();
            mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
            if (tool.TrainImage == null)
            {
                return;
            }
            mView.AddIconicVar(tool.TrainImage);
            Tool.RuningFinish = true;
            tool.ShowResult(mView);
            mView.Repaint();
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;

            RadioButton rb = sender as RadioButton;
            switch (rb.Text)
            {
                case "原图":
                case "Original":
                    tool.Channels = -1;
                    break;
                case "Gray":
                    tool.Channels = 0;
                    break;
                case "R":
                    tool.Channels = 1;
                    break;
                case "G":
                    tool.Channels = 2;
                    break;
                case "B":
                    tool.Channels = 3;
                    break;
                case "H":
                    tool.Channels = 4;
                    break;
                case "S":
                    tool.Channels = 5;
                    break;
                case "V":
                    tool.Channels = 6;
                    break;
            }

            tool.SingleImg = tool.SetSingalImg(tool.TrainImage, tool.Channels);
            if (tool.SingleImg != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.SingleImg);
                mView.Repaint();
            }
        }



        private void TestModelButton_Click(object sender, EventArgs e)
        {
            txtResult.Text = "";
            tool.Run(tool.TrainImage);

            string resultMessage = string.Format("查找结果\r\n编码格式: {0}\r\n找到文字{1}\r\n结果字符串: {2}",
                tool.CodeType, tool.BarCodeMessage,tool.Result);

            ShowModelGraphics();
            if (tool.Result != null && tool.Result != "")
            {
                tool.Target = tool.Result;
            }
            txtResult.Text = resultMessage;
        }

        private void Code2DToolUnit_Load(object sender, EventArgs e)
        {
            UpDownStartIndex.Value = tool.StartIndex;
            UpDownLength.Value = tool.Length;
            if (tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }
        }

        private void UpDownStartIndex_ValueChanged(object sender, EventArgs e)
        {
            tool.StartIndex = (int)UpDownStartIndex.Value;
        }

        private void UpDownLength_ValueChanged(object sender, EventArgs e)
        {
            tool.Length = (int)UpDownLength.Value;
        }

        private void button_del_roi_Click(object sender, EventArgs e)
        {
            ROIController.Reset();
            tool.SearchRegion = null;
        }

        private void groupBoxCreateROI_Enter(object sender, EventArgs e)
        {
            
        }

        private void checkBox_use_MES_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;

            tool.IsUseMes = checkBox_use_MES.Checked;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.mes_no = Convert.ToInt32(numericUpDown1.Value);
        }

        private void checkBox_MoreType_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;

            groupBox1.Visible = checkBox_MoreType.Checked;
            tool.IsMoreType = checkBox_MoreType.Checked;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.IsChoose1 = checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.IsChoose2 = checkBox2.Checked;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.IsChoose3 = checkBox3.Checked;
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.IsChoose4 = checkBox4.Checked;
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.IsChoose5 = checkBox5.Checked;
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.IsChoose6 = checkBox6.Checked;
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.IsChoose7 = checkBox7.Checked;
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.IsChoose8 = checkBox8.Checked;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;

            groupBox4.Visible = checkBox_RGB.Checked;
            tool.UseRGB = checkBox_RGB.Checked;
        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void nud_b_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;

            double rrr = (double)nud_r.Value;
            double ggg = (double)nud_g.Value;
            double bbb = (double)nud_b.Value;

            tool.Rr = rrr;
            tool.Gg = ggg;
            tool.Bb = bbb;

            //tool.SingleImg = tool.SetRGBImg(tool.TrainImage, rrr, ggg, bbb);
            //if (tool.SingleImg != null)
            //{
            //    mView.ClearList();
            //    mView.AddIconicVar(tool.SingleImg);
            //    mView.Repaint();
            //}
        }


    }
}
