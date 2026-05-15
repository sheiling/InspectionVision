namespace Yoga.Tools.FitMark
{
    partial class FitMarkToolUnit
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
            this.openFileDialog2 = new System.Windows.Forms.OpenFileDialog();
            this.groupBoxCreateROI = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.UpDownLength = new System.Windows.Forms.NumericUpDown();
            this.UpDownStartIndex = new System.Windows.Forms.NumericUpDown();
            this.reduceRect1Button = new System.Windows.Forms.Button();
            this.mat2DMangerUnit1 = new Yoga.Tools.Mat2DMangerUnit();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageCreateModel = new System.Windows.Forms.TabPage();
            this.groupBoxCreateModel = new System.Windows.Forms.GroupBox();
            this.loadTestImgButton = new System.Windows.Forms.Button();
            this.TestModelButton = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lsbCodeTypes = new System.Windows.Forms.ListBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.hWndUnit1 = new Yoga.ImageControl.HWndUnit();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBoxCreateROI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownStartIndex)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabPageCreateModel.SuspendLayout();
            this.groupBoxCreateModel.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // openFileDialog2
            // 
            this.openFileDialog2.Filter = "图像文件 |*.bmp;*.png;*.tif;*.jpg|all files (*.*)|*.*";
            this.openFileDialog2.Multiselect = true;
            // 
            // groupBoxCreateROI
            // 
            this.groupBoxCreateROI.Controls.Add(this.button2);
            this.groupBoxCreateROI.Controls.Add(this.button1);
            this.groupBoxCreateROI.Controls.Add(this.label2);
            this.groupBoxCreateROI.Controls.Add(this.label1);
            this.groupBoxCreateROI.Controls.Add(this.UpDownLength);
            this.groupBoxCreateROI.Controls.Add(this.UpDownStartIndex);
            this.groupBoxCreateROI.Controls.Add(this.reduceRect1Button);
            this.groupBoxCreateROI.Location = new System.Drawing.Point(6, 20);
            this.groupBoxCreateROI.Name = "groupBoxCreateROI";
            this.groupBoxCreateROI.Size = new System.Drawing.Size(247, 201);
            this.groupBoxCreateROI.TabIndex = 77;
            this.groupBoxCreateROI.TabStop = false;
            this.groupBoxCreateROI.Text = "参数设置";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 82;
            this.label2.Text = "字符长度";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 81;
            this.label1.Text = "字符起始位";
            // 
            // UpDownLength
            // 
            this.UpDownLength.Location = new System.Drawing.Point(85, 126);
            this.UpDownLength.Name = "UpDownLength";
            this.UpDownLength.Size = new System.Drawing.Size(120, 21);
            this.UpDownLength.TabIndex = 80;
            this.UpDownLength.ValueChanged += new System.EventHandler(this.UpDownLength_ValueChanged);
            // 
            // UpDownStartIndex
            // 
            this.UpDownStartIndex.Location = new System.Drawing.Point(85, 88);
            this.UpDownStartIndex.Name = "UpDownStartIndex";
            this.UpDownStartIndex.Size = new System.Drawing.Size(120, 21);
            this.UpDownStartIndex.TabIndex = 79;
            this.UpDownStartIndex.ValueChanged += new System.EventHandler(this.UpDownStartIndex_ValueChanged);
            // 
            // reduceRect1Button
            // 
            this.reduceRect1Button.Location = new System.Drawing.Point(17, 30);
            this.reduceRect1Button.Name = "reduceRect1Button";
            this.reduceRect1Button.Size = new System.Drawing.Size(80, 26);
            this.reduceRect1Button.TabIndex = 13;
            this.reduceRect1Button.Text = "画搜索框";
            this.reduceRect1Button.Click += new System.EventHandler(this.reduceRect1Button_Click);
            // 
            // mat2DMangerUnit1
            // 
            this.mat2DMangerUnit1.Location = new System.Drawing.Point(23, 312);
            this.mat2DMangerUnit1.Name = "mat2DMangerUnit1";
            this.mat2DMangerUnit1.Size = new System.Drawing.Size(208, 120);
            this.mat2DMangerUnit1.TabIndex = 83;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageCreateModel);
            this.tabControl.Location = new System.Drawing.Point(375, 3);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(298, 458);
            this.tabControl.TabIndex = 76;
            // 
            // tabPageCreateModel
            // 
            this.tabPageCreateModel.Controls.Add(this.groupBoxCreateModel);
            this.tabPageCreateModel.Location = new System.Drawing.Point(4, 22);
            this.tabPageCreateModel.Name = "tabPageCreateModel";
            this.tabPageCreateModel.Size = new System.Drawing.Size(290, 432);
            this.tabPageCreateModel.TabIndex = 0;
            this.tabPageCreateModel.Text = "  创建模型";
            // 
            // groupBoxCreateModel
            // 
            this.groupBoxCreateModel.Controls.Add(this.mat2DMangerUnit1);
            this.groupBoxCreateModel.Controls.Add(this.groupBoxCreateROI);
            this.groupBoxCreateModel.Controls.Add(this.loadTestImgButton);
            this.groupBoxCreateModel.Controls.Add(this.TestModelButton);
            this.groupBoxCreateModel.Location = new System.Drawing.Point(0, 0);
            this.groupBoxCreateModel.Name = "groupBoxCreateModel";
            this.groupBoxCreateModel.Size = new System.Drawing.Size(470, 526);
            this.groupBoxCreateModel.TabIndex = 55;
            this.groupBoxCreateModel.TabStop = false;
            // 
            // loadTestImgButton
            // 
            this.loadTestImgButton.Location = new System.Drawing.Point(30, 240);
            this.loadTestImgButton.Name = "loadTestImgButton";
            this.loadTestImgButton.Size = new System.Drawing.Size(105, 30);
            this.loadTestImgButton.TabIndex = 69;
            this.loadTestImgButton.Text = "加载图像";
            this.loadTestImgButton.Click += new System.EventHandler(this.loadTestImgButton_Click);
            // 
            // TestModelButton
            // 
            this.TestModelButton.Location = new System.Drawing.Point(30, 276);
            this.TestModelButton.Name = "TestModelButton";
            this.TestModelButton.Size = new System.Drawing.Size(105, 30);
            this.TestModelButton.TabIndex = 73;
            this.TestModelButton.Text = "测试图像";
            this.TestModelButton.Click += new System.EventHandler(this.TestModelButton_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lsbCodeTypes);
            this.groupBox2.Location = new System.Drawing.Point(300, 328);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(251, 210);
            this.groupBox2.TabIndex = 74;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "编码格式选择";
            this.groupBox2.Visible = false;
            // 
            // lsbCodeTypes
            // 
            this.lsbCodeTypes.FormattingEnabled = true;
            this.lsbCodeTypes.ItemHeight = 12;
            this.lsbCodeTypes.Items.AddRange(new object[] {
            "auto",
            "2/5 Industrial",
            "2/5 Interleaved",
            "Codabar",
            "Code 128",
            "Code 39",
            "Code 93",
            "EAN-13 Add-On 2",
            "EAN-13 Add-On 5",
            "EAN-13",
            "EAN-8 Add-On 2",
            "EAN-8 Add-On 5",
            "EAN-8",
            "GS1 DataBar Expanded Stacked",
            "GS1 DataBar Expanded",
            "GS1 DataBar Limited",
            "GS1 DataBar Omnidir",
            "GS1 DataBar Stacked Omnidir",
            "GS1 DataBar Stacked",
            "GS1 DataBar Truncated",
            "GS1-128",
            "MSI",
            "PharmaCode",
            "UPC-A Add-On 2",
            "UPC-A Add-On 5",
            "UPC-A",
            "UPC-E Add-On 2",
            "UPC-E Add-On 5",
            "UPC-E"});
            this.lsbCodeTypes.Location = new System.Drawing.Point(6, 19);
            this.lsbCodeTypes.Name = "lsbCodeTypes";
            this.lsbCodeTypes.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lsbCodeTypes.Size = new System.Drawing.Size(239, 184);
            this.lsbCodeTypes.TabIndex = 76;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(3, 316);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txtResult.Size = new System.Drawing.Size(280, 182);
            this.txtResult.TabIndex = 80;
            this.txtResult.Text = "结果";
            // 
            // hWndUnit1
            // 
            this.hWndUnit1.BackColor = System.Drawing.SystemColors.Control;
            this.hWndUnit1.CameraMessage = null;
            this.hWndUnit1.Location = new System.Drawing.Point(3, 25);
            this.hWndUnit1.Name = "hWndUnit1";
            this.hWndUnit1.Size = new System.Drawing.Size(366, 297);
            this.hWndUnit1.TabIndex = 81;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(130, 30);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 83;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(150, 153);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 84;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // FitMarkToolUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.hWndUnit1);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.groupBox2);
            this.Name = "FitMarkToolUnit";
            this.Size = new System.Drawing.Size(800, 600);
            this.Load += new System.EventHandler(this.FitMarkToolUnit_Load);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.Controls.SetChildIndex(this.tabControl, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.hWndUnit1, 0);
            this.groupBoxCreateROI.ResumeLayout(false);
            this.groupBoxCreateROI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownStartIndex)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabPageCreateModel.ResumeLayout(false);
            this.groupBoxCreateModel.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog openFileDialog2;
        private System.Windows.Forms.GroupBox groupBoxCreateROI;
        private System.Windows.Forms.Button reduceRect1Button;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageCreateModel;
        private System.Windows.Forms.GroupBox groupBoxCreateModel;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lsbCodeTypes;
        private System.Windows.Forms.Button TestModelButton;
        private System.Windows.Forms.Button loadTestImgButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown UpDownLength;
        private System.Windows.Forms.NumericUpDown UpDownStartIndex;
        private System.Windows.Forms.TextBox txtResult;
        private ImageControl.HWndUnit hWndUnit1;
        private Mat2DMangerUnit mat2DMangerUnit1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}
