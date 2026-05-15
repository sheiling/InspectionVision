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

namespace Yoga.Tools.SkewCheck
{
    public partial class SkewCheckToolUnit : ToolsSettingUnit
    {
        public bool locked = false;
        private SkewCheckTool tool;
        /// <summary>halcon窗体控制</summary>
        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
        public ROIController ROIController;


        public SkewCheckToolUnit(SkewCheckTool tool)
        {
            InitializeComponent();

            mView = hWndUnit1.HWndCtrl;

            ROIController = new ROIController();

            roiActUnit1.RoiController = ROIController;
            mView.NotifyIconEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            ROIController.ROINotifyEvent += new EventHandler<ViewEventArgs>(UpdateViewData);

            mView.useROIController(ROIController);

            ROIController.SetROISign(ROIOperation.Positive);
            this.tool = tool;
            locked = true;
            Init();
            base.Init(tool.Name, tool);
            locked = false;

        }

        private void Init()
        {
            if (tool.ROIList != null)
            {
                ROIController.ROIList = tool.ROIList;
            }

            mat2DMangerUnit1.Init(tool.Mat2DManger);
            tool.Mat2DManger.SelectMatchingToolObserver = new SelectMatchingToolDelegate(On_SelectMatchingTool);


            UpDownThresholdMin.Value = (int)tool.MinGray;
            UpDownThresholdMax.Value = (int)tool.MaxGray;
            numericUpDown1.Value = (int)tool.MinArea;
            numericUpDown2.Value = (int)tool.BlobArea;

            TrackBar_Min.Value = (int)UpDownThresholdMin.Value;
            TrackBar_Max.Value = (int)UpDownThresholdMax.Value;
            trackBar_MinArea.Value = (int)numericUpDown1.Value;
            trackBar_BolbArea.Value = (int)numericUpDown2.Value;
            checkBox1.Checked = tool.IsReverseJudgement;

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
                    tool.ModelRegion = ROIController.GetModelRegion();

                    ROI searchRoi = ROIController.ROIList.Find(x => x.OperatorFlag == ROIOperation.None);
                    if (searchRoi != null)
                    {
                        tool.SearchRegion = searchRoi.GetRegion();
                        tool.ROIList = ROIController.ROIList;
                        //ShowModelGraphics();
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
            tool.TrainImage = matchingTool.GetTrainingImage();
            if (tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }
        }

        private void TestModelButton_Click(object sender, EventArgs e)
        {
            txtResult.Text = "查找中";
            if (null != tool.RegionAffine)
            {
                tool.RegionAffine.Dispose();
                tool.RegionAffine = null;
            }
            tool.Run(tool.TrainImage);

            string resultMessage = string.Format("查找结果:{0}\r\n得出面积: {1}\r\n用时:{2:f2}",
               tool.IsOk ? "OK" : "NG", tool.Result, tool.ExecutionTime);

            ShowModelGraphics();
            txtResult.Text = resultMessage;

            double dat = 100000;
            if (null != tool.hArea && tool.hArea.TupleLength() > 0)
            {
                dat = tool.hArea.TupleMean();
            }
            numericUpDown1.Maximum = (int)(dat * 0.8);
            trackBar_MinArea.Maximum = (int)(dat * 0.8);

            numericUpDown2.Maximum = (int)(dat);
            trackBar_BolbArea.Maximum = (int)(dat);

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
            if (tool.judgmentRegion != null && tool.judgmentRegion.IsInitialized())
            {
                mView.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                mView.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 2);
                mView.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "fill");
                mView.AddIconicVar(tool.judgmentRegion);
                mView.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            }
            mView.Repaint();
        }

        private void SkewCheckToolUnit_Load(object sender, EventArgs e)
        {
            if (tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }

        }
        private void setParams()
        {
            if (locked)
            {
                return;
            }
            tool.MinGray = (int)UpDownThresholdMin.Value;
            tool.MaxGray = (int)UpDownThresholdMax.Value;
            tool.MinArea = (int)numericUpDown1.Value;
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

            TrackBar_Min.Value = (int)UpDownThresholdMin.Value;

            setParams();
        }

        private void UpDownThresholdMax_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;
            TrackBar_Max.Value = (int)UpDownThresholdMax.Value;
            setParams();

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;
            trackBar_MinArea.Value = (int)numericUpDown1.Value;
            setParams();

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;
            tool.BlobArea = (int)numericUpDown2.Value;
            trackBar_BolbArea.Value = (int)numericUpDown2.Value;
        }

        private void TrackBar_Min_Scroll(object sender, EventArgs e)
        {
            UpDownThresholdMin.Value = TrackBar_Min.Value;
            UpDownThresholdMin.Refresh();

        }

        private void TrackBar_Max_Scroll(object sender, EventArgs e)
        {
            UpDownThresholdMax.Value = TrackBar_Max.Value;
            UpDownThresholdMax.Refresh();

        }

        private void trackBar_MinArea_Scroll(object sender, EventArgs e)
        {
            numericUpDown1.Value = trackBar_MinArea.Value;
            numericUpDown1.Refresh();
        }

        private void trackBar_BolbArea_Scroll(object sender, EventArgs e)
        {
            numericUpDown2.Value = trackBar_BolbArea.Value;
            numericUpDown2.Refresh();
        }

    }
}
