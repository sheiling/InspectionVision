using System;
using System.Windows.Forms;
using HalconDotNet;
using Yoga.ImageControl;
using System.Collections.Generic;
using System.Linq;
using Yoga.Tools.Matching;
namespace Yoga.Tools.Code1D
{
    public partial class Code1DToolUnit : ToolsSettingUnit
    {
        public bool locked = false;
        private Code1DTool tool;
        /// <summary>halcon窗体控制</summary>
        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
		public ROIController ROIController;
        public Code1DToolUnit(Code1DTool tool)
        {
            InitializeComponent();
            mView = hWndUnit1.HWndCtrl;

            ROIController = new ROIController();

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

                    ROI searchRoi = ROIController.ROIList.Find(x => x.OperatorFlag == ROIOperation.None);
                    if (searchRoi != null)
                    {
                        tool.SearchRegion = searchRoi.GetRegion();
                        tool.ROIList = ROIController.ROIList;
                        ShowModelGraphics();
                    }
                    break;
                case ViewMessage.ErrReadingImage:
                    //MessageBox.Show("文件读取异常 \n" + mView.exceptionText,
                    //    "一维码助手",
                    //    MessageBoxButtons.OK,
                    //    MessageBoxIcon.Information);
                    break;
                default:
                    break;
            }
        }
        private void Init()
        {
            if (tool.ROIList != null)
            {
                ROIController.ROIList = tool.ROIList;
            }
            mat2DMangerUnit1.Init(tool.Mat2DManger);
            tool.Mat2DManger.SelectMatchingToolObserver = new SelectMatchingToolDelegate(On_SelectMatchingTool);

            UpDownStartIndex.Value = tool.StartIndex;
            UpDownLength.Value = tool.Length;

            checkBox_use_MES.Checked = tool.IsUseMes;
            numericUpDown1.Value = tool.mes_no;
                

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
            txtResult.Text = "查找中";
            tool.Run(tool.TrainImage);
            HTuple barCodeMessage = tool.Result;
            string resultMessage = string.Format("查找结果\r\n编码格式: {0}\r\n找到字符{1}\r\n结果字符串: {2}\r\n用时:{3:f2}",
                tool.CodeType, tool.BarCodeMessage, tool.Result,tool.ExecutionTime);
            ShowModelGraphics();
            if (tool.Result!=null&&tool.Result!="")
            {
                tool.Target = tool.Result;
            }
            txtResult.Text = resultMessage;
        }
        private void btnLoadImg_Click(object sender, EventArgs e)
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

        private void Code1DToolUnit_Load(object sender, EventArgs e)
        {
           
            if (tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }
        }

        private void UpDownStartIndex_ValueChanged(object sender, EventArgs e)
        {
            if (locked)
            {
                return;
            }
            tool.StartIndex = (int)UpDownStartIndex.Value;
        }

        private void UpDownLength_ValueChanged(object sender, EventArgs e)
        {
            if (locked)
            {
                return;
            }
            tool.Length = (int)UpDownLength.Value;
        }

        private void button_del_roi_Click(object sender, EventArgs e)
        {
            ROIController.Reset();
            tool.SearchRegion = null;

        }

        private void checkBox_use_MES_CheckedChanged(object sender, EventArgs e)
        {
            tool.IsUseMes = checkBox_use_MES.Checked;

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            tool.mes_no =Convert.ToInt32( numericUpDown1.Value);
        }
    }
}
