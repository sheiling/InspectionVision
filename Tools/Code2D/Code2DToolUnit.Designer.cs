namespace Yoga.Tools.Code2D
{
    partial class Code2DToolUnit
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
            this.UpDownStartIndex = new System.Windows.Forms.NumericUpDown();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.radioButton8 = new System.Windows.Forms.RadioButton();
            this.radioButton7 = new System.Windows.Forms.RadioButton();
            this.radioButton6 = new System.Windows.Forms.RadioButton();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.checkBox_use_MES = new System.Windows.Forms.CheckBox();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.mat2DMangerUnit1 = new Yoga.Tools.Mat2DMangerUnit();
            this.button_del_roi = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.UpDownLength = new System.Windows.Forms.NumericUpDown();
            this.reduceRect1Button = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageCreateModel = new System.Windows.Forms.TabPage();
            this.groupBoxCreateModel = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.nud_b = new System.Windows.Forms.NumericUpDown();
            this.nud_g = new System.Windows.Forms.NumericUpDown();
            this.nud_r = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBox_RGB = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkBox8 = new System.Windows.Forms.CheckBox();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox_MoreType = new System.Windows.Forms.CheckBox();
            this.loadTestImgButton = new System.Windows.Forms.Button();
            this.TestModelButton = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lsbCodeTypes = new System.Windows.Forms.ListBox();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.hWndUnit1 = new Yoga.ImageControl.HWndUnit();
            this.groupBoxCreateROI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownStartIndex)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownLength)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabPageCreateModel.SuspendLayout();
            this.groupBoxCreateModel.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_b)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_g)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_r)).BeginInit();
            this.groupBox1.SuspendLayout();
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
            this.groupBoxCreateROI.Controls.Add(this.UpDownStartIndex);
            this.groupBoxCreateROI.Controls.Add(this.groupBox3);
            this.groupBoxCreateROI.Controls.Add(this.label3);
            this.groupBoxCreateROI.Controls.Add(this.checkBox_use_MES);
            this.groupBoxCreateROI.Controls.Add(this.numericUpDown1);
            this.groupBoxCreateROI.Controls.Add(this.mat2DMangerUnit1);
            this.groupBoxCreateROI.Controls.Add(this.button_del_roi);
            this.groupBoxCreateROI.Controls.Add(this.label2);
            this.groupBoxCreateROI.Controls.Add(this.label1);
            this.groupBoxCreateROI.Controls.Add(this.UpDownLength);
            this.groupBoxCreateROI.Controls.Add(this.reduceRect1Button);
            this.groupBoxCreateROI.Location = new System.Drawing.Point(6, 13);
            this.groupBoxCreateROI.Name = "groupBoxCreateROI";
            this.groupBoxCreateROI.Size = new System.Drawing.Size(317, 284);
            this.groupBoxCreateROI.TabIndex = 77;
            this.groupBoxCreateROI.TabStop = false;
            this.groupBoxCreateROI.Text = "参数设置";
            this.groupBoxCreateROI.Enter += new System.EventHandler(this.groupBoxCreateROI_Enter);
            // 
            // UpDownStartIndex
            // 
            this.UpDownStartIndex.Location = new System.Drawing.Point(103, 169);
            this.UpDownStartIndex.Name = "UpDownStartIndex";
            this.UpDownStartIndex.Size = new System.Drawing.Size(120, 21);
            this.UpDownStartIndex.TabIndex = 91;
            this.UpDownStartIndex.ValueChanged += new System.EventHandler(this.UpDownStartIndex_ValueChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.radioButton8);
            this.groupBox3.Controls.Add(this.radioButton7);
            this.groupBox3.Controls.Add(this.radioButton6);
            this.groupBox3.Controls.Add(this.radioButton5);
            this.groupBox3.Controls.Add(this.radioButton4);
            this.groupBox3.Controls.Add(this.radioButton3);
            this.groupBox3.Controls.Add(this.radioButton2);
            this.groupBox3.Controls.Add(this.radioButton1);
            this.groupBox3.Location = new System.Drawing.Point(6, 109);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(301, 44);
            this.groupBox3.TabIndex = 90;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "选择图像通道";
            // 
            // radioButton8
            // 
            this.radioButton8.AutoSize = true;
            this.radioButton8.Location = new System.Drawing.Point(2, 18);
            this.radioButton8.Name = "radioButton8";
            this.radioButton8.Size = new System.Drawing.Size(47, 16);
            this.radioButton8.TabIndex = 7;
            this.radioButton8.Text = "原图";
            this.radioButton8.UseVisualStyleBackColor = true;
            this.radioButton8.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton7
            // 
            this.radioButton7.AutoSize = true;
            this.radioButton7.Location = new System.Drawing.Point(271, 18);
            this.radioButton7.Name = "radioButton7";
            this.radioButton7.Size = new System.Drawing.Size(29, 16);
            this.radioButton7.TabIndex = 6;
            this.radioButton7.Text = "V";
            this.radioButton7.UseVisualStyleBackColor = true;
            this.radioButton7.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton6
            // 
            this.radioButton6.AutoSize = true;
            this.radioButton6.Location = new System.Drawing.Point(242, 18);
            this.radioButton6.Name = "radioButton6";
            this.radioButton6.Size = new System.Drawing.Size(29, 16);
            this.radioButton6.TabIndex = 5;
            this.radioButton6.Text = "S";
            this.radioButton6.UseVisualStyleBackColor = true;
            this.radioButton6.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton5
            // 
            this.radioButton5.AutoSize = true;
            this.radioButton5.Location = new System.Drawing.Point(210, 18);
            this.radioButton5.Name = "radioButton5";
            this.radioButton5.Size = new System.Drawing.Size(29, 16);
            this.radioButton5.TabIndex = 4;
            this.radioButton5.Text = "H";
            this.radioButton5.UseVisualStyleBackColor = true;
            this.radioButton5.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton4
            // 
            this.radioButton4.AutoSize = true;
            this.radioButton4.Location = new System.Drawing.Point(180, 18);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(29, 16);
            this.radioButton4.TabIndex = 3;
            this.radioButton4.Text = "B";
            this.radioButton4.UseVisualStyleBackColor = true;
            this.radioButton4.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(148, 18);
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
            this.radioButton2.Location = new System.Drawing.Point(118, 18);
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
            this.radioButton1.Location = new System.Drawing.Point(70, 18);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(47, 16);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Gray";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            this.radioButton1.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(106, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 89;
            this.label3.Text = "上传序号";
            // 
            // checkBox_use_MES
            // 
            this.checkBox_use_MES.AutoSize = true;
            this.checkBox_use_MES.Location = new System.Drawing.Point(28, 250);
            this.checkBox_use_MES.Name = "checkBox_use_MES";
            this.checkBox_use_MES.Size = new System.Drawing.Size(72, 16);
            this.checkBox_use_MES.TabIndex = 84;
            this.checkBox_use_MES.Text = "上传系统";
            this.checkBox_use_MES.UseVisualStyleBackColor = true;
            this.checkBox_use_MES.CheckedChanged += new System.EventHandler(this.checkBox_use_MES_CheckedChanged);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(163, 248);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(47, 21);
            this.numericUpDown1.TabIndex = 88;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // mat2DMangerUnit1
            // 
            this.mat2DMangerUnit1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.mat2DMangerUnit1.Location = new System.Drawing.Point(6, 20);
            this.mat2DMangerUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.mat2DMangerUnit1.Name = "mat2DMangerUnit1";
            this.mat2DMangerUnit1.Size = new System.Drawing.Size(208, 94);
            this.mat2DMangerUnit1.TabIndex = 83;
            // 
            // button_del_roi
            // 
            this.button_del_roi.Location = new System.Drawing.Point(220, 67);
            this.button_del_roi.Name = "button_del_roi";
            this.button_del_roi.Size = new System.Drawing.Size(80, 26);
            this.button_del_roi.TabIndex = 83;
            this.button_del_roi.Text = "删除搜索框";
            this.button_del_roi.UseVisualStyleBackColor = true;
            this.button_del_roi.Click += new System.EventHandler(this.button_del_roi_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 208);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 82;
            this.label2.Text = "字符长度";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 171);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 81;
            this.label1.Text = "字符起始位";
            // 
            // UpDownLength
            // 
            this.UpDownLength.Location = new System.Drawing.Point(103, 206);
            this.UpDownLength.Name = "UpDownLength";
            this.UpDownLength.Size = new System.Drawing.Size(120, 21);
            this.UpDownLength.TabIndex = 80;
            this.UpDownLength.ValueChanged += new System.EventHandler(this.UpDownLength_ValueChanged);
            // 
            // reduceRect1Button
            // 
            this.reduceRect1Button.Location = new System.Drawing.Point(220, 20);
            this.reduceRect1Button.Name = "reduceRect1Button";
            this.reduceRect1Button.Size = new System.Drawing.Size(80, 26);
            this.reduceRect1Button.TabIndex = 13;
            this.reduceRect1Button.Text = "画搜索框";
            this.reduceRect1Button.Click += new System.EventHandler(this.reduceRect1Button_Click);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageCreateModel);
            this.tabControl.Location = new System.Drawing.Point(375, 3);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(350, 594);
            this.tabControl.TabIndex = 76;
            // 
            // tabPageCreateModel
            // 
            this.tabPageCreateModel.Controls.Add(this.groupBoxCreateModel);
            this.tabPageCreateModel.Location = new System.Drawing.Point(4, 22);
            this.tabPageCreateModel.Name = "tabPageCreateModel";
            this.tabPageCreateModel.Size = new System.Drawing.Size(342, 568);
            this.tabPageCreateModel.TabIndex = 0;
            this.tabPageCreateModel.Text = "  创建模型";
            // 
            // groupBoxCreateModel
            // 
            this.groupBoxCreateModel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.groupBoxCreateModel.Controls.Add(this.groupBox4);
            this.groupBoxCreateModel.Controls.Add(this.checkBox_RGB);
            this.groupBoxCreateModel.Controls.Add(this.groupBox1);
            this.groupBoxCreateModel.Controls.Add(this.checkBox_MoreType);
            this.groupBoxCreateModel.Controls.Add(this.groupBoxCreateROI);
            this.groupBoxCreateModel.Controls.Add(this.loadTestImgButton);
            this.groupBoxCreateModel.Controls.Add(this.TestModelButton);
            this.groupBoxCreateModel.Location = new System.Drawing.Point(0, 0);
            this.groupBoxCreateModel.Name = "groupBoxCreateModel";
            this.groupBoxCreateModel.Size = new System.Drawing.Size(347, 567);
            this.groupBoxCreateModel.TabIndex = 55;
            this.groupBoxCreateModel.TabStop = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.nud_b);
            this.groupBox4.Controls.Add(this.nud_g);
            this.groupBox4.Controls.Add(this.nud_r);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Location = new System.Drawing.Point(12, 326);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(129, 110);
            this.groupBox4.TabIndex = 88;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "预处理参数";
            this.groupBox4.Visible = false;
            // 
            // nud_b
            // 
            this.nud_b.DecimalPlaces = 1;
            this.nud_b.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nud_b.Location = new System.Drawing.Point(60, 77);
            this.nud_b.Maximum = new decimal(new int[] {
            502,
            0,
            0,
            65536});
            this.nud_b.Minimum = new decimal(new int[] {
            501,
            0,
            0,
            -2147418112});
            this.nud_b.Name = "nud_b";
            this.nud_b.Size = new System.Drawing.Size(66, 21);
            this.nud_b.TabIndex = 90;
            this.nud_b.Value = new decimal(new int[] {
            3,
            0,
            0,
            65536});
            this.nud_b.Visible = false;
            this.nud_b.ValueChanged += new System.EventHandler(this.nud_b_ValueChanged);
            // 
            // nud_g
            // 
            this.nud_g.DecimalPlaces = 1;
            this.nud_g.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nud_g.Location = new System.Drawing.Point(60, 50);
            this.nud_g.Maximum = new decimal(new int[] {
            502,
            0,
            0,
            65536});
            this.nud_g.Minimum = new decimal(new int[] {
            501,
            0,
            0,
            -2147418112});
            this.nud_g.Name = "nud_g";
            this.nud_g.Size = new System.Drawing.Size(66, 21);
            this.nud_g.TabIndex = 89;
            this.nud_g.Value = new decimal(new int[] {
            3,
            0,
            0,
            65536});
            this.nud_g.ValueChanged += new System.EventHandler(this.nud_b_ValueChanged);
            // 
            // nud_r
            // 
            this.nud_r.DecimalPlaces = 1;
            this.nud_r.Location = new System.Drawing.Point(60, 23);
            this.nud_r.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nud_r.Minimum = new decimal(new int[] {
            255,
            0,
            0,
            -2147483648});
            this.nud_r.Name = "nud_r";
            this.nud_r.Size = new System.Drawing.Size(66, 21);
            this.nud_r.TabIndex = 88;
            this.nud_r.Value = new decimal(new int[] {
            50,
            0,
            0,
            -2147483648});
            this.nud_r.ValueChanged += new System.EventHandler(this.nud_b_ValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 79);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(11, 12);
            this.label6.TabIndex = 87;
            this.label6.Text = "B";
            this.label6.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 52);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 12);
            this.label5.TabIndex = 85;
            this.label5.Text = "倍率";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 83;
            this.label4.Text = "偏移值";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // checkBox_RGB
            // 
            this.checkBox_RGB.AutoSize = true;
            this.checkBox_RGB.Location = new System.Drawing.Point(14, 304);
            this.checkBox_RGB.Name = "checkBox_RGB";
            this.checkBox_RGB.Size = new System.Drawing.Size(84, 16);
            this.checkBox_RGB.TabIndex = 87;
            this.checkBox_RGB.Text = "启用预处理";
            this.checkBox_RGB.UseVisualStyleBackColor = true;
            this.checkBox_RGB.CheckedChanged += new System.EventHandler(this.checkBox9_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.groupBox1.Controls.Add(this.checkBox8);
            this.groupBox1.Controls.Add(this.checkBox7);
            this.groupBox1.Controls.Add(this.checkBox6);
            this.groupBox1.Controls.Add(this.checkBox5);
            this.groupBox1.Controls.Add(this.checkBox4);
            this.groupBox1.Controls.Add(this.checkBox3);
            this.groupBox1.Controls.Add(this.checkBox2);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Location = new System.Drawing.Point(159, 325);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(158, 194);
            this.groupBox1.TabIndex = 86;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "二维码类型";
            this.groupBox1.Visible = false;
            // 
            // checkBox8
            // 
            this.checkBox8.AutoSize = true;
            this.checkBox8.Location = new System.Drawing.Point(5, 171);
            this.checkBox8.Name = "checkBox8";
            this.checkBox8.Size = new System.Drawing.Size(60, 16);
            this.checkBox8.TabIndex = 93;
            this.checkBox8.Text = "PDF417";
            this.checkBox8.UseVisualStyleBackColor = true;
            this.checkBox8.CheckedChanged += new System.EventHandler(this.checkBox8_CheckedChanged);
            // 
            // checkBox7
            // 
            this.checkBox7.AutoSize = true;
            this.checkBox7.Location = new System.Drawing.Point(5, 150);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(102, 16);
            this.checkBox7.TabIndex = 92;
            this.checkBox7.Text = "Micro QR Code";
            this.checkBox7.UseVisualStyleBackColor = true;
            this.checkBox7.CheckedChanged += new System.EventHandler(this.checkBox7_CheckedChanged);
            // 
            // checkBox6
            // 
            this.checkBox6.AutoSize = true;
            this.checkBox6.Location = new System.Drawing.Point(5, 128);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(90, 16);
            this.checkBox6.TabIndex = 91;
            this.checkBox6.Text = "GS1 QR Code";
            this.checkBox6.UseVisualStyleBackColor = true;
            this.checkBox6.CheckedChanged += new System.EventHandler(this.checkBox6_CheckedChanged);
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(5, 106);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(108, 16);
            this.checkBox5.TabIndex = 90;
            this.checkBox5.Text = "GS1 DataMatrix";
            this.checkBox5.UseVisualStyleBackColor = true;
            this.checkBox5.CheckedChanged += new System.EventHandler(this.checkBox5_CheckedChanged);
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(5, 85);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(108, 16);
            this.checkBox4.TabIndex = 89;
            this.checkBox4.Text = "GS1 Aztec Code";
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(5, 63);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(84, 16);
            this.checkBox3.TabIndex = 88;
            this.checkBox3.Text = "Aztec Code";
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(5, 42);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(66, 16);
            this.checkBox2.TabIndex = 87;
            this.checkBox2.Text = "QR Code";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(5, 20);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(138, 16);
            this.checkBox1.TabIndex = 86;
            this.checkBox1.Text = "Data Matrix ECC 200";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox_MoreType
            // 
            this.checkBox_MoreType.AutoSize = true;
            this.checkBox_MoreType.Location = new System.Drawing.Point(159, 304);
            this.checkBox_MoreType.Name = "checkBox_MoreType";
            this.checkBox_MoreType.Size = new System.Drawing.Size(96, 16);
            this.checkBox_MoreType.TabIndex = 85;
            this.checkBox_MoreType.Text = "多类型二维码";
            this.checkBox_MoreType.UseVisualStyleBackColor = true;
            this.checkBox_MoreType.CheckedChanged += new System.EventHandler(this.checkBox_MoreType_CheckedChanged);
            // 
            // loadTestImgButton
            // 
            this.loadTestImgButton.Location = new System.Drawing.Point(12, 453);
            this.loadTestImgButton.Name = "loadTestImgButton";
            this.loadTestImgButton.Size = new System.Drawing.Size(105, 30);
            this.loadTestImgButton.TabIndex = 69;
            this.loadTestImgButton.Text = "加载图像";
            this.loadTestImgButton.Click += new System.EventHandler(this.loadTestImgButton_Click);
            // 
            // TestModelButton
            // 
            this.TestModelButton.Location = new System.Drawing.Point(12, 489);
            this.TestModelButton.Name = "TestModelButton";
            this.TestModelButton.Size = new System.Drawing.Size(105, 30);
            this.TestModelButton.TabIndex = 73;
            this.TestModelButton.Text = "测试图像";
            this.TestModelButton.Click += new System.EventHandler(this.TestModelButton_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lsbCodeTypes);
            this.groupBox2.Location = new System.Drawing.Point(288, 329);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(103, 248);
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
            this.lsbCodeTypes.Location = new System.Drawing.Point(3, 19);
            this.lsbCodeTypes.Name = "lsbCodeTypes";
            this.lsbCodeTypes.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lsbCodeTypes.Size = new System.Drawing.Size(114, 220);
            this.lsbCodeTypes.TabIndex = 76;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(3, 325);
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
            this.hWndUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.hWndUnit1.Name = "hWndUnit1";
            this.hWndUnit1.Size = new System.Drawing.Size(366, 297);
            this.hWndUnit1.TabIndex = 81;
            // 
            // Code2DToolUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.hWndUnit1);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.groupBox2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Code2DToolUnit";
            this.Size = new System.Drawing.Size(800, 600);
            this.Load += new System.EventHandler(this.Code2DToolUnit_Load);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.Controls.SetChildIndex(this.tabControl, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.hWndUnit1, 0);
            this.groupBoxCreateROI.ResumeLayout(false);
            this.groupBoxCreateROI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownStartIndex)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownLength)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabPageCreateModel.ResumeLayout(false);
            this.groupBoxCreateModel.ResumeLayout(false);
            this.groupBoxCreateModel.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_b)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_g)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_r)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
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
        private System.Windows.Forms.TextBox txtResult;
        private ImageControl.HWndUnit hWndUnit1;
        private Mat2DMangerUnit mat2DMangerUnit1;
        private System.Windows.Forms.Button button_del_roi;
        private System.Windows.Forms.CheckBox checkBox_use_MES;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.CheckBox checkBox_MoreType;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox8;
        private System.Windows.Forms.CheckBox checkBox7;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton radioButton8;
        private System.Windows.Forms.RadioButton radioButton7;
        private System.Windows.Forms.RadioButton radioButton6;
        private System.Windows.Forms.RadioButton radioButton5;
        private System.Windows.Forms.RadioButton radioButton4;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox_RGB;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown UpDownStartIndex;
        private System.Windows.Forms.NumericUpDown nud_b;
        private System.Windows.Forms.NumericUpDown nud_g;
        private System.Windows.Forms.NumericUpDown nud_r;
    }
}
