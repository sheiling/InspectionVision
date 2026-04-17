using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using Yoga.ImageControl;

namespace Yoga.Tools.Convert3DTo2D
{
    public partial class Convert3DTo2DToolUnit : ToolsSettingUnit
    {
        public bool locked = false;
        private Convert3DTo2DTool convert32tool;
        /// <summary>halcon窗体控制</summary>
        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
        public ROIController ROIController;


        public Convert3DTo2DToolUnit(Convert3DTo2DTool tool)
        {
            InitializeComponent();

            mView = hWndUnit1.HWndCtrl;

            ROIController = new ROIController();

            roiActUnit1.RoiController = ROIController;
            mView.NotifyIconEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            ROIController.ROINotifyEvent += new EventHandler<ViewEventArgs>(UpdateViewData);

            mView.useROIController(ROIController);

            ROIController.SetROISign(ROIOperation.Positive);
            this.convert32tool = tool;
            locked = true;
            Init();
            base.Init(tool.Name, tool);
            locked = false;

        }

        private void Init()
        {
            if (convert32tool.ROIList != null)
            {
                ROIController.ROIList = convert32tool.ROIList;
            }

            mat2DMangerUnit1.Init(convert32tool.Mat2DManger);
            convert32tool.Mat2DManger.SelectMatchingToolObserver = new SelectMatchingToolDelegate(On_SelectMatchingTool);


            UpDownThresholdMin.Value = (decimal)convert32tool.MinGray;
            UpDownThresholdMax.Value = (decimal)convert32tool.MaxGray;
            //numericUpDown1.Value = (int)tool.MinArea;
            //numericUpDown2.Value = (int)tool.BlobArea;

            //TrackBar_Min.Value = (int)UpDownThresholdMin.Value;
            //TrackBar_Max.Value = (int)UpDownThresholdMax.Value;
            //trackBar_MinArea.Value = (int)numericUpDown1.Value;
            //trackBar_BolbArea.Value = (int)numericUpDown2.Value;
            checkBox1.Checked = convert32tool.IsReverseJudgement;

        }

        private void UpdateViewData(object sender, ViewEventArgs e)
        {
            switch (e.ViewMessage)
            {
                case ViewMessage.ChangedROISign:
                case ViewMessage.UpdateROI:
                case ViewMessage.ActivatedROI:
                case ViewMessage.CreatedROI:
                    bool genROI = ROIController.DefineModelROI();
                    convert32tool.ModelRegion = ROIController.GetModelRegion();

                    ROI searchRoi = ROIController.ROIList.Find(x => x.OperatorFlag == ROIOperation.None);
                    if (searchRoi != null)
                    {
                        convert32tool.SearchRegion = searchRoi.GetRegion();
                        convert32tool.ROIList = ROIController.ROIList;
                        //ShowModelGraphics();
                    }
                    if (convert32tool.TrainImage != null)
                    {
                        mView.ClearList();
                        mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());

                        mView.AddIconicVar(convert32tool.TrainImage);
                        mView.Repaint();
                    }
                    break;

                case ViewMessage.DeletedActROI:
                    ROIController.DefineModelROI();
                    convert32tool.ModelRegion = ROIController.GetModelRegion();
                    //convert32tool.listBlobParam.Clear();
                    mView.Repaint();
                    break;



                case ViewMessage.DelectedAllROIs:
                    ROIController.DefineModelROI();
                    convert32tool.ModelRegion = ROIController.GetModelRegion();
                    //convert32tool.listBlobParam.Clear();
                    mView.Repaint();
                    break;

                case ViewMessage.ErrReadingImage:
                    //MessageBox.Show("文件读取异常 \n" + mView.exceptionText,
                    //    tool.ToolName,
                    //    MessageBoxButtons.OK,
                    //    MessageBoxIcon.Information);
                    break;
                default:
                    break;
            }
        }

        private void On_SelectMatchingTool(IMatching matchingTool)
        {
            if (matchingTool == null || matchingTool.GetTrainingImage() == null)
            {
                return;//
            }
            if (locked)
            {
                return;
            }
            convert32tool.TrainImage = matchingTool.GetTrainingImage();
            if (convert32tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(convert32tool.TrainImage);
                mView.Repaint();
            }
        }

        private void TestModelButton_Click(object sender, EventArgs e)
        {
            txtResult.Text = "";
            convert32tool.Run(convert32tool.TrainImage);

            string resultMessage = string.Format("查找结果\r\n编码格式: {0}",
                convert32tool.Result);

            ShowModelGraphics();
            if (convert32tool.Result != null && convert32tool.Result != "")
            {
                convert32tool.Target = convert32tool.Result;
            }
            txtResult.Text = resultMessage;

        }
        private void ShowModelGraphics()
        {
            mView.ClearList();
            mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
            if (convert32tool.TrainImage == null)
            {
                return;
            }
            mView.AddIconicVar(convert32tool.TestImage);
            Tool.RuningFinish = true;

            convert32tool.ShowResult(mView);
            if (convert32tool.judgmentRegion != null && convert32tool.judgmentRegion.IsInitialized())
            {
                mView.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                mView.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                mView.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "fill");
                mView.AddIconicVar(convert32tool.judgmentRegion);
                mView.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            }
            mView.Repaint();
        }

        private void SkewCheckToolUnit_Load(object sender, EventArgs e)
        {
            if (convert32tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(convert32tool.TrainImage);
                mView.Repaint();
            }

        }
        private void setParams()
        {
            if (locked)
            {
                return;
            }
            convert32tool.MinGray = (double)UpDownThresholdMin.Value;
            convert32tool.MaxGray = (double)UpDownThresholdMax.Value;
            //tool.MinArea = (int)numericUpDown1.Value;
            //tool.BlobArea = (int)numericUpDown2.Value;
            //TrackBar_Min.Value = (int)UpDownThresholdMin.Value;
            TestModelButton_Click(null, null);
        }

        private void UpDownThresholdMin_ValueChanged(object sender, EventArgs e)
        {
            if (locked)
            {
                return;
            }
            //tool.MinGray = (int)UpDownThresholdMin.Value;

            //TrackBar_Min.Value = (int)UpDownThresholdMin.Value;

            setParams();
        }

        private void UpDownThresholdMax_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;
            //TrackBar_Max.Value = (int)UpDownThresholdMax.Value;
            setParams();

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;
            //trackBar_MinArea.Value = (int)numericUpDown1.Value;
            setParams();

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;
            //tool.BlobArea = (int)numericUpDown2.Value;
            //trackBar_BolbArea.Value = (int)numericUpDown2.Value;
        }

        private void TrackBar_Min_Scroll(object sender, EventArgs e)
        {
            //UpDownThresholdMin.Value = TrackBar_Min.Value;
            UpDownThresholdMin.Refresh();

        }

        private void TrackBar_Max_Scroll(object sender, EventArgs e)
        {
            //UpDownThresholdMax.Value = TrackBar_Max.Value;
            UpDownThresholdMax.Refresh();

        }

        private void trackBar_MinArea_Scroll(object sender, EventArgs e)
        {
            //numericUpDown1.Value = trackBar_MinArea.Value;
            //numericUpDown1.Refresh();
        }

        private void trackBar_BolbArea_Scroll(object sender, EventArgs e)
        {
            //numericUpDown2.Value = trackBar_BolbArea.Value;
            //numericUpDown2.Refresh();
        }

        private void btnLoadImg_Click(object sender, EventArgs e)
        {
            string file;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                file = openFileDialog1.FileName;
                convert32tool.TrainImage = new HImage(file);
                if (convert32tool.TrainImage != null)
                {
                    mView.ClearList();
                    mView.AddIconicVar(convert32tool.TrainImage);
                    mView.Repaint();
                }
            }


            //string file;

            //if (openFileDialog2.ShowDialog() == DialogResult.OK)
            //{
            //    file = openFileDialog2.FileName;
            //    tool.TrainImage = new HImage(file);
            //    if (tool.TrainImage != null)
            //    {
            //        mView.ClearList();
            //        mView.AddIconicVar(tool.TrainImage);
            //        mView.Repaint();
            //    }
            //}
        }
    }
}
