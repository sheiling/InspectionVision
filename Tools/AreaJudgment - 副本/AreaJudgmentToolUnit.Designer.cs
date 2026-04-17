namespace Yoga.Tools.AreaJudgment
{
    partial class AreaJudgmentToolUnit
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.hWndUnit1 = new Yoga.ImageControl.HWndUnit();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageCreateModel = new System.Windows.Forms.TabPage();
            this.groupBoxCreateModel = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnLoadImg = new System.Windows.Forms.Button();
            this.TestModelButton = new System.Windows.Forms.Button();
            this.groupBoxCreateROI = new System.Windows.Forms.GroupBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.trackBar_BolbArea = new System.Windows.Forms.TrackBar();
            this.label4 = new System.Windows.Forms.Label();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.trackBar_MinArea = new System.Windows.Forms.TrackBar();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.TrackBar_Max = new System.Windows.Forms.TrackBar();
            this.TrackBar_Min = new System.Windows.Forms.TrackBar();
            this.mat2DMangerUnit1 = new Yoga.Tools.Mat2DMangerUnit();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.UpDownThresholdMax = new System.Windows.Forms.NumericUpDown();
            this.UpDownThresholdMin = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton7 = new System.Windows.Forms.RadioButton();
            this.radioButton6 = new System.Windows.Forms.RadioButton();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.reduceRect1Button = new System.Windows.Forms.Button();
            this.openFileDialog2 = new System.Windows.Forms.OpenFileDialog();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.roiActUnit1 = new Yoga.ImageControl.ROIActUnit();
            this.tabControl.SuspendLayout();
            this.tabPageCreateModel.SuspendLayout();
            this.groupBoxCreateModel.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBoxCreateROI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_BolbArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_MinArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrackBar_Max)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrackBar_Min)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMin)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // hWndUnit1
            // 
            this.hWndUnit1.BackColor = System.Drawing.SystemColors.Control;
            this.hWndUnit1.CameraMessage = null;
            this.hWndUnit1.Location = new System.Drawing.Point(3, 25);
            this.hWndUnit1.Name = "hWndUnit1";
            this.hWndUnit1.Size = new System.Drawing.Size(518, 367);
            this.hWndUnit1.TabIndex = 4;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageCreateModel);
            this.tabControl.Location = new System.Drawing.Point(520, 26);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(337, 548);
            this.tabControl.TabIndex = 77;
            // 
            // tabPageCreateModel
            // 
            this.tabPageCreateModel.Controls.Add(this.groupBoxCreateModel);
            this.tabPageCreateModel.Location = new System.Drawing.Point(4, 22);
            this.tabPageCreateModel.Name = "tabPageCreateModel";
            this.tabPageCreateModel.Size = new System.Drawing.Size(329, 522);
            this.tabPageCreateModel.TabIndex = 0;
            this.tabPageCreateModel.Text = "  创建模型";
            // 
            // groupBoxCreateModel
            // 
            this.groupBoxCreateModel.Controls.Add(this.groupBox3);
            this.groupBoxCreateModel.Controls.Add(this.groupBoxCreateROI);
            this.groupBoxCreateModel.Location = new System.Drawing.Point(2, -1);
            this.groupBoxCreateModel.Name = "groupBoxCreateModel";
            this.groupBoxCreateModel.Size = new System.Drawing.Size(315, 457);
            this.groupBoxCreateModel.TabIndex = 55;
            this.groupBoxCreateModel.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnLoadImg);
            this.groupBox3.Controls.Add(this.TestModelButton);
            this.groupBox3.Location = new System.Drawing.Point(3, 346);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(231, 106);
            this.groupBox3.TabIndex = 78;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "图像";
            // 
            // btnLoadImg
            // 
            this.btnLoadImg.Location = new System.Drawing.Point(8, 20);
            this.btnLoadImg.Name = "btnLoadImg";
            this.btnLoadImg.Size = new System.Drawing.Size(135, 28);
            this.btnLoadImg.TabIndex = 4;
            this.btnLoadImg.Text = "加载图像...";
            this.btnLoadImg.Click += new System.EventHandler(this.btnLoadImg_Click);
            // 
            // TestModelButton
            // 
            this.TestModelButton.Location = new System.Drawing.Point(8, 61);
            this.TestModelButton.Name = "TestModelButton";
            this.TestModelButton.Size = new System.Drawing.Size(135, 30);
            this.TestModelButton.TabIndex = 73;
            this.TestModelButton.Text = "测试图像";
            this.TestModelButton.Click += new System.EventHandler(this.TestModelButton_Click);
            // 
            // groupBoxCreateROI
            // 
            this.groupBoxCreateROI.Controls.Add(this.checkBox1);
            this.groupBoxCreateROI.Controls.Add(this.trackBar_BolbArea);
            this.groupBoxCreateROI.Controls.Add(this.label4);
            this.groupBoxCreateROI.Controls.Add(this.numericUpDown2);
            this.groupBoxCreateROI.Controls.Add(this.trackBar_MinArea);
            this.groupBoxCreateROI.Controls.Add(this.label3);
            this.groupBoxCreateROI.Controls.Add(this.numericUpDown1);
            this.groupBoxCreateROI.Controls.Add(this.TrackBar_Max);
            this.groupBoxCreateROI.Controls.Add(this.TrackBar_Min);
            this.groupBoxCreateROI.Controls.Add(this.mat2DMangerUnit1);
            this.groupBoxCreateROI.Controls.Add(this.label2);
            this.groupBoxCreateROI.Controls.Add(this.label1);
            this.groupBoxCreateROI.Controls.Add(this.UpDownThresholdMax);
            this.groupBoxCreateROI.Controls.Add(this.UpDownThresholdMin);
            this.groupBoxCreateROI.Controls.Add(this.groupBox1);
            this.groupBoxCreateROI.Location = new System.Drawing.Point(3, 4);
            this.groupBoxCreateROI.Name = "groupBoxCreateROI";
            this.groupBoxCreateROI.Size = new System.Drawing.Size(308, 340);
            this.groupBoxCreateROI.TabIndex = 77;
            this.groupBoxCreateROI.TabStop = false;
            this.groupBoxCreateROI.Text = "参数设置";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(5, 297);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(72, 16);
            this.checkBox1.TabIndex = 49;
            this.checkBox1.Text = "反向判断";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // trackBar_BolbArea
            // 
            this.trackBar_BolbArea.Location = new System.Drawing.Point(115, 262);
            this.trackBar_BolbArea.Maximum = 100000;
            this.trackBar_BolbArea.Name = "trackBar_BolbArea";
            this.trackBar_BolbArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.trackBar_BolbArea.Size = new System.Drawing.Size(185, 45);
            this.trackBar_BolbArea.TabIndex = 48;
            this.trackBar_BolbArea.TickFrequency = 15;
            this.trackBar_BolbArea.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_BolbArea.Value = 30;
            this.trackBar_BolbArea.Visible = false;
            this.trackBar_BolbArea.Scroll += new System.EventHandler(this.trackBar_BolbArea_Scroll);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(2, 264);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 12);
            this.label4.TabIndex = 47;
            this.label4.Tag = "";
            this.label4.Text = "斑点面积";
            this.label4.Visible = false;
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(55, 262);
            this.numericUpDown2.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(61, 21);
            this.numericUpDown2.TabIndex = 46;
            this.numericUpDown2.Visible = false;
            this.numericUpDown2.ValueChanged += new System.EventHandler(this.numericUpDown2_ValueChanged);
            // 
            // trackBar_MinArea
            // 
            this.trackBar_MinArea.Location = new System.Drawing.Point(116, 218);
            this.trackBar_MinArea.Maximum = 100000;
            this.trackBar_MinArea.Name = "trackBar_MinArea";
            this.trackBar_MinArea.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.trackBar_MinArea.Size = new System.Drawing.Size(185, 45);
            this.trackBar_MinArea.TabIndex = 45;
            this.trackBar_MinArea.TickFrequency = 15;
            this.trackBar_MinArea.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_MinArea.Value = 30;
            this.trackBar_MinArea.Scroll += new System.EventHandler(this.trackBar_MinArea_Scroll);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(2, 220);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 44;
            this.label3.Tag = "";
            this.label3.Text = "最小面积";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(55, 218);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(61, 21);
            this.numericUpDown1.TabIndex = 43;
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // TrackBar_Max
            // 
            this.TrackBar_Max.Location = new System.Drawing.Point(116, 183);
            this.TrackBar_Max.Maximum = 255;
            this.TrackBar_Max.Name = "TrackBar_Max";
            this.TrackBar_Max.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TrackBar_Max.Size = new System.Drawing.Size(185, 45);
            this.TrackBar_Max.TabIndex = 42;
            this.TrackBar_Max.TickFrequency = 15;
            this.TrackBar_Max.TickStyle = System.Windows.Forms.TickStyle.None;
            this.TrackBar_Max.Value = 30;
            this.TrackBar_Max.Scroll += new System.EventHandler(this.TrackBar_Max_Scroll);
            // 
            // TrackBar_Min
            // 
            this.TrackBar_Min.Location = new System.Drawing.Point(115, 141);
            this.TrackBar_Min.Maximum = 255;
            this.TrackBar_Min.Name = "TrackBar_Min";
            this.TrackBar_Min.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TrackBar_Min.Size = new System.Drawing.Size(185, 45);
            this.TrackBar_Min.TabIndex = 41;
            this.TrackBar_Min.TickFrequency = 15;
            this.TrackBar_Min.TickStyle = System.Windows.Forms.TickStyle.None;
            this.TrackBar_Min.Value = 30;
            this.TrackBar_Min.Scroll += new System.EventHandler(this.TrackBar_Min_Scroll);
            // 
            // mat2DMangerUnit1
            // 
            this.mat2DMangerUnit1.Location = new System.Drawing.Point(6, 16);
            this.mat2DMangerUnit1.Name = "mat2DMangerUnit1";
            this.mat2DMangerUnit1.Size = new System.Drawing.Size(208, 80);
            this.mat2DMangerUnit1.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(2, 185);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 19;
            this.label2.Tag = "";
            this.label2.Text = "最大值";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 148);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 18;
            this.label1.Text = "最小值";
            // 
            // UpDownThresholdMax
            // 
            this.UpDownThresholdMax.Location = new System.Drawing.Point(55, 183);
            this.UpDownThresholdMax.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.UpDownThresholdMax.Name = "UpDownThresholdMax";
            this.UpDownThresholdMax.Size = new System.Drawing.Size(61, 21);
            this.UpDownThresholdMax.TabIndex = 17;
            this.UpDownThresholdMax.ValueChanged += new System.EventHandler(this.UpDownThresholdMax_ValueChanged);
            // 
            // UpDownThresholdMin
            // 
            this.UpDownThresholdMin.Location = new System.Drawing.Point(55, 145);
            this.UpDownThresholdMin.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.UpDownThresholdMin.Name = "UpDownThresholdMin";
            this.UpDownThresholdMin.Size = new System.Drawing.Size(61, 21);
            this.UpDownThresholdMin.TabIndex = 16;
            this.UpDownThresholdMin.ValueChanged += new System.EventHandler(this.UpDownThresholdMin_ValueChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton7);
            this.groupBox1.Controls.Add(this.radioButton6);
            this.groupBox1.Controls.Add(this.radioButton5);
            this.groupBox1.Controls.Add(this.radioButton4);
            this.groupBox1.Controls.Add(this.radioButton3);
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Location = new System.Drawing.Point(10, 96);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(276, 44);
            this.groupBox1.TabIndex = 50;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "选择图像通道";
            // 
            // radioButton7
            // 
            this.radioButton7.AutoSize = true;
            this.radioButton7.Location = new System.Drawing.Point(227, 18);
            this.radioButton7.Name = "radioButton7";
            this.radioButton7.Size = new System.Drawing.Size(29, 16);
            this.radioButton7.TabIndex = 6;
            this.radioButton7.Text = "V";
            this.radioButton7.UseVisualStyleBackColor = true;
            this.radioButton7.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton6
            // 
            this.radioButton6.AutoSize = true;
            this.radioButton6.Location = new System.Drawing.Point(194, 18);
            this.radioButton6.Name = "radioButton6";
            this.radioButton6.Size = new System.Drawing.Size(29, 16);
            this.radioButton6.TabIndex = 5;
            this.radioButton6.Text = "S";
            this.radioButton6.UseVisualStyleBackColor = true;
            this.radioButton6.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton5
            // 
            this.radioButton5.AutoSize = true;
            this.radioButton5.Location = new System.Drawing.Point(161, 18);
            this.radioButton5.Name = "radioButton5";
            this.radioButton5.Size = new System.Drawing.Size(29, 16);
            this.radioButton5.TabIndex = 4;
            this.radioButton5.Text = "H";
            this.radioButton5.UseVisualStyleBackColor = true;
            this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(128, 18);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(29, 16);
            this.radioButton4.TabIndex = 3;
            this.radioButton4.Text = "B";
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(95, 18);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(29, 16);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.Text = "G";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(62, 18);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(29, 16);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "R";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(11, 18);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(47, 16);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Gray";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // reduceRect1Button
            // 
            this.reduceRect1Button.Location = new System.Drawing.Point(410, 540);
            this.reduceRect1Button.Name = "reduceRect1Button";
            this.reduceRect1Button.Size = new System.Drawing.Size(80, 34);
            this.reduceRect1Button.TabIndex = 13;
            this.reduceRect1Button.Text = "画选择框";
            this.reduceRect1Button.Visible = false;
            this.reduceRect1Button.Click += new System.EventHandler(this.reduceRect1Button_Click);
            // 
            // openFileDialog2
            // 
            this.openFileDialog2.Filter = "图像文件 |*.bmp;*.png;*.tif;*.jpg|all files (*.*)|*.*";
            this.openFileDialog2.Multiselect = true;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(5, 398);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txtResult.Size = new System.Drawing.Size(274, 139);
            this.txtResult.TabIndex = 80;
            this.txtResult.Text = "结果";
            // 
            // roiActUnit1
            // 
            this.roiActUnit1.Location = new System.Drawing.Point(312, 382);
            this.roiActUnit1.Name = "roiActUnit1";
            this.roiActUnit1.RoiController = null;
            this.roiActUnit1.Size = new System.Drawing.Size(202, 155);
            this.roiActUnit1.TabIndex = 81;
            this.roiActUnit1.UseSearchRoi = true;
            // 
            // AreaJudgmentToolUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.roiActUnit1);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.hWndUnit1);
            this.Controls.Add(this.reduceRect1Button);
            this.Name = "AreaJudgmentToolUnit";
            this.Size = new System.Drawing.Size(860, 580);
            this.Load += new System.EventHandler(this.AreaJudgmentToolUnit_Load);
            this.Controls.SetChildIndex(this.reduceRect1Button, 0);
            this.Controls.SetChildIndex(this.hWndUnit1, 0);
            this.Controls.SetChildIndex(this.tabControl, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.roiActUnit1, 0);
            this.tabControl.ResumeLayout(false);
            this.tabPageCreateModel.ResumeLayout(false);
            this.groupBoxCreateModel.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBoxCreateROI.ResumeLayout(false);
            this.groupBoxCreateROI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_BolbArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_MinArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrackBar_Max)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrackBar_Min)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMin)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ImageControl.HWndUnit hWndUnit1;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageCreateModel;
        private System.Windows.Forms.GroupBox groupBoxCreateModel;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnLoadImg;
        private System.Windows.Forms.Button TestModelButton;
        private System.Windows.Forms.GroupBox groupBoxCreateROI;
        private Mat2DMangerUnit mat2DMangerUnit1;
        private System.Windows.Forms.Button reduceRect1Button;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown UpDownThresholdMax;
        private System.Windows.Forms.NumericUpDown UpDownThresholdMin;
        private System.Windows.Forms.OpenFileDialog openFileDialog2;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.TrackBar TrackBar_Min;
        private System.Windows.Forms.TrackBar TrackBar_Max;
        private System.Windows.Forms.TrackBar trackBar_MinArea;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.TrackBar trackBar_BolbArea;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.CheckBox checkBox1;
        private ImageControl.ROIActUnit roiActUnit1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton5;
        private System.Windows.Forms.RadioButton radioButton7;
        private System.Windows.Forms.RadioButton radioButton6;
    }
}
