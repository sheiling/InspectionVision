using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yoga.ImageControl;
using HalconDotNet;
using Yoga.Tools.Matching;
using Yoga.Tools.NccMatching;

namespace Yoga.Tools.Matchings
{
    public partial class MatchingsUnit : ToolsSettingUnit
    {
        public bool locked = false;
        private MatchingsTool tool;

        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
        public ROIController ROIController;

        public MatchingsUnit(MatchingsTool tool)
        {
            InitializeComponent();
            this.tool = tool;
            mView = hWndUnit1.HWndCtrl;

            ROIController = new ROIController();
            //roiActUnit1.SwitchLan = ToolBase.switchlan;

            roiActUnit1.RoiController = ROIController;

            mView.NotifyIconEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            ROIController.ROINotifyEvent += new EventHandler<ViewEventArgs>(UpdateViewData);

            mView.useROIController(ROIController);
            base.Init(tool.Name, tool);

            ROIController.SetROISign(ROIOperation.Concat);
            mat2DMangerUnit1.Init(tool.Mat2DManger);
            tool.Mat2DManger.SelectMatchingToolObserver = new SelectMatchingToolDelegate(On_SelectMatchingTool);
        }

        private void MatchingsUnit_Load(object sender, EventArgs e)
        {
            locked = true;
            foreach (var item in ToolsFactory.ToolsDic[tool.SettingIndex])
            {
                if(item is MatchingTool)
                {
                    comboBox_model.Items.Add(item.Name);
                }
                if(item is NccMatchingTool)
                {
                    comboBox1.Items.Add(item.Name);
                }
                if (tool.modelfrom == item.Name)
                {
                    int idx = comboBox_model.Items.IndexOf(item.Name);
                    comboBox_model.SelectedIndex = idx;
                }
                if (tool.nccfrom == item.Name)
                {
                    int idx = comboBox1.Items.IndexOf(item.Name);
                    comboBox1.SelectedIndex = idx;
                }

            }

            if (tool.ROIList != null)
            {
                ROIController.ROIList = tool.ROIList;
                if (ROIController.ROIList.Count > 0)
                {
                    ROIController.ActiveRoiIdx = 0;
                }
            }
            if (tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }
            dataGridView_results.DataSource = tool.listToolParam;
            dataGridView_results.CellClick += new DataGridViewCellEventHandler(this.dataGridView_CellClick);

            locked = false;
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


        private void UpdateViewData(object sender, ViewEventArgs e)
        {
            if (locked) return;

            bool brepaint = false;

            switch (e.ViewMessage)
            {
                case ViewMessage.ChangedROISign:
                case ViewMessage.UpdateROI:
                case ViewMessage.ActivatedROI:
                case ViewMessage.CreatedROI:
                    bool genROI = ROIController.DefineModelROI();
                    tool.ModelRegion = ROIController.GetModelRegion();
                    ROI searchRoi = ROIController.ROIList.Find(x => x.OperatorFlag == ROIOperation.None);
                    if (searchRoi != null)
                    {
                        tool.ROIList = ROIController.ROIList;

                        tool.SearchRegion = searchRoi.GetRegion();
                    }

                    if (ROIController.ActiveRoiIdx >= 0)
                    {
                        if (tool.listToolParam.Count <= ROIController.ActiveRoiIdx)
                        {
                            //double val = Convert.ToDouble(tool.Result);
                            tool.listToolParam.Add(new matchingsParam(tool.listToolParam.Count + 1));
                        }
                        dataGridView_results.Rows[ROIController.ActiveRoiIdx].Selected = true;

                        //ReSetCheck(ROIController.ActiveRoiIdx);
                    }

                    brepaint = true;

                    break;
                case ViewMessage.DeletedActROI:
                    ROIController.DefineModelROI();
                    tool.ModelRegion = ROIController.GetModelRegion();

                    if (ViewMessage.DeletedActROI == e.ViewMessage)
                    {
                        int idx = ROIController.getDelROIIdx();
                        if (tool.listToolParam.Count >= idx)
                        {
                            tool.listToolParam.RemoveAt(idx);
                            UpdataGridViews();
                            //panel1.Enabled = false;
                        }
                    }
                    brepaint = true;

                    break;
                case ViewMessage.DelectedAllROIs:
                    ROIController.DefineModelROI();
                    tool.ModelRegion = ROIController.GetModelRegion();
                    tool.listToolParam.Clear();
                    brepaint = true;

                    //panel1.Enabled = false;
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
            if (brepaint)
            {
                //dataGridView_results.Refresh();
                if (tool.TrainImage != null)
                {
                    mView.ClearList();
                    mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());

                    mView.AddIconicVar(tool.TrainImage);
                    mView.Repaint();
                }
            }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (null != dataGridView_results.CurrentRow)
            {
                int rowIndex = dataGridView_results.CurrentRow.Index;//行
                int colIndex = dataGridView_results.CurrentCell.ColumnIndex;//列
                ROIController.ActiveRoiIdx = rowIndex;
            }
        }

        private void UpdataGridViews()
        {
            for (int i = 0; i < tool.listToolParam.Count; i++)
            {
                tool.listToolParam[i].id = i + 1;
            }
        }

        private void TestModelButton_Click(object sender, EventArgs e)
        {
            tool.Run(tool.TrainImage);
            mView.ClearList();
            mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
            mView.AddIconicVar(tool.TrainImage);
            Tool.RuningFinish = true;

            tool.ShowResult(mView);
            mView.Repaint();
            dataGridView_results.Refresh();
        }

        private void comboBox_model_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!locked)
            {
                   tool.modelfrom = comboBox_model.SelectedItem.ToString();
                    MatchingTool mt = ToolsFactory.ToolsDic[tool.SettingIndex].ToList().Find(x => (tool.modelfrom == x.Name)) as MatchingTool;
                    if (null!=mt)
                    {
                        if (null!=tool.shapemodel)
                        {
                            tool.shapemodel.Dispose();
                        }
                        tool.shapemodel = mt.ShapeModel;
                    }
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!locked)
            {
                tool.nccfrom = comboBox1.SelectedItem.ToString();
                NccMatchingTool mt = ToolsFactory.ToolsDic[tool.SettingIndex].ToList().Find(x => (tool.nccfrom == x.Name)) as NccMatchingTool;
                if (null != mt)
                {
                    if (null != tool.nccModel)
                    {
                        tool.nccModel.Dispose();
                    }
                    tool.nccModel = mt.nccModel;
                }
            }

        }
    }
}
