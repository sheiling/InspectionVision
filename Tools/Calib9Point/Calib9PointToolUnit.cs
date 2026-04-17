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
using Yoga.Camera;

namespace Yoga.Tools.Calib9Point
{
    public partial class Calib9PointToolUnit : ToolsSettingUnit
    {
        Calib9PointTool tool;

        /// <summary>halcon窗体控制</summary>
        public HWndCtrl mView;
        public Calib9PointToolUnit(Calib9PointTool tool)
        {
            InitializeComponent();
            mView = hWndUnit1.HWndCtrl;
            this.tool = tool;
            base.Init(tool.Name, tool);
            this.dgvRealPos.DataSource = tool.RealPoints;
            this.dgvRealPos.Refresh();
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

        private void button_FindMark_Click(object sender, EventArgs e)
        {
            tool.FitMarkTool.ClearTestData();
            ToolsSettingUnit settingUnit = tool.FitMarkTool.GetSettingUnit(null) as ToolsSettingUnit;

            frmToolSetting toolSetting = new frmToolSetting(settingUnit,null, 1);

            toolSetting.ShowDialog();

        }
        private void btnMatchingSetting_Click(object sender, EventArgs e)
        {
            tool.MatchingTool.ClearTestData();
            ToolsSettingUnit settingUnit = tool.MatchingTool.GetSettingUnit(null) as ToolsSettingUnit;

            frmToolSetting toolSetting = new frmToolSetting(settingUnit, null,1);

            toolSetting.ShowDialog();
        }


        private void btnCalib_Click(object sender, EventArgs e)
        {
            int row = int.Parse(textBox_X.Text);
            int col = int.Parse(textBox_Y.Text);
            int gap_x = int.Parse(textBox_gap_X.Text);
            int gap_y = int.Parse(textBox_gap_Y.Text);

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    CameraManger.CameraDic[1].OneShot(Command.Test);//


                }
            }





            if (tool.DoCalibration(tool.TrainImage,mView))
            {

            }

            return;

           //if (tool.TrainImage == null || tool.TrainImage.IsInitialized() == false)
           // {
           //     MessageBox.Show("未加载标定图像", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
           //     return;
           // }
           // if (tool.DoCalibration())
           // {
           //     DateTime dt = DateTime.Now;
           //     string timeNow = dt.ToString("yyyy/MM/dd HH:mm:ss");
           //     txtResult.Text = string.Format("{0}标定成功,\r\n误差X轴:{1}mm,\r\nY轴: {2}mm", timeNow, tool.ErrRowMax, tool.ErrColMax);
           // }
           // else
           // {
           //     txtResult.Text = "标定失败: " + tool.ExceptionText;
           // }
           // tool.ShowCalibResult(mView);
        }

        private void btnMetrologySetting_Click(object sender, EventArgs e)
        {
            tool.MetrologyTool.ClearTestData();
            tool.MetrologyTool.SetRefSystem(new HTuple(0, 0, 0));
            ToolsSettingUnit settingUnit = tool.MetrologyTool.GetSettingUnit(null) as ToolsSettingUnit;

            frmToolSetting toolSetting = new frmToolSetting(settingUnit, null,1);

            toolSetting.ShowDialog();
        }

        private void dgvRealPos_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            e.Row.HeaderCell.Value = (e.Row.Index + 1).ToString();
        }

        private void btnSaveResult_Click(object sender, EventArgs e)
        {
            DataTable dt = tool.GetResultDT();
            if (dt == null || dt.Rows.Count != 9)
            {
                MessageBox.Show("无标定结果数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (saveResultDialog.ShowDialog() == DialogResult.OK)
            {
                string files = saveResultDialog.FileName;
                try
                {
                    Common.FileAct.CsvFiles.AppendWriteCSV(dt, files);
                }
                catch(Exception ex)
                {
                    Common.Util.writelogsss(ex.Message);
                    MessageBox.Show("数据保存失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }/* if */
        }

        private void TestModelButton_Click(object sender, EventArgs e)
        {

        }


    }
}
