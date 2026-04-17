namespace Yoga.Tools.Convert3DTo2D
{
    partial class Convert3DTo2DToolUnit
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
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.hWndUnit1 = new Yoga.ImageControl.HWndUnit();
            this.roiActUnit1 = new Yoga.ImageControl.ROIActUnit();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageCreateModel = new System.Windows.Forms.TabPage();
            this.groupBoxCreateModel = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnLoadImg = new System.Windows.Forms.Button();
            this.TestModelButton = new System.Windows.Forms.Button();
            this.groupBoxCreateROI = new System.Windows.Forms.GroupBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.mat2DMangerUnit1 = new Yoga.Tools.Mat2DMangerUnit();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.UpDownThresholdMin = new System.Windows.Forms.NumericUpDown();
            this.UpDownThresholdMax = new System.Windows.Forms.NumericUpDown();
            this.tabControl.SuspendLayout();
            this.tabPageCreateModel.SuspendLayout();
            this.groupBoxCreateModel.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBoxCreateROI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMax)).BeginInit();
            this.SuspendLayout();
            // 
            // hWndUnit1
            // 
            this.hWndUnit1.BackColor = System.Drawing.SystemColors.Control;
            this.hWndUnit1.CameraMessage = null;
            this.hWndUnit1.Location = new System.Drawing.Point(5, 26);
            this.hWndUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.hWndUnit1.Name = "hWndUnit1";
            this.hWndUnit1.Size = new System.Drawing.Size(518, 568);
            this.hWndUnit1.TabIndex = 5;
            // 
            // roiActUnit1
            // 
            this.roiActUnit1.Location = new System.Drawing.Point(118, 234);
            this.roiActUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.roiActUnit1.Name = "roiActUnit1";
            this.roiActUnit1.RoiController = null;
            this.roiActUnit1.Size = new System.Drawing.Size(202, 155);
            this.roiActUnit1.TabIndex = 82;
            this.roiActUnit1.UseSearchRoi = true;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(538, 477);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txtResult.Size = new System.Drawing.Size(274, 118);
            this.txtResult.TabIndex = 83;
            this.txtResult.Text = "结果";
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageCreateModel);
            this.tabControl.Location = new System.Drawing.Point(529, 34);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(351, 437);
            this.tabControl.TabIndex = 84;
            // 
            // tabPageCreateModel
            // 
            this.tabPageCreateModel.Controls.Add(this.groupBoxCreateModel);
            this.tabPageCreateModel.Location = new System.Drawing.Point(4, 22);
            this.tabPageCreateModel.Name = "tabPageCreateModel";
            this.tabPageCreateModel.Size = new System.Drawing.Size(343, 411);
            this.tabPageCreateModel.TabIndex = 0;
            this.tabPageCreateModel.Text = "  创建模型";
            // 
            // groupBoxCreateModel
            // 
            this.groupBoxCreateModel.Controls.Add(this.groupBox3);
            this.groupBoxCreateModel.Controls.Add(this.groupBoxCreateROI);
            this.groupBoxCreateModel.Controls.Add(this.roiActUnit1);
            this.groupBoxCreateModel.Location = new System.Drawing.Point(-1, 0);
            this.groupBoxCreateModel.Name = "groupBoxCreateModel";
            this.groupBoxCreateModel.Size = new System.Drawing.Size(337, 406);
            this.groupBoxCreateModel.TabIndex = 55;
            this.groupBoxCreateModel.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnLoadImg);
            this.groupBox3.Controls.Add(this.TestModelButton);
            this.groupBox3.Location = new System.Drawing.Point(9, 237);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(103, 106);
            this.groupBox3.TabIndex = 78;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "图像";
            // 
            // btnLoadImg
            // 
            this.btnLoadImg.Location = new System.Drawing.Point(8, 20);
            this.btnLoadImg.Name = "btnLoadImg";
            this.btnLoadImg.Size = new System.Drawing.Size(86, 28);
            this.btnLoadImg.TabIndex = 4;
            this.btnLoadImg.Text = "加载图像...";
            this.btnLoadImg.Click += new System.EventHandler(this.btnLoadImg_Click);
            // 
            // TestModelButton
            // 
            this.TestModelButton.Location = new System.Drawing.Point(8, 61);
            this.TestModelButton.Name = "TestModelButton";
            this.TestModelButton.Size = new System.Drawing.Size(86, 30);
            this.TestModelButton.TabIndex = 73;
            this.TestModelButton.Text = "测试图像";
            this.TestModelButton.Click += new System.EventHandler(this.TestModelButton_Click);
            // 
            // groupBoxCreateROI
            // 
            this.groupBoxCreateROI.Controls.Add(this.UpDownThresholdMax);
            this.groupBoxCreateROI.Controls.Add(this.UpDownThresholdMin);
            this.groupBoxCreateROI.Controls.Add(this.checkBox1);
            this.groupBoxCreateROI.Controls.Add(this.mat2DMangerUnit1);
            this.groupBoxCreateROI.Controls.Add(this.label2);
            this.groupBoxCreateROI.Controls.Add(this.label1);
            this.groupBoxCreateROI.Location = new System.Drawing.Point(3, 20);
            this.groupBoxCreateROI.Name = "groupBoxCreateROI";
            this.groupBoxCreateROI.Size = new System.Drawing.Size(308, 198);
            this.groupBoxCreateROI.TabIndex = 77;
            this.groupBoxCreateROI.TabStop = false;
            this.groupBoxCreateROI.Text = "参数设置";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(233, 89);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(72, 16);
            this.checkBox1.TabIndex = 49;
            this.checkBox1.Text = "反向判断";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // mat2DMangerUnit1
            // 
            this.mat2DMangerUnit1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.mat2DMangerUnit1.Location = new System.Drawing.Point(6, 20);
            this.mat2DMangerUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.mat2DMangerUnit1.Name = "mat2DMangerUnit1";
            this.mat2DMangerUnit1.Size = new System.Drawing.Size(208, 96);
            this.mat2DMangerUnit1.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(2, 164);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 19;
            this.label2.Tag = "";
            this.label2.Text = "最大值";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 125);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 18;
            this.label1.Text = "最小值";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "图像文件 |*.bmp;*.png;*.tif;*.jpg|all files (*.*)|*.*";
            this.openFileDialog1.RestoreDirectory = true;
            // 
            // UpDownThresholdMin
            // 
            this.UpDownThresholdMin.DecimalPlaces = 1;
            this.UpDownThresholdMin.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.UpDownThresholdMin.Location = new System.Drawing.Point(55, 123);
            this.UpDownThresholdMin.Maximum = new decimal(new int[] {
            502,
            0,
            0,
            65536});
            this.UpDownThresholdMin.Minimum = new decimal(new int[] {
            501,
            0,
            0,
            -2147418112});
            this.UpDownThresholdMin.Name = "UpDownThresholdMin";
            this.UpDownThresholdMin.Size = new System.Drawing.Size(61, 21);
            this.UpDownThresholdMin.TabIndex = 66;
            this.UpDownThresholdMin.Value = new decimal(new int[] {
            2,
            0,
            0,
            -2147483648});
            this.UpDownThresholdMin.ValueChanged += new System.EventHandler(this.UpDownThresholdMin_ValueChanged);
            // 
            // UpDownThresholdMax
            // 
            this.UpDownThresholdMax.DecimalPlaces = 1;
            this.UpDownThresholdMax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.UpDownThresholdMax.Location = new System.Drawing.Point(55, 162);
            this.UpDownThresholdMax.Maximum = new decimal(new int[] {
            502,
            0,
            0,
            65536});
            this.UpDownThresholdMax.Minimum = new decimal(new int[] {
            501,
            0,
            0,
            -2147418112});
            this.UpDownThresholdMax.Name = "UpDownThresholdMax";
            this.UpDownThresholdMax.Size = new System.Drawing.Size(58, 21);
            this.UpDownThresholdMax.TabIndex = 67;
            this.UpDownThresholdMax.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.UpDownThresholdMax.ValueChanged += new System.EventHandler(this.UpDownThresholdMax_ValueChanged);
            // 
            // Convert3DTo2DToolUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.hWndUnit1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Convert3DTo2DToolUnit";
            this.Size = new System.Drawing.Size(979, 606);
            this.Load += new System.EventHandler(this.SkewCheckToolUnit_Load);
            this.Controls.SetChildIndex(this.hWndUnit1, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.tabControl, 0);
            this.tabControl.ResumeLayout(false);
            this.tabPageCreateModel.ResumeLayout(false);
            this.groupBoxCreateModel.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBoxCreateROI.ResumeLayout(false);
            this.groupBoxCreateROI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMax)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ImageControl.HWndUnit hWndUnit1;
        private ImageControl.ROIActUnit roiActUnit1;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageCreateModel;
        private System.Windows.Forms.GroupBox groupBoxCreateModel;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnLoadImg;
        private System.Windows.Forms.Button TestModelButton;
        private System.Windows.Forms.GroupBox groupBoxCreateROI;
        private System.Windows.Forms.CheckBox checkBox1;
        private Mat2DMangerUnit mat2DMangerUnit1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.NumericUpDown UpDownThresholdMin;
        private System.Windows.Forms.NumericUpDown UpDownThresholdMax;
    }
}
