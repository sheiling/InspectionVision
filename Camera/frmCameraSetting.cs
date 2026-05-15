using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using Yoga.Tools;

namespace Yoga.Camera
{
    public partial class frmCameraSetting : Form
    {
        private  CameraBase camera1;

        public List<CameraPram> listCameraPram = new List<CameraPram>();
        //public List<CameraPram> listCameraPram2 = new List<CameraPram>();

        //bool bVsible = false;
        bool settingLocck = false;
        public frmCameraSetting(CameraBase camera, List<CameraPram> listCamera/*, List<CameraPram> listCamera2*/)
        {
            InitializeComponent();
            this.camera1 = camera;
            this.listCameraPram = listCamera;
            //listCameraPram2 = listCamera2;
        }

        private void frmCameraSetting_Load(object sender, EventArgs e)
        {
            settingLocck = true;
            try
            {
                if (null!=camera1)
                {
                    //进度条值放大100倍
                    trackBarShutter.Minimum = (int)(camera1.ShuterMin);
                    trackBarShutter.Maximum = (int)(camera1.ShuterMax);

                    trackBarShutter.TickFrequency = (trackBarShutter.Maximum - trackBarShutter.Minimum) / 10;

                    //设置显示两位有效数字
                    UpDownShutter.DecimalPlaces = 0;
                    UpDownShutter.Increment = 100M;
                    UpDownShutter.Minimum = (int)(camera1.ShuterMin);
                    UpDownShutter.Maximum = (int)(camera1.ShuterMax);
                    UpDownShutter.Value = (decimal)(camera1.ShuterCur);


                    //进度条值与updown相同
                    trackBarGain.Minimum = (int)(camera1.GainMin);
                    trackBarGain.Maximum = (int)(camera1.GainMax);

                    UpDownGain.Minimum = (int)(camera1.GainMin);
                    UpDownGain.Maximum = (int)(camera1.GainMax);
                    UpDownGain.Value = (decimal)(camera1.GainCur);



                    trackBarTriggerDelayAbs.Minimum = (int)camera1.TriggerDelayAbsMin;
                    trackBarTriggerDelayAbs.Maximum = (int)camera1.TriggerDelayAbsMax;
                    trackBarTriggerDelayAbs.TickFrequency = (trackBarTriggerDelayAbs.Maximum - trackBarTriggerDelayAbs.Minimum) / 10;

                    UpDownTriggerDelayAbs.Minimum = (int)camera1.TriggerDelayAbsMin;
                    UpDownTriggerDelayAbs.Maximum = (int)camera1.TriggerDelayAbsMax;
                    UpDownTriggerDelayAbs.Value = (decimal)camera1.TriggerDelayAbs;

                    trackBarLineDebouncerTimeAbs.Minimum = (int)camera1.LineDebouncerTimeAbsMin;
                    trackBarLineDebouncerTimeAbs.Maximum = (int)camera1.LineDebouncerTimeAbsMax;
                    trackBarLineDebouncerTimeAbs.TickFrequency = (trackBarLineDebouncerTimeAbs.Maximum - trackBarLineDebouncerTimeAbs.Minimum) / 10;

                    UpDownLineDebouncerTimeAbs.Minimum = (int)camera1.LineDebouncerTimeAbsMin;
                    UpDownLineDebouncerTimeAbs.Maximum = (int)camera1.LineDebouncerTimeAbsMax;
                    UpDownLineDebouncerTimeAbs.Value = (decimal)camera1.LineDebouncerTimeAbs;

                    trackBarOutLineTime.Maximum = 10000;
                    trackBarOutLineTime.Minimum = 0;
                    trackBarOutLineTime.TickFrequency = (trackBarOutLineTime.Maximum - trackBarOutLineTime.Minimum) / 10;


                    UpDownOutLineTime.Maximum = 10000;
                    UpDownOutLineTime.Minimum = 0;
                    UpDownOutLineTime.Value = (decimal)camera1.OutLineTime;

                    ImageAngleComboBox.DataSource = System.Enum.GetNames(typeof(ImageAngle));
                    ImageAngleComboBox.SelectedIndex = this.ImageAngleComboBox.FindString(camera1.ImageAngle.ToString());
                    chkUseCamera.Checked = camera1.UseFlag;

                    comboBox1_Grab_Select.Items.Add("拍照位置1");
                    comboBox1_Grab_Select.Items.Add("拍照位置2");
                    comboBox1_Grab_Select.Items.Add("拍照位置3");
                    comboBox1_Grab_Select.Items.Add("拍照位置4");
                    comboBox1_Grab_Select.Items.Add("拍照位置5");
                    comboBox1_Grab_Select.Items.Add("拍照位置6");

                    if (listCameraPram.Count != comboBox1_Grab_Select.Items.Count)
                    {
                        listCameraPram.Clear();
                        for (int i = 0; i < comboBox1_Grab_Select.Items.Count; i++)
                        {
                            listCameraPram.Add(new CameraPram());
                        }
                    }
                    comboBox1_Grab_Select.SelectedIndex = 0;
                    settingLocck = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("相机参数设置异常:" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                settingLocck = false;

            }
        }

        private void trackBarShutter_Scroll(object sender, EventArgs e)
        {
            //获取值
            UpDownShutter.Value = trackBarShutter.Value;
            UpDownShutter.Refresh();
        }

        private void trackBarGain_Scroll(object sender, EventArgs e)
        {
            UpDownGain.Value = trackBarGain.Value;
            UpDownGain.Refresh();
        }
        private void trackBarTriggerDelayAbs_Scroll(object sender, EventArgs e)
        {
            UpDownTriggerDelayAbs.Value = trackBarTriggerDelayAbs.Value;
            UpDownTriggerDelayAbs.Refresh();
        }

        private void trackBarLineDebouncerTimeAbs_Scroll(object sender, EventArgs e)
        {
            UpDownLineDebouncerTimeAbs.Value = trackBarLineDebouncerTimeAbs.Value;
            UpDownLineDebouncerTimeAbs.Refresh();
        }

        private void trackBarOutLineTime_Scroll(object sender, EventArgs e)
        {
            UpDownOutLineTime.Value = trackBarOutLineTime.Value;
            UpDownOutLineTime.Refresh();
        }


        private void SetCameraParam(CameraPram  param)
        {
            //camera1.ShuterCur = param.Shutter;
            //camera1.GainCur = param.Gain;
            //camera1.TriggerDelayAbs = param.TriggerDelayAbs;
            //camera1.LineDebouncerTimeAbs = param.LineDebouncerTimeAbs;
            //camera1.OutLineTime = param.OutLineTime;

            UpDownShutter.Value =(int) param.Shutter;
            UpDownGain.Value = (int)param.Gain;

            trackBarTriggerDelayAbs.Value = (int)param.TriggerDelayAbs;
            trackBarLineDebouncerTimeAbs.Value = (int)param.LineDebouncerTimeAbs;
            trackBarOutLineTime.Value = (int)param.OutLineTime;
            UpDownShutter.Refresh();
            UpDownGain.Refresh();
        }

        private void UpDownShutter_ValueChanged(object sender, EventArgs e)
        {
            trackBarShutter.Value = (int)(UpDownShutter.Value);
            if (settingLocck)
            {
                return;
            }

            camera1.ShuterCur = (long)UpDownShutter.Value;
            //Debug.WriteLine(string.Format( "调整曝光值记录中 结果值{0}", camera1.ShuterCur));
        }

        private void UpDownGain_ValueChanged(object sender, EventArgs e)
        {
            trackBarGain.Value = (int)UpDownGain.Value;
            if (settingLocck)
            {
                return;
            }
            camera1.GainCur = (double)UpDownGain.Value;
            Debug.WriteLine("调整增益中");
        }
        private void UpDownTriggerDelayAbs_ValueChanged(object sender, EventArgs e)
        {
            trackBarTriggerDelayAbs.Value = (int)UpDownTriggerDelayAbs.Value;
            if (settingLocck)
            {
                return;
            }
            camera1.TriggerDelayAbs = (double)UpDownTriggerDelayAbs.Value;

        }

        private void UpDownLineDebouncerTimeAbs_ValueChanged(object sender, EventArgs e)
        {
            trackBarLineDebouncerTimeAbs.Value = (int)UpDownLineDebouncerTimeAbs.Value;
            if (settingLocck)
            {
                return;
            }
            camera1.LineDebouncerTimeAbs = (double)UpDownLineDebouncerTimeAbs.Value;
        }

        private void UpDownOutLineTime_ValueChanged(object sender, EventArgs e)
        {
            trackBarOutLineTime.Value = (int)UpDownOutLineTime.Value;
            if (settingLocck)
            {
                return;
            }
            camera1.OutLineTime = (double)UpDownOutLineTime.Value;
        }
        private void btnResetShutter_Click(object sender, EventArgs e)
        {
            UpDownShutter.Value = (decimal)(camera1.ShotInitValue);
            UpDownShutter.Refresh();
        }

        private void btnResetGain_Click(object sender, EventArgs e)
        {
            UpDownGain.Value = (decimal)camera1.GainInitValue;
            UpDownGain.Refresh();
        }



        private void btnResetTriggerDelayAbs_Click(object sender, EventArgs e)
        {
            UpDownTriggerDelayAbs.Value = (decimal)camera1.TriggerDelayAbsInit;
            UpDownTriggerDelayAbs.Refresh();
        }

        private void btnResetLineDebouncerTimeAbs_Click(object sender, EventArgs e)
        {
            UpDownLineDebouncerTimeAbs.Value = (decimal)camera1.LineDebouncerTimeAbsInit;
            UpDownLineDebouncerTimeAbs.Refresh();
        }

        private void btnResetOutLineTime_Click(object sender, EventArgs e)
        {
            UpDownOutLineTime.Value = 1000;
            UpDownOutLineTime.Refresh();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //if (radioButtonLeft.Checked || !bVsible)
            {
                if (listCameraPram.Count >= comboBox1_Grab_Select.Items.Count)
                {
                    listCameraPram[comboBox1_Grab_Select.SelectedIndex].Shutter = camera1.ShuterCur;
                    listCameraPram[comboBox1_Grab_Select.SelectedIndex].Gain = camera1.GainCur;
                    listCameraPram[comboBox1_Grab_Select.SelectedIndex].LineDebouncerTimeAbs = camera1.LineDebouncerTimeAbs;
                    listCameraPram[comboBox1_Grab_Select.SelectedIndex].TriggerDelayAbs = camera1.TriggerDelayAbs;
                    listCameraPram[comboBox1_Grab_Select.SelectedIndex].OutLineTime = camera1.OutLineTime;
                    listCameraPram[comboBox1_Grab_Select.SelectedIndex].ImageAngle = camera1.ImageAngle;

                }
            }
           //if(radioButtonRight.Checked)
           // {
                //listCameraPram2[comboBox1_Grab_Select.SelectedIndex].Shutter = camera1.ShuterCur;
                //listCameraPram2[comboBox1_Grab_Select.SelectedIndex].Gain = camera1.GainCur;
                //listCameraPram2[comboBox1_Grab_Select.SelectedIndex].LineDebouncerTimeAbs = camera1.LineDebouncerTimeAbs;
                //listCameraPram2[comboBox1_Grab_Select.SelectedIndex].TriggerDelayAbs = camera1.TriggerDelayAbs;
                //listCameraPram2[comboBox1_Grab_Select.SelectedIndex].OutLineTime = camera1.OutLineTime;
            //}
            //this.DialogResult = DialogResult.OK;
        }

        private void btnTestOut_Click(object sender, EventArgs e)
        {
            camera1.Output();
        }

        private void ImageAngleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (settingLocck)
            {
                return;
            }
            camera1.ImageAngle = (ImageAngle)Enum.Parse(typeof(ImageAngle),
                    ImageAngleComboBox.SelectedItem.ToString(), false);
        }

        private void chkUseCamera_CheckedChanged(object sender, EventArgs e)
        {
            if (settingLocck)
            {
                return;
            }

            camera1.UseFlag = chkUseCamera.Checked;
        }

        private void comboBox1_Grab_Select_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (settingLocck)
            {
                return;
            }
            camera1.GrabFromFlag = comboBox1_Grab_Select.SelectedItem.ToString();
            //if(!bVsible || radioButtonLeft.Checked)
                SetCameraParam(listCameraPram[comboBox1_Grab_Select.SelectedIndex]);
            //else
            //    SetCameraParam(listCameraPram2[comboBox1_Grab_Select.SelectedIndex]);
        }

        private void frmCameraSetting_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.DialogResult = DialogResult.OK;

        }

        private void radioButtonLeft_CheckedChanged(object sender, EventArgs e)
        {
            if (settingLocck)
            {
                return;
            }
            camera1.GrabFromFlag = comboBox1_Grab_Select.SelectedItem.ToString();
            //if (!bVsible || radioButtonLeft.Checked)
                SetCameraParam(listCameraPram[comboBox1_Grab_Select.SelectedIndex]);
            //else
            //    SetCameraParam(listCameraPram2[comboBox1_Grab_Select.SelectedIndex]);

        }
    }
}
