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
using Yoga.Tools.Factory;

namespace Yoga.Tools.PinCheck
{
    public partial class PinCheckToolUnit : ToolsSettingUnit
    {
        PinCheckTool tool;
        bool locked;
        /// <summary>halcon窗体控制</summary>
        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
        public ROIController ROIController;

        //List<CompmentText> listcpt = new List<CompmentText>();

        public PinCheckToolUnit(PinCheckTool tool)
        {
            InitializeComponent();
            mView = hWndUnit1.HWndCtrl;

            ROIController = new ROIController();
            //roiActUnit1.SwitchLan = ToolBase.switchlan;
            ROIController.CheckRad = (int)tool.CircRad;


            roiActUnit1.RoiController = ROIController;

            mView.NotifyIconEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            ROIController.ROINotifyEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            circRad.Text = tool.CircRad.ToString();

            mView.useROIController(ROIController);

            ROIController.SetROISign(ROIOperation.Concat);
            this.tool = tool;
            locked = true;
            Init();

            base.Init(tool.Name, tool);
            InitLanguage();
            locked = false;
        }

        public void InitLanguage()
        {
            //listcpt.Add(new CompmentText(label1, new string[] { "最小值", "MinGray" }));
            //listcpt.Add(new CompmentText(label2, new string[] { "最大值", "MaxGray" }));
            //listcpt.Add(new CompmentText(label3, new string[] { "最小面积", "min area" }));
            //listcpt.Add(new CompmentText(tabPageCreateModel, new string[] { "训练模型", "Train model" }));
            //listcpt.Add(new CompmentText(groupBox1, new string[] { "选择图像通道", "Select image channel" }));
            //listcpt.Add(new CompmentText(groupBox3, new string[] { "图像", "Image" }));
            //listcpt.Add(new CompmentText(btnLoadImg, new string[] { "加载图像", "Load Image" }));
            //listcpt.Add(new CompmentText(TestModelButton, new string[] { "训练图像", "Train Image" }));
            //listcpt.Add(new CompmentText(txtResult, new string[] { "结果", "Result" }));
            //listcpt.Add(new CompmentText(radioButton8, new string[] { "原图", "Original" }));
            //listcpt.Add(new CompmentText(groupBoxCreateROI, new string[] { "参数设置", "parameter settings" }));

            

            //listcpt.Add(new CompmentText(文件ToolStripMenuItem, new string[] { "文件(F)", "Open" }));
            //listcpt.Add(new CompmentText(打开工程ToolStripMenuItem, new string[] { "打开工程", "Open" }));
            //listcpt.Add(new CompmentText(保存工程ToolStripMenuItem, new string[] { "保存工程", "Save" }));
            //listcpt.Add(new CompmentText(另存为ToolStripMenuItem, new string[] { "另存为", "Save as" }));

            OnChangeLanguage();
        }

        public void OnChangeLanguage()
        {
            //foreach (var item in listcpt)
            //{
            //    item.Init(ToolBase.switchlan);
            //}
        }

        private void UpdataGridViews()
        {
            for (int i = 0; i < tool.listBlobParam.Count; i++)
            {
                tool.listBlobParam[i].id = i + 1;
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
                        tool.SearchRegion = searchRoi.GetRegion();
                        tool.ROIList = ROIController.ROIList;
                    }

                    if (ROIController.ActiveRoiIdx >= 0)
                    {
                        //panel1.Enabled = true;
                        tool.regionIdx = ROIController.ActiveRoiIdx + 1;
                        //tool.Run(tool.TrainImage);
                        if (tool.listBlobParam.Count <= ROIController.ActiveRoiIdx)
                        {
                            //double val = Convert.ToDouble(tool.Result);
                            tool.listBlobParam.Add(new BlobParam(tool.listBlobParam.Count+1));
                        }

                        dataGridView_results.Rows[ROIController.ActiveRoiIdx].Selected = true;

                        InitParams(ROIController.ActiveRoiIdx);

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
                        if (tool.listBlobParam.Count >= idx)
                        {
                            tool.listBlobParam.RemoveAt(idx);
                            UpdataGridViews();
                            //panel1.Enabled = false;
                        }
                    }
                    brepaint = true;

                    break;
                case ViewMessage.DelectedAllROIs:
                    ROIController.DefineModelROI();
                    tool.ModelRegion = ROIController.GetModelRegion();
                    tool.listBlobParam.Clear();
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
                dataGridView_results.Refresh();
                if (tool.SingleImg != null)
                {
                    mView.ClearList();
                    mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());

                    mView.AddIconicVar(tool.SingleImg);
                    mView.Repaint();
                }
            }
        }

        private void Init()
        {
            if (tool.ROIList != null)
            {
                ROIController.ROIList = tool.ROIList;
                if (ROIController.ROIList.Count > 0)
                {
                    ROIController.ActiveRoiIdx = 0;
                }
            }
            
            mat2DMangerUnit1.Init(tool.Mat2DManger);
            tool.Mat2DManger.SelectMatchingToolObserver = new SelectMatchingToolDelegate(On_SelectMatchingTool);

            //List<BlobParam> ll = tool.listBlobParam.ToList();
            if (null == tool.listBlobParam)
            {
                tool.listBlobParam = new BindingList<BlobParam>();
            }
            dataGridView_results.DataSource = tool.listBlobParam;

            if (null == tool.listPosParam)
            {
                tool.listPosParam = new BindingList<PositionParam>();
            }
            dataGridView_resultspp.DataSource = tool.listPosParam;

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
                case 7:
                    radioButton9.Checked = true;
                    break;
                case 8:
                    radioButton10.Checked = true;
                    break;
                case 9:
                    radioButton11.Checked = true;
                    break;
            }
            chkUseCon3D.Checked = tool.beUseCon3D;
            ckb_regionclose.Checked = tool.beUSEclose;
            txt_scale.Text = tool.PixelScale.ToString();
            InitParams(0);
        }
        private  void  InitParams(int idx)
        {
            locked = true;
            if (tool.listBlobParam.Count > 0)
            {
                UpDownThresholdMin.Value = (int)tool.listBlobParam[idx].thresmin;
                UpDownThresholdMax.Value = (int)tool.listBlobParam[idx].thresmax;
                numericUpDown1.Value = (int)tool.listBlobParam[idx].minarea;
                OpenCircleValue.Value = (int)tool.listBlobParam[idx].opencircle;
                CloseCircleValue.Value = (int)tool.listBlobParam[idx].closecircle;

                //numericUpDown2.Value = (int)tool.BlobArea;
                //OpenCircleValue.Value=tool


                //TrackBar_Min.Value = (int)UpDownThresholdMin.Value;
                //TrackBar_Max.Value = (int)UpDownThresholdMax.Value;
                //trackBar_MinArea.Value = (int)numericUpDown1.Value;

                //TrackBar_Open.Value = (int)OpenCircleValue.Value;
                //TrackBar_Close.Value = (int)CloseCircleValue.Value;
                //trackBar_BolbArea.Value = (int)numericUpDown2.Value;
                //checkBox1.Checked = tool.listBlobParam[idx].Invert;
            }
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
            tool.Mat2DManger.MatchingTool = matchingTool;
            if (tool.TrainImage != null)
             {
                tool.SingleImg = tool.SetSingalImg(tool.TrainImage, tool.Channels);
                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }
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

        private void TestModelButton_Click(object sender, EventArgs e)
        {
            txtResult.Text = "查找中";
            if(null!=tool.RegionAffine)
            {
                tool.RegionAffine.Dispose();
                tool.RegionAffine = null;
            }

            tool.Run(tool.TrainImage);

            string resultMessage = string.Format("查找结果:{0}\r\n得出面积: {1}\r\n用时:{2:f2}",
               tool.IsOk?"OK":"NG", tool.Result, tool.ExecutionTime);

            ShowModelGraphics();
            txtResult.Text = resultMessage;

            int idx = ROIController.ActiveRoiIdx;
            for (int i = 0; i < tool.listBlobParam.Count; i++)
            {
                double val = tool.listBlobParam[i].Value;
                tool.listBlobParam[i].trainval = val;
            }
            dataGridView_results.Refresh();
            dataGridView_resultspp.Refresh();

            //double dat = 100000;
            //if (null != tool.hArea && tool.hArea.TupleLength() > 0)
            //{
            //    dat = tool.hArea.TupleMean();
            //}
            //numericUpDown1.Maximum = (int)(dat * 0.8);
            //trackBar_MinArea.Maximum = (int)(dat * 0.8);

            //numericUpDown2.Maximum = (int)(dat);
            //trackBar_BolbArea.Maximum = (int)(dat);
            //int len = tool.hArea.TupleLength();
            //tool.hArea = null;
        }
        private void ShowModelGraphics()
        {
            mView.ClearList();
            mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
            if (tool.SingleImg == null)
            {
                return;
            }
            mView.AddIconicVar(tool.SingleImg);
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

        private void reduceRect1Button_Click(object sender, EventArgs e)
        {
            ROIController.SetROIShapeNoOperator(new ROIRectangle2());
        }


        private void AreaJudgmentToolUnit_Load(object sender, EventArgs e)
        {
            if (tool.TrainImage != null)
            {
               tool.SingleImg =   tool.SetSingalImg(tool.TrainImage, tool.Channels);

                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }

            dataGridView_results.CellClick += new DataGridViewCellEventHandler(this.dataGridView_CellClick);

            dataGridView_results.Columns["Num"].HeaderText = "序号";
            dataGridView_results.Columns["Value"].HeaderText = "面积值";
            dataGridView_results.Columns["Min"].HeaderText = "最小值";
            dataGridView_results.Columns["Max"].HeaderText = "最大值";
            dataGridView_results.Columns["Invert"].HeaderText = "取反";
            dataGridView_results.Columns["Name"].HeaderText = "名称";
            dataGridView_results.Columns["IsOK"].HeaderText = "结果";

        }

        private void setParams()
        {
            if (locked || ROIController.ActiveRoiIdx < 0)
            {
                return;
            }

            tool.MinGray = (int)UpDownThresholdMin.Value;
            tool.MaxGray = (int)UpDownThresholdMax.Value;
            tool.MinArea = (int)numericUpDown1.Value;

            tool.OpenCir = (int)OpenCircleValue.Value;
            tool.CloseCir = (int)CloseCircleValue.Value;


            //tool.BlobArea = (int)numericUpDown2.Value;
            //TrackBar_Min.Value = (int)UpDownThresholdMin.Value;
            tool.listBlobParam[ROIController.ActiveRoiIdx].thresmin = (int)UpDownThresholdMin.Value;
            tool.listBlobParam[ROIController.ActiveRoiIdx].thresmax = (int)UpDownThresholdMax.Value;
            tool.listBlobParam[ROIController.ActiveRoiIdx].minarea = (int)numericUpDown1.Value;
            tool.listBlobParam[ROIController.ActiveRoiIdx].opencircle = (int)OpenCircleValue.Value;
            tool.listBlobParam[ROIController.ActiveRoiIdx].closecircle = (int)CloseCircleValue.Value;

            //TestModelButton_Click(null, null);
            if (null != tool.RegionAffine)
            {
                tool.RegionAffine.Dispose();
                tool.RegionAffine = null;
            }
            tool.regionIdx = ROIController.ActiveRoiIdx + 1;

            tool.thresholdImage(tool.TrainImage);
            ShowModelGraphics();

            dataGridView_results.Refresh();
        }

        private void UpDownThresholdMin_ValueChanged(object sender, EventArgs e)
        {
            if (locked || ROIController.ActiveRoiIdx < 0)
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
            tool.BlobArea = (int)numericUpDown2.Value;   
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
            numericUpDown1.Refresh();
        }

        private void trackBar_BolbArea_Scroll(object sender, EventArgs e)
        {
            //numericUpDown2.Value = trackBar_BolbArea.Value;
            numericUpDown2.Refresh();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            tool.IsReverseJudgement = checkBox1.Checked;
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (null!= dataGridView_results.CurrentRow)
            {
                int rowIndex = dataGridView_results.CurrentRow.Index;//行
                int colIndex = dataGridView_results.CurrentCell.ColumnIndex;//列
                ROIController.ActiveRoiIdx = rowIndex;
                if (2 == colIndex)
                {
                    if (tool.listBlobParam[rowIndex].Min <= 0)
                    {
                        tool.listBlobParam[rowIndex].Min = (int)tool.listBlobParam[rowIndex].Value / 2;
                    }
                }
            }

        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (locked) return;

            RadioButton rb = sender as RadioButton;
            switch(rb.Text)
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
                case "R-B":
                    tool.Channels = 7;
                    break;
                case "B-R":
                    tool.Channels = 8;
                    break;
                case "G-R":
                    tool.Channels = 9;
                    break;
            }
           tool.SingleImg =  tool.SetSingalImg(tool.TrainImage,tool.Channels);
            if (tool.SingleImg != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.SingleImg);
                mView.Repaint();
            }
        }

        private void chkUseCon3D_CheckedChanged(object sender, EventArgs e)
        {
            bool theuse = chkUseCon3D.Checked;
            tool.beUseCon3D = theuse;

            if (theuse)
            {
                //tool.SetUseCon3DImage();
            }


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            panel1.Enabled = ROIController.ActiveRoiIdx >= 0 ? true : false;
        }

        private void txt_scale_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double hightail = double.Parse(txt_scale.Text.Trim());
                if (hightail <= 0 )
                {
                    hightail = 1.0;
                }

                tool.PixelScale = hightail;
            }
            catch
            {

            }
        }

        private void ckb_regionclose_CheckedChanged(object sender, EventArgs e)
        {
            bool theuse = ckb_regionclose.Checked;
            tool.beUSEclose = theuse;

            if (theuse)
            {
                //tool.SetUseCon3DImage();
            }
        }

        private void OpenCircleValue_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;
            //TrackBar_Open.Value = (int)OpenCircleValue.Value;
            setParams();
        }

        private void CloseCircleValue_ValueChanged(object sender, EventArgs e)
        {
            if (locked) return;
            //TrackBar_Close.Value = (int)CloseCircleValue.Value;
            setParams();
        }

        private void TrackBar_Open_Scroll(object sender, EventArgs e)
        {
            //OpenCircleValue.Value = TrackBar_Open.Value;
            OpenCircleValue.Refresh();
        }

        private void TrackBar_Close_Scroll(object sender, EventArgs e)
        {
            //CloseCircleValue.Value = TrackBar_Close.Value;
            CloseCircleValue.Refresh();
        }

        private void radioButton10_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            tool.listPosParam.Add(new PositionParam(tool.listPosParam.Count + 1));

        }

        private void circRad_TextChanged(object sender, EventArgs e)
        {
            try
            {
                int cirad = int.Parse(circRad.Text);
                if (cirad < 5)
                {
                    cirad = 5;
                }

                tool.CircRad = cirad;
            }
            catch
            {

            }
        }
    }
}
