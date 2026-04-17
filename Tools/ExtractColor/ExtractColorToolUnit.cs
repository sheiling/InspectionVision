using System;
using System.Windows.Forms;
using HalconDotNet;
using Yoga.ImageControl;
using System.Collections.Generic;
using Yoga.Tools.Matching;
using System.Linq;

namespace Yoga.Tools.ExtractColor
{
    public partial class ExtractColorToolUnit : ToolsSettingUnit
    {
        public bool locked = false;
        private ExtractColorTool tool;
        /// <summary>halcon窗体控制</summary>
        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
		public ROIController ROIController;

        public ExtractColorToolUnit(ExtractColorTool tool)
        {
            InitializeComponent();
            mView =hWndUnit1.HWndCtrl;
            this.tool = tool;
            ROIController = new ROIController();

            roiActUnit1.RoiController = ROIController;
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
                    tool.ModelRegion = ROIController.GetModelRegion();

                    ROI searchRoi = ROIController.ROIList.Find(x => x.OperatorFlag == ROIOperation.None);
                    if (searchRoi != null)
                    {
                        tool.SearchRegion = searchRoi.GetRegion();                        
                        //ShowModelGraphics();
                    }
                    tool.ROIList = ROIController.ROIList;
                    TestModelButton_Click(null, null);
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

        private void TestModelButton_Click(object sender, EventArgs e)
        {
            txtResult.Text = "";
            if (tool.Mat2DManger.UseMat2D)
            {
                ToolBase toolTmp = tool.Mat2DManger.MatchingTool as ToolBase;
                toolTmp.Run(tool.TrainImage);
            }
            tool.Run(tool.TrainImage);

            string resultMessage = string.Format("查找结果\r\n面积: {0}",
                tool.Result);

            ShowModelGraphics();
            txtResult.Text = resultMessage;
        }

        private void Code2DToolUnit_Load(object sender, EventArgs e)
        {

            if (tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }
            TestModelButton_Click(null, null);
        }

        private void btnAddPoint_Click(object sender, EventArgs e)
        {
            double x, y;
            try
            {
                mView.DrawPoint(out x, out y);
                tool.AddColorPoint(x, y);
                TestModelButton_Click(null, null);
            }
            catch(Exception)
            {

            }
        }

        private void btnDelPoint_Click(object sender, EventArgs e)
        {
            try
            {
                tool.DelLeastPoint();
                TestModelButton_Click(null, null);
            }
            catch (Exception)
            {

            }
        }

        private void btnResetPoint_Click(object sender, EventArgs e)
        {
            try
            {
                tool.ResetColorPoint();
                TestModelButton_Click(null, null);
            }
            catch (Exception)
            {

            }
        }
    }
}
