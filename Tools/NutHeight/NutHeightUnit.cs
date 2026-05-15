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

namespace Yoga.Tools.NutHeight
{
    public partial class NutHeightUnit : ToolsSettingUnit
    {
        public bool locked = false;
        private NutHeightTool tool;

        private bool SetST = false;
        private int theInsnum = 0;

        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
        public ROIController ROIController;

        public NutHeightUnit(NutHeightTool tool)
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
            chkUseCon3D.Checked = tool.beUseCon3D;


            circRad.Text = tool.CircRad.ToString();
            highTail.Text = tool.HighTail.ToString();
            bossRad.Text = tool.BossRad.ToString();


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
                if(tool.theshowImage!=null)
                {
                    mView.AddIconicVar(tool.theshowImage);
                }
                else
                {
                    mView.AddIconicVar(tool.TrainImage);
                }
                mView.Repaint();
            }
            dataGridView_results.DataSource = tool.listToolParam;
            dataGridView_results.CellClick += new DataGridViewCellEventHandler(this.dataGridView_CellClick);

            dataGridView_resultsST.DataSource = tool.listToolParamST;
            dataGridView_resultsST.CellClick += new DataGridViewCellEventHandler(this.dataGridView_CellSTClick);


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


                        if (!SetST)
                        {

                            //if (tool.listToolParam.Count <= ROIController.ActiveRoiIdx)
                            //{
                            //    if(tool.listToolParamST.Count>0&& ROIController.ActiveRoiIdx>= tool.listToolParam.Count+ tool.listToolParamST.Count)
                            //    {
                            //        tool.listToolParamST.Add(new skewsheightParam(tool.listToolParamST.Count + 1));
                            //        dataGridView_resultsST.Rows[ROIController.ActiveRoiIdx - tool.listToolParam.Count].Selected = true;
                            //        brepaint = true;
                            //        SetST = true;
                            //        theInsnum = dataGridView_results.RowCount;
                            //        button1.BackColor = Color.Green;
                            //        //MessageBox.Show("如需增加检测点请先清除基准点！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            //        break;

                            //        //return;
                            //    }
                            //    //double val = Convert.ToDouble(tool.Result);
                            //    if (tool.listToolParamST.Count < 1)
                            //    {
                            //        tool.listToolParam.Add(new matchingsParam(tool.listToolParam.Count + 1));
                            //    }
                            //}
                            //if(ROIController.ActiveRoiIdx <= tool.listToolParam.Count)
                            //{
                            //    dataGridView_results.Rows[ROIController.ActiveRoiIdx].Selected = true;
                            //}
                            if (tool.listToolParam.Count <= ROIController.ActiveRoiIdx && (ROIController.ActiveRoiIdx >= tool.listToolParam.Count + tool.listToolParamST.Count))
                            { 
                                if (tool.listToolParamST.Count < 1)
                                {
                                    tool.listToolParam.Add(new matchingsParam(tool.listToolParam.Count + 1));
                                    dataGridView_results.Rows[ROIController.ActiveRoiIdx].Selected = true;

                                }
                                else
                                {
                                    //ROIController1.ROIList.RemoveAt(ROIController1.ActiveRoiIdx);
                                    List<ROI> ROIList2 = new List<ROI>();
                                    for (int i = 0; i < tool.listToolParam.Count; i++)
                                    {
                                        ROIList2.Add(ROIController.ROIList[i]);
                                    }
                                    ROIList2.Add(ROIController.ROIList[ROIController.ActiveRoiIdx]);
                                    for (int i = tool.listToolParam.Count; i < ROIController.ActiveRoiIdx; i++)
                                    {
                                        ROIList2.Add(ROIController.ROIList[i]);
                                    }
                                    //Util.writelogsss("ROIController1:" + ROIController.ROIList.Count.ToString());
                                    //Util.writelogsss("ROIList2:" + ROIList2.Count.ToString());

                                    tool.listToolParam.Add(new matchingsParam(tool.listToolParam.Count + 1));

                                    dataGridView_results.Rows[ROIController.ActiveRoiIdx - tool.listToolParamST.Count].Selected = true;

                                    //Util.writelogsss("ActiveRoiIdx1:" + ROIController1.ActiveRoiIdx.ToString());
                                    //Util.writelogsss("ROIList2:" + ROIList2.Count.ToString());
                                    ROIController.ROIList = ROIList2;
                                    tool.ROIList = ROIController.ROIList;

                                    ROIController.ActiveRoiIdx = tool.listToolParam.Count - 1;



                                    //Util.writelogsss("ActiveRoiIdx2:" + ROIController1.ActiveRoiIdx.ToString());






                                }
                            }



                            brepaint = true;

                        }
                        else
                        {
                            if (tool.listToolParamST.Count <= ROIController.ActiveRoiIdx - tool.listToolParam.Count)
                            {
                                if(tool.listToolParamST.Count + 1> tool.listToolParam.Count)
                                {
                                    //MessageBox.Show("基准点数量应与检测点一致！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    //return;
                                }
                                //double val = Convert.ToDouble(tool.Result);
                                tool.listToolParamST.Add(new skewsheightParam(tool.listToolParamST.Count + 1));
                            }
                            if(ROIController.ActiveRoiIdx> tool.listToolParam.Count)
                            {
                                dataGridView_resultsST.Rows[ROIController.ActiveRoiIdx - tool.listToolParam.Count].Selected = true;
                                brepaint = true;
                            }
                            

                        }
                        brepaint = true;

                        ////ReSetCheck(ROIController.ActiveRoiIdx);
                    }

                    //brepaint = true;

                    break;
                case ViewMessage.DeletedActROI:
                    ROIController.DefineModelROI();
                    tool.ModelRegion = ROIController.GetModelRegion();

                    if (ViewMessage.DeletedActROI == e.ViewMessage)
                    {
                        int idx = ROIController.getDelROIIdx();
                        //if (tool.listToolParamST.Count >0&& tool.listToolParamST.Count+ tool.listToolParam.Count >= idx)
                        //{
                        //    tool.listToolParamST.RemoveAt(idx- tool.listToolParam.Count);
                        //    UpdataGridViews();
                        //}
                        //else if (tool.listToolParam.Count >= idx)
                        //{
                        //    tool.listToolParam.RemoveAt(idx);
                        //    UpdataGridViews();
                        //    //panel1.Enabled = false;
                        //}
                        if (tool.listToolParam.Count < idx)
                        {
                            tool.listToolParamST.RemoveAt(idx - tool.listToolParam.Count);
                            UpdataGridViews(0);
                        }
                        else if (tool.listToolParam.Count >= idx)
                        {
                            tool.listToolParam.RemoveAt(idx);
                            UpdataGridViews(1);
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
                    //mView.Repaint();
                }
            }
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (null != dataGridView_results.CurrentRow)
            {
                if(SetST)
                {
                    MessageBox.Show("当前正在设置基准点！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                //int rowIndex = dataGridView_results.CurrentRow.Index;//行
                int rowIndex = dataGridView_results.CurrentRow.Index;//行

                int colIndex = dataGridView_results.CurrentCell.ColumnIndex;//列
                ROIController.ActiveRoiIdx = rowIndex;
            }
        }
        private void dataGridView_CellSTClick(object sender, DataGridViewCellEventArgs e)
        {
            if (null != dataGridView_resultsST.CurrentRow)
            {
                if(button1.BackColor != Color.Green)
                {
                    SetST = true;
                    theInsnum = dataGridView_results.RowCount;
                    button1.BackColor = Color.Green;
                }
                int rowIndex = dataGridView_resultsST.CurrentRow.Index;//行
                int colIndex = dataGridView_resultsST.CurrentCell.ColumnIndex;//列
                ROIController.ActiveRoiIdx = rowIndex+ tool.listToolParam.Count;
            }
        }
        //private void UpdataGridViews()
        //{
        //    if(tool.listToolParamST.Count>0)
        //    {
        //        for (int i = 0; i < tool.listToolParamST.Count; i++)
        //        {
        //            tool.listToolParamST[i].id = i + 1;
        //        }
        //    }
        //    else
        //    {
        //        for (int i = 0; i < tool.listToolParam.Count; i++)
        //        {
        //            tool.listToolParam[i].id = i + 1;
        //        }
        //    }


        //}
        private void UpdataGridViews(int thel)
        {
            if (thel == 0)
            {
                for (int i = 0; i < tool.listToolParamST.Count; i++)
                {
                    tool.listToolParamST[i].id = i + 1;
                }
            }
            if (thel == 1)
            {
                for (int i = 0; i < tool.listToolParam.Count; i++)
                {
                    tool.listToolParam[i].id = i + 1;
                }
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
            dataGridView_resultsST.Refresh();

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

        private void chkUseCon3D_CheckedChanged(object sender, EventArgs e)
        {
            bool theuse = chkUseCon3D.Checked;
            tool.beUseCon3D = theuse;
            
            if (theuse)
            {
                tool.SetUseCon3DImage();
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(button1.BackColor==Color.Green)
            {
                SetST = false;
                button1.BackColor = Color.Azure;
            }
            else
            {
                SetST = true;
                theInsnum = dataGridView_results.RowCount;
                button1.BackColor = Color.Green;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tool.MatchRun(tool.TrainImage);
            mView.ClearList();
            mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
            mView.AddIconicVar(tool.TrainImage);
            Tool.RuningFinish = true;

            tool.betest = true;
            tool.ShowResult(mView);
            tool.betest = false;

            mView.Repaint();

            dataGridView_results.Refresh();
        }

        private void circRad_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int cirad = int.Parse(circRad.Text);
                if(cirad<5)
                {
                    cirad = 5;
                }

                tool.CircRad = cirad;
            }
            catch
            {

            }

        }

        private void highTail_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double hightail = double.Parse(highTail.Text);
                if (hightail < 0.01|| hightail > 0.99)
                {
                    hightail = 0.5;
                }

                tool.HighTail = hightail;
            }
            catch
            {

            }
        }

        private void bossRad_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int cirad = int.Parse(bossRad.Text);
                if (cirad < 5)
                {
                    cirad = 5;
                }

                tool.BossRad = cirad;
            }
            catch
            {

            }
        }
    }
}
