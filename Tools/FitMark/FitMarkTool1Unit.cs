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
using Yoga.Tools.Metrology;


namespace Yoga.Tools.FitMark
{
    public partial class FitMarkTool1Unit : ToolsSettingUnit
    {

        public bool locked = false;
        private FitMarkTool tool;
        /// <summary>halcon窗体控制</summary>
        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
		public ROIController ROIController;
        public HImage hCopyTrainImage;

        public FitMarkTool1Unit(FitMarkTool tool)
        {
            InitializeComponent();
            mView = hWndUnit1.HWndCtrl;
            this.tool = tool;

            ROIController = new ROIController();
            mView.useROIController(ROIController);

            //roiActUnit1.RoiController = ROIController;
            mView.NotifyIconEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            ROIController.ROINotifyEvent += new EventHandler<ViewEventArgs>(UpdateViewData);

            locked = true;
            mView.useROIController(ROIController);

            ROIController.SetROISign(ROIOperation.Positive);

            Init();
            base.Init(tool.Name, tool);
            locked = false;
            //mat2DMangerUnit1.Init(tool.Mat2DManger);

            tool.Mat2DManger.SelectMatchingToolObserver = new SelectMatchingToolDelegate(On_SelectMatchingTool);

        }


        private void FitMarkTool1Unit_Load(object sender, EventArgs e)
        {

            //if(tool.bUseMapImage && tool.TrainMapedImage != null)
            //{
            //    mView.ClearList();
            //    mView.AddIconicVar(tool.TrainMapedImage);
            //    mView.Repaint();
            //}

             if (tool.TrainImage != null)
            {
                mView.ClearList();
                mView.AddIconicVar(tool.TrainImage);
                mView.Repaint();
            }
            //if(tool.TrainImage !=null)
            //{
            //    hCopyTrainImage = tool.TrainImage.CopyImage();
            //}
            checkBox_Use_Calib.Checked = tool.IsUseCalib;
            calibFrom.Visible = tool.IsUseCalib;



            if (FitMarkTool.FIT_LINE ==  tool.FitMarkType)
            {
                checkBox1.Visible = true;
                checkBox1.Checked = tool.IsGetLineIntersection;
                comboBox_lines.Visible = tool.IsGetLineIntersection;
            }

            checkBox_fitMidPnt.Checked = tool.IsFitMidPnt;
            foreach (var item in ToolsFactory.ToolsDic[tool.SettingIndex])
            {
                if (item is FitMarkTool)
                {
                    if (item.Name != tool.Name)
                        comboBox_fit_mid_point.Items.Add(item.Name);

                    FitMarkTool fit = item as FitMarkTool;
                    if (FitMarkTool.FIT_LINE == fit.FitMarkType)//
                    {
                        if(item.Name!= tool.Name)
                            comboBox_lines.Items.Add(item.Name);
                    }

                    if (tool.IsFitMidPnt && tool.FitMidPointFrom == item.Name)
                    {
                        int idx = comboBox_fit_mid_point.Items.IndexOf(item.Name);
                        comboBox_fit_mid_point.SelectedIndex = idx;
                    }
                }

            }
            if (tool.IsGetLineIntersection)
            {
                comboBox_lines.SelectedIndex = comboBox_lines.Items.IndexOf(tool.lineFrom);
            }

            ReadCalibFile();
            for (int i = 0; i < ListCalibTupFile.Count; i++)
            {
                calibFrom.Items.Add(ListCalibTupFile[i]);
                if (tool.calibFrom == ListCalibTupFile[i])
                {
                    calibFrom.SelectedIndex = i;
                }
            }

            comboBox1_Grab_Select.Items.Add("拍照位置1");
            comboBox1_Grab_Select.Items.Add("拍照位置2");
            comboBox1_Grab_Select.Items.Add("拍照位置3");
            comboBox1_Grab_Select.Items.Add("拍照位置4");
            comboBox1_Grab_Select.Items.Add("拍照位置5");
            //comboBox1_Grab_Select.Items.Add("膜2");
            //comboBox1_Grab_Select.Items.Add("玻璃3");
            //comboBox1_Grab_Select.Items.Add("膜3");
            //comboBox1_Grab_Select.Items.Add("玻璃4");
            //comboBox1_Grab_Select.Items.Add("膜4");


            int nitem =  comboBox1_Grab_Select.Items.IndexOf(tool.grabImgSelectFrom);
            // List<string> listitems = comboBox1_Grab_Select.Items;

            comboBox1_Grab_Select.SelectedIndex= nitem;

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
        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_testImage_Click(object sender, EventArgs e)
        {
            if (null != tool.TrainImage)
            {
                tool.Run(tool.TrainImage);
            }

            //if (tool.IsOutputToolPos)
            {
                if (null == tool.markPos)
                {
                    tool.markPos = new tagPos2();
                }
                tool.markPos.X = tool.matchRow.D;
                tool.markPos.Y = tool.matchCol.D;
                tool.markPos.R = tool.matchPhi.D;
            }

            string sresult = "X:" + tool.matchRow.D.ToString("f2") + "\r\n" + "Y:" + tool.matchCol.D.ToString("f2")+"\r\n"+ "θ:"+ tool.matchPhi.D.ToString("f2");
            txtResult.Text = sresult;


            ShowModelGraphics();

        }

        private void Init()
        {
            if (tool.ROIList != null)
            {
                ROIController.ROIList = tool.ROIList;
            }


            mView.ChangeGraphicSettings(GraphicsContext.GC_DRAWMODE, "margin");
            //mat2DMangerUnit1.Init(tool.Mat2DManger);


     
            MinEdgAmplUpDown.Value = (decimal)tool.Param.Sigma.D;
            SmoothingUpDown.Value = (decimal)tool.Param.Threshold.D;
            MeasureLength1UpDown.Value = (decimal)tool.Param.Length1.D;
            MeasureLength2UpDown.Value = (decimal)tool.Param.Length2.D;
            numMeasuresUpDown.Value = (decimal)tool.Param.NumMeasures;
            //numMinAreaUpDown1.Value = (decimal)tool.MinArea;
            switch (tool.Param.Transition)
            {
                case MetrologyParam.TRANSITION_UNIFORM:
                    TransitionComboBox.SelectedIndex = 0;
                    break;
                case MetrologyParam.TRANSITION_NEGATIVE:
                    TransitionComboBox.SelectedIndex = 1;
                    break;
                case MetrologyParam.TRANSITION_POSTTIVE:
                    TransitionComboBox.SelectedIndex = 2;
                    break;
                default:
                    break;
            }

            switch (tool.Param.MeasureSelect)
            {
                case MetrologyParam.SELECT_ALL:
                    cbMeasureSelect.SelectedIndex = 0;
                    break;
                case MetrologyParam.SELECT_FIRST:
                    cbMeasureSelect.SelectedIndex = 1;
                    break;
                case MetrologyParam.SELECT_LAST:
                    cbMeasureSelect.SelectedIndex = 2;
                    break;
                default:
                    break;
            }

            comboBox_fit_corner_type.Visible = false;
            switch (tool.FitMarkType)
            {
                //case FitMarkTool.FIT_SHAPE:
                //    FitMarkType.SelectedIndex = 0;
                //    break;

                case FitMarkTool.FIT_CORNER_POINT:
                    FitMarkType.SelectedIndex = 0;
                    comboBox_fit_corner_type.Visible = true;
                    break;
                case FitMarkTool.FIT_CIRCLE:
                    FitMarkType.SelectedIndex = 1;
                    break;
                case FitMarkTool.FIT_LINE:
                    FitMarkType.SelectedIndex = 2;
                    break;
            }

            switch (tool.FitCornerType)
            {
                case FitMarkTool.FIT_LEFT_UP:
                    comboBox_fit_corner_type.SelectedIndex = 0;
                    break;
                case FitMarkTool.FIT_RIGHT_UP:
                    comboBox_fit_corner_type.SelectedIndex = 1;
                    break;
                case FitMarkTool.FIT_LEFT_DOWN:
                    comboBox_fit_corner_type.SelectedIndex = 2;
                    break;
                case FitMarkTool.FIT_RIGHT_DOWN:
                    comboBox_fit_corner_type.SelectedIndex = 3;
                    break;
            }


            switch (tool.Polarity)
            {
                case "dark_on_light":
                    // radioButtonWhite.Checked = false;
                    radioButtonBlack.Checked = true;
                    break;
                case "light_on_dark":
                    radioButtonWhite.Checked = true;
                    // radioButtonBlack.Checked = false;
                    break;
                default:
                    break;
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

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
        private void reduceRect1Button_Click(object sender, EventArgs e)
        {
            ROIController.SetROIShapeNoOperator(new ROIRectangle2());
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ROIController.SetROIShape(new ROILine());
        }


        private void RectangleButton_Click(object sender, EventArgs e)
        {
            ROIController.SetROIShape(new ROIRectangle1());

        }

        private void CircArcButton_Click(object sender, EventArgs e)
        {
            ROIController.SetROIShape(new ROICircle());
        }

        private void button_Circle_arc_Click(object sender, EventArgs e)
        {
            ROIController.SetROIShape(new ROICircularArc());
        }

        private void reduceRect1Button_Click_1(object sender, EventArgs e)
        {
            ROIController.SetROIShapeNoOperator(new ROIRectangle2());
        }

        private void DeleteActRoiButton_Click(object sender, EventArgs e)
        {
            ROIController.RemoveActive();

        }

        private void ResetROIButton_Click(object sender, EventArgs e)
        {
            ROIController.Reset();
            tool.SearchRegion = null;
        }

        private void loadTestImgButton_Click(object sender, EventArgs e)
        {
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

        private void ShowModelGraphics()
        {
            mView.ClearList();
            mView.ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
            if (tool.TrainImage == null)
            {
                return;
            }
            mView.AddIconicVar(tool.TrainImage);
            mView.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
            mView.ChangeGraphicSettings(GraphicsContext.GC_LINEWIDTH, 1);

            if ((null != tool.ho_regions1) && tool.ho_regions1.IsInitialized()) mView.AddIconicVar(tool.ho_regions1);
            if ((null != tool.ho_regions2) && tool.ho_regions2.IsInitialized()) mView.AddIconicVar(tool.ho_regions2);

            Tool.RuningFinish = true;
            tool.ShowResult(mView);
            mView.Repaint();
        }

        private void TestModelButton_Click(object sender, EventArgs e)
        {
            //txtResult.Text = "";
            //tool.Run(tool.TrainImage);

            //string resultMessage = string.Format("查找结果\r\n编码格式: {0}\r\n找到文字{1}\r\n结果字符串: {2}",
            //    tool.CodeType, tool.BarCodeMessage, tool.Result);

            //ShowModelGraphics();
            //if (tool.Result != null && tool.Result != "")
            //{
            //    tool.Target = tool.Result;
            //}
            //txtResult.Text = resultMessage;
        }


        private void UpDownStartIndex_ValueChanged(object sender, EventArgs e)
        {
            //tool.StartIndex = (int)UpDownStartIndex.Value;
        }

        private void UpDownLength_ValueChanged(object sender, EventArgs e)
        {
            //tool.Length = (int)UpDownLength.Value;
        }

        private void button3_Del_ALL_Click(object sender, EventArgs e)
        {
            ROIController.Reset();
            tool.SearchRegion = null;
        }

        private void checkNum_ValueChanged(object sender, EventArgs e)
        {
            //int val = (int)checkNum.Value;
            if (locked == false)
            {
                //tool.SetNumInstances(val);
            }
        }


        private void MinEdgAmplUpDown_ValueChanged_1(object sender, EventArgs e)
        {
            double val = (double)MinEdgAmplUpDown.Value;
            if (locked == false)
            {
                tool.SetSigma(val);
            }
        }

        private void SmoothingUpDown_ValueChanged_1(object sender, EventArgs e)
        {
            int val = (int)SmoothingUpDown.Value;
            if (locked == false)
            {
                tool.SetMinEdgeAmpl(val);
            }
        }

        private void MeasureLength1UpDown_ValueChanged_1(object sender, EventArgs e)
        {
            int val = (int)MeasureLength1UpDown.Value;
            if (locked == false)
            {
                tool.SetMeasureLength1(val);
            }

        }

        private void MeasureLength2UpDown_ValueChanged_1(object sender, EventArgs e)
        {
            int val = (int)MeasureLength2UpDown.Value;
            if (locked == false)
            {
                tool.SetMeasureLength2(val);
            }
        }

        private void numMeasuresUpDown_ValueChanged_1(object sender, EventArgs e)
        {
            int val = (int)numMeasuresUpDown.Value;
            if (locked == false)
            {
                tool.SetNumMeasures(val);
            }
        }

        private void numMinAreaUpDown1_ValueChanged(object sender, EventArgs e)
        {
            //if (locked == false)
            //{
            //    tool.MinArea = (int)numMinAreaUpDown1.Value;
            //}

        }


        private void TransitionComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (locked == false)
            {
                switch (TransitionComboBox.SelectedIndex)
                {
                    case 0:
                        tool.SetTransition(MetrologyParam.TRANSITION_UNIFORM);
                        break;
                    case 1:
                        tool.SetTransition(MetrologyParam.TRANSITION_NEGATIVE);
                        break;
                    case 2:
                        tool.SetTransition(MetrologyParam.TRANSITION_POSTTIVE);
                        break;

                }
            }
        }

        private void cbMeasureSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (locked == false)
            {
                switch (cbMeasureSelect.SelectedIndex)
                {
                    case 0:
                        tool.SetMeasureSelect(MetrologyParam.SELECT_ALL);
                        break;
                    case 1:
                        tool.SetMeasureSelect(MetrologyParam.SELECT_FIRST);
                        break;
                    case 2:
                        tool.SetMeasureSelect(MetrologyParam.SELECT_LAST);
                        break;
                }
            }
        }

        //
        private void FitMarkType_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox_fit_corner_type.Visible = false;
            // comboBox_lines.Visible = false;

            if (locked == false)
            {
                switch (FitMarkType.SelectedIndex)
                {
                    //case 0:
                    //    tool.FitMarkType = FitMarkTool.FIT_SHAPE;
                    //    break;
                    case 0:
                        tool.FitMarkType = FitMarkTool.FIT_CORNER_POINT;
                        comboBox_fit_corner_type.Visible = true;
                        break;
                    case 1:
                        tool.FitMarkType = FitMarkTool.FIT_CIRCLE;

                        break;
                    case 2:
                        tool.FitMarkType = FitMarkTool.FIT_LINE;
                        comboBox_lines.Visible = true;

                        break;
                }
            }
        }

        //
        private void comboBox_fit_corner_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (locked == false)
            {
                switch (comboBox_fit_corner_type.SelectedIndex)
                {
                    case 0:
                        tool.FitCornerType = FitMarkTool.FIT_LEFT_UP;
                        break;
                    case 1:
                        tool.FitCornerType = FitMarkTool.FIT_RIGHT_UP;

                        break;
                    case 2:
                        tool.FitCornerType = FitMarkTool.FIT_LEFT_DOWN;

                        break;
                    case 3:
                        tool.FitCornerType = FitMarkTool.FIT_RIGHT_DOWN;

                        break;
                }
            }
        }

        //标定来源
        private void calibFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (locked == false)
            {
                string file = Environment.CurrentDirectory + "\\" + ListCalibTupFile[calibFrom.SelectedIndex];

                tool.calibFrom = ListCalibTupFile[calibFrom.SelectedIndex];

                string filePath = file + ".tup";
                HTuple hTup;
                HOperatorSet.ReadTuple(filePath, out hTup);
                tool.SetHomMat2D(hTup);

                filePath = file + "World2Image.tup";
                HOperatorSet.ReadTuple(filePath, out hTup);
                tool.SetHomMatWord2Image2D(hTup);

            }
        }

        //mark基准位置
        private void combox_mark_base_pos_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (locked == false)
            //{
            //    tool.markFrom = combox_mark_base_pos.SelectedItem.ToString();
            //}
        }

        private void comboBox1_Grab_Select_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (locked == false)
            {
                tool.grabImgSelectFrom = comboBox1_Grab_Select.SelectedItem.ToString();
                tool.Name = tool.grabImgSelectFrom;
            }
        }

        private void comboBox_lines_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (locked == false)
            {
                //tool.IsGetLineIntersection = 
                tool.lineFrom = comboBox_lines.SelectedItem.ToString();

            }

        }


        //两圆定位 圆来源
        private void comboBox_CircleFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (locked == false)
            {
                //tool.circleFrom = comboBox_CircleFrom.SelectedItem.ToString();
            }
        }

        private void radioButtonWhite_CheckedChanged(object sender, EventArgs e)
        {
            if (locked)
            {
                return;
            }
            if (radioButtonWhite.Checked)
            {
                tool.Polarity = "light_on_dark";
            }
            else
            {
                tool.Polarity = "dark_on_light";
            }
        }

        private void radioButton_staleft_MouseDown(object sender, MouseEventArgs e)
        {
            //radioButton_staleft.Checked = !radioButton_staleft.Checked;
            //radioButton_staright.Checked = !radioButton_staleft.Checked;
        }

        private void radioButton_staleft_CheckedChanged(object sender, EventArgs e)
        {
            if (locked)
            {
                return;
            }

            //if(radioButton_staleft.Checked)
            //{
            //    tool.toolJobSta = JobStation.左工位;
            //}
            //else
            //{
            //    tool.toolJobSta = JobStation.右工位;
            //}
        }

        public override void ShowTranResult()
        {

        }
        private void btnLoadImg_Click(object sender, EventArgs e)
        {
            string file;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                file = openFileDialog1.FileName;
                tool.TrainImage = new HImage(file);
                if (tool.TrainImage != null)
                {
                    mView.ClearList();
                    mView.AddIconicVar(tool.TrainImage);
                    mView.Repaint();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }



        private void checkbox_mapimage_CheckedChanged(object sender, EventArgs e)
        {
            tool.bUseMapImage = checkbox_mapimage.Checked;

        }

        private void checkBox_Use_Calib_CheckedChanged(object sender, EventArgs e)
        {
            tool.IsUseCalib = checkBox_Use_Calib.Checked;
            calibFrom.Visible = tool.IsUseCalib;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            tool.IsGetLineIntersection = checkBox1.Checked;
            comboBox_lines.Visible = tool.IsGetLineIntersection;
        }

        private void radioButton_staleft_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void comboBox_InputImage_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void comboBox_fit_mid_point_SelectedIndexChanged(object sender, EventArgs e)
        {
            tool.FitMidPointFrom = comboBox_fit_mid_point.SelectedItem.ToString();

        }

        private void checkBox_fitMidPnt_CheckedChanged(object sender, EventArgs e)
        {
            tool.IsFitMidPnt = checkBox_fitMidPnt.Checked;
        }
    }
}
