namespace Yoga.Tools.PinCheck
{
    partial class PinCheckToolUnit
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageCreateModel = new System.Windows.Forms.TabPage();
            this.groupBoxCreateModel = new System.Windows.Forms.GroupBox();
            this.dataGridView_results = new System.Windows.Forms.DataGridView();
            this.chkUseCon3D = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnLoadImg = new System.Windows.Forms.Button();
            this.TestModelButton = new System.Windows.Forms.Button();
            this.groupBoxCreateROI = new System.Windows.Forms.GroupBox();
            this.txt_scale = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ckb_regionclose = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.CloseCircleValue = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.OpenCircleValue = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.UpDownThresholdMin = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.UpDownThresholdMax = new System.Windows.Forms.NumericUpDown();
            this.mat2DMangerUnit1 = new Yoga.Tools.Mat2DMangerUnit();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton11 = new System.Windows.Forms.RadioButton();
            this.radioButton10 = new System.Windows.Forms.RadioButton();
            this.radioButton9 = new System.Windows.Forms.RadioButton();
            this.radioButton8 = new System.Windows.Forms.RadioButton();
            this.radioButton7 = new System.Windows.Forms.RadioButton();
            this.radioButton6 = new System.Windows.Forms.RadioButton();
            this.radioButton5 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.reduceRect1Button = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView_resultspp = new System.Windows.Forms.DataGridView();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.openFileDialog2 = new System.Windows.Forms.OpenFileDialog();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.roiActUnit1 = new Yoga.ImageControl.ROIActUnit();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.hWndUnit1 = new Yoga.ImageControl.HWndUnit();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.circRad = new System.Windows.Forms.TextBox();
            this.tabControl.SuspendLayout();
            this.tabPageCreateModel.SuspendLayout();
            this.groupBoxCreateModel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_results)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBoxCreateROI.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CloseCircleValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OpenCircleValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMax)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_resultspp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageCreateModel);
            this.tabControl.Location = new System.Drawing.Point(636, 26);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(333, 682);
            this.tabControl.TabIndex = 77;
            // 
            // tabPageCreateModel
            // 
            this.tabPageCreateModel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tabPageCreateModel.Controls.Add(this.groupBoxCreateModel);
            this.tabPageCreateModel.Location = new System.Drawing.Point(4, 22);
            this.tabPageCreateModel.Name = "tabPageCreateModel";
            this.tabPageCreateModel.Size = new System.Drawing.Size(325, 656);
            this.tabPageCreateModel.TabIndex = 0;
            this.tabPageCreateModel.Text = "训练模型";
            // 
            // groupBoxCreateModel
            // 
            this.groupBoxCreateModel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.groupBoxCreateModel.Controls.Add(this.dataGridView_results);
            this.groupBoxCreateModel.Controls.Add(this.chkUseCon3D);
            this.groupBoxCreateModel.Controls.Add(this.groupBox3);
            this.groupBoxCreateModel.Controls.Add(this.groupBoxCreateROI);
            this.groupBoxCreateModel.Controls.Add(this.checkBox1);
            this.groupBoxCreateModel.Controls.Add(this.reduceRect1Button);
            this.groupBoxCreateModel.Location = new System.Drawing.Point(2, -1);
            this.groupBoxCreateModel.Name = "groupBoxCreateModel";
            this.groupBoxCreateModel.Size = new System.Drawing.Size(320, 654);
            this.groupBoxCreateModel.TabIndex = 55;
            this.groupBoxCreateModel.TabStop = false;
            // 
            // dataGridView_results
            // 
            this.dataGridView_results.AllowUserToAddRows = false;
            this.dataGridView_results.AllowUserToDeleteRows = false;
            this.dataGridView_results.AllowUserToResizeRows = false;
            this.dataGridView_results.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_results.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
            this.dataGridView_results.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_results.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridView_results.ColumnHeadersHeight = 22;
            this.dataGridView_results.EnableHeadersVisualStyles = false;
            this.dataGridView_results.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.dataGridView_results.GridColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dataGridView_results.Location = new System.Drawing.Point(1, 282);
            this.dataGridView_results.MultiSelect = false;
            this.dataGridView_results.Name = "dataGridView_results";
            this.dataGridView_results.RowHeadersVisible = false;
            this.dataGridView_results.RowHeadersWidth = 62;
            this.dataGridView_results.RowTemplate.Height = 18;
            this.dataGridView_results.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_results.Size = new System.Drawing.Size(320, 148);
            this.dataGridView_results.TabIndex = 94;
            // 
            // chkUseCon3D
            // 
            this.chkUseCon3D.AutoSize = true;
            this.chkUseCon3D.Location = new System.Drawing.Point(8, 449);
            this.chkUseCon3D.Name = "chkUseCon3D";
            this.chkUseCon3D.Size = new System.Drawing.Size(96, 16);
            this.chkUseCon3D.TabIndex = 93;
            this.chkUseCon3D.Text = "使用3D转换图";
            this.chkUseCon3D.UseVisualStyleBackColor = true;
            this.chkUseCon3D.CheckedChanged += new System.EventHandler(this.chkUseCon3D_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnLoadImg);
            this.groupBox3.Controls.Add(this.TestModelButton);
            this.groupBox3.Location = new System.Drawing.Point(9, 481);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(299, 58);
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
            this.TestModelButton.Location = new System.Drawing.Point(153, 20);
            this.TestModelButton.Name = "TestModelButton";
            this.TestModelButton.Size = new System.Drawing.Size(135, 28);
            this.TestModelButton.TabIndex = 73;
            this.TestModelButton.Text = "测试图像";
            this.TestModelButton.Click += new System.EventHandler(this.TestModelButton_Click);
            // 
            // groupBoxCreateROI
            // 
            this.groupBoxCreateROI.Controls.Add(this.txt_scale);
            this.groupBoxCreateROI.Controls.Add(this.label4);
            this.groupBoxCreateROI.Controls.Add(this.ckb_regionclose);
            this.groupBoxCreateROI.Controls.Add(this.panel1);
            this.groupBoxCreateROI.Controls.Add(this.mat2DMangerUnit1);
            this.groupBoxCreateROI.Controls.Add(this.groupBox1);
            this.groupBoxCreateROI.Location = new System.Drawing.Point(3, 8);
            this.groupBoxCreateROI.Name = "groupBoxCreateROI";
            this.groupBoxCreateROI.Size = new System.Drawing.Size(317, 268);
            this.groupBoxCreateROI.TabIndex = 77;
            this.groupBoxCreateROI.TabStop = false;
            this.groupBoxCreateROI.Text = "参数设置";
            // 
            // txt_scale
            // 
            this.txt_scale.Location = new System.Drawing.Point(232, 73);
            this.txt_scale.Name = "txt_scale";
            this.txt_scale.Size = new System.Drawing.Size(69, 21);
            this.txt_scale.TabIndex = 113;
            this.txt_scale.Text = "0.0025";
            this.txt_scale.TextChanged += new System.EventHandler(this.txt_scale_TextChanged);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(230, 39);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 32);
            this.label4.TabIndex = 111;
            this.label4.Text = "像素比例";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ckb_regionclose
            // 
            this.ckb_regionclose.AutoSize = true;
            this.ckb_regionclose.Location = new System.Drawing.Point(232, 21);
            this.ckb_regionclose.Name = "ckb_regionclose";
            this.ckb_regionclose.Size = new System.Drawing.Size(72, 16);
            this.ckb_regionclose.TabIndex = 94;
            this.ckb_regionclose.Text = "区域闭合";
            this.ckb_regionclose.UseVisualStyleBackColor = true;
            this.ckb_regionclose.Visible = false;
            this.ckb_regionclose.CheckedChanged += new System.EventHandler(this.ckb_regionclose_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.UpDownThresholdMin);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.numericUpDown1);
            this.panel1.Controls.Add(this.UpDownThresholdMax);
            this.panel1.Location = new System.Drawing.Point(6, 170);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(311, 89);
            this.panel1.TabIndex = 82;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.CloseCircleValue);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.OpenCircleValue);
            this.groupBox2.Location = new System.Drawing.Point(147, 8);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(152, 72);
            this.groupBox2.TabIndex = 95;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "预处理";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 53);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 12);
            this.label6.TabIndex = 47;
            this.label6.Tag = "";
            this.label6.Text = "闭运算";
            // 
            // CloseCircleValue
            // 
            this.CloseCircleValue.Location = new System.Drawing.Point(77, 47);
            this.CloseCircleValue.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.CloseCircleValue.Name = "CloseCircleValue";
            this.CloseCircleValue.Size = new System.Drawing.Size(48, 21);
            this.CloseCircleValue.TabIndex = 46;
            this.CloseCircleValue.ValueChanged += new System.EventHandler(this.CloseCircleValue_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 44;
            this.label5.Tag = "";
            this.label5.Text = "开运算";
            // 
            // OpenCircleValue
            // 
            this.OpenCircleValue.Location = new System.Drawing.Point(77, 20);
            this.OpenCircleValue.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.OpenCircleValue.Name = "OpenCircleValue";
            this.OpenCircleValue.Size = new System.Drawing.Size(48, 21);
            this.OpenCircleValue.TabIndex = 43;
            this.OpenCircleValue.ValueChanged += new System.EventHandler(this.OpenCircleValue_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(2, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 18;
            this.label1.Text = "最小灰度值";
            // 
            // UpDownThresholdMin
            // 
            this.UpDownThresholdMin.Location = new System.Drawing.Point(71, 5);
            this.UpDownThresholdMin.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.UpDownThresholdMin.Name = "UpDownThresholdMin";
            this.UpDownThresholdMin.Size = new System.Drawing.Size(48, 21);
            this.UpDownThresholdMin.TabIndex = 16;
            this.UpDownThresholdMin.ValueChanged += new System.EventHandler(this.UpDownThresholdMin_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 44;
            this.label3.Tag = "";
            this.label3.Text = "最小面积";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(2, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 19;
            this.label2.Tag = "";
            this.label2.Text = "最大灰度值";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(71, 59);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(48, 21);
            this.numericUpDown1.TabIndex = 43;
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // UpDownThresholdMax
            // 
            this.UpDownThresholdMax.Location = new System.Drawing.Point(71, 32);
            this.UpDownThresholdMax.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.UpDownThresholdMax.Name = "UpDownThresholdMax";
            this.UpDownThresholdMax.Size = new System.Drawing.Size(48, 21);
            this.UpDownThresholdMax.TabIndex = 17;
            this.UpDownThresholdMax.ValueChanged += new System.EventHandler(this.UpDownThresholdMax_ValueChanged);
            // 
            // mat2DMangerUnit1
            // 
            this.mat2DMangerUnit1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.mat2DMangerUnit1.Location = new System.Drawing.Point(6, 13);
            this.mat2DMangerUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.mat2DMangerUnit1.Name = "mat2DMangerUnit1";
            this.mat2DMangerUnit1.Size = new System.Drawing.Size(208, 80);
            this.mat2DMangerUnit1.TabIndex = 20;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton11);
            this.groupBox1.Controls.Add(this.radioButton10);
            this.groupBox1.Controls.Add(this.radioButton9);
            this.groupBox1.Controls.Add(this.radioButton8);
            this.groupBox1.Controls.Add(this.radioButton7);
            this.groupBox1.Controls.Add(this.radioButton6);
            this.groupBox1.Controls.Add(this.radioButton5);
            this.groupBox1.Controls.Add(this.radioButton4);
            this.groupBox1.Controls.Add(this.radioButton3);
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Location = new System.Drawing.Point(5, 96);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(312, 68);
            this.groupBox1.TabIndex = 50;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "选择图像通道";
            // 
            // radioButton11
            // 
            this.radioButton11.AutoSize = true;
            this.radioButton11.Location = new System.Drawing.Point(180, 46);
            this.radioButton11.Name = "radioButton11";
            this.radioButton11.Size = new System.Drawing.Size(41, 16);
            this.radioButton11.TabIndex = 11;
            this.radioButton11.Text = "G-R";
            this.radioButton11.UseVisualStyleBackColor = true;
            this.radioButton11.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton10
            // 
            this.radioButton10.AutoSize = true;
            this.radioButton10.Location = new System.Drawing.Point(120, 46);
            this.radioButton10.Name = "radioButton10";
            this.radioButton10.Size = new System.Drawing.Size(41, 16);
            this.radioButton10.TabIndex = 10;
            this.radioButton10.Text = "B-R";
            this.radioButton10.UseVisualStyleBackColor = true;
            this.radioButton10.CheckedChanged += new System.EventHandler(this.radioButton10_CheckedChanged);
            this.radioButton10.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton9
            // 
            this.radioButton9.AutoSize = true;
            this.radioButton9.Location = new System.Drawing.Point(72, 46);
            this.radioButton9.Name = "radioButton9";
            this.radioButton9.Size = new System.Drawing.Size(41, 16);
            this.radioButton9.TabIndex = 9;
            this.radioButton9.Text = "R-B";
            this.radioButton9.UseVisualStyleBackColor = true;
            this.radioButton9.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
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
            this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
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
            this.radioButton1.Click += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(218, 451);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(72, 16);
            this.checkBox1.TabIndex = 49;
            this.checkBox1.Text = "反向判断";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Visible = false;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // reduceRect1Button
            // 
            this.reduceRect1Button.Location = new System.Drawing.Point(125, 441);
            this.reduceRect1Button.Name = "reduceRect1Button";
            this.reduceRect1Button.Size = new System.Drawing.Size(80, 34);
            this.reduceRect1Button.TabIndex = 13;
            this.reduceRect1Button.Text = "画选择框";
            this.reduceRect1Button.Visible = false;
            this.reduceRect1Button.Click += new System.EventHandler(this.reduceRect1Button_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(126, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(105, 28);
            this.button2.TabIndex = 97;
            this.button2.Text = "删除检测项";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(3, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(105, 28);
            this.button1.TabIndex = 96;
            this.button1.Text = "添加检测项";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView_resultspp
            // 
            this.dataGridView_resultspp.AllowUserToAddRows = false;
            this.dataGridView_resultspp.AllowUserToDeleteRows = false;
            this.dataGridView_resultspp.AllowUserToResizeRows = false;
            this.dataGridView_resultspp.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_resultspp.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
            this.dataGridView_resultspp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_resultspp.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView_resultspp.ColumnHeadersHeight = 22;
            this.dataGridView_resultspp.EnableHeadersVisualStyles = false;
            this.dataGridView_resultspp.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.dataGridView_resultspp.GridColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dataGridView_resultspp.Location = new System.Drawing.Point(3, 39);
            this.dataGridView_resultspp.MultiSelect = false;
            this.dataGridView_resultspp.Name = "dataGridView_resultspp";
            this.dataGridView_resultspp.RowHeadersVisible = false;
            this.dataGridView_resultspp.RowHeadersWidth = 62;
            this.dataGridView_resultspp.RowTemplate.Height = 18;
            this.dataGridView_resultspp.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_resultspp.Size = new System.Drawing.Size(398, 248);
            this.dataGridView_resultspp.TabIndex = 95;
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(172, 446);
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
            // openFileDialog2
            // 
            this.openFileDialog2.Filter = "图像文件 |*.bmp;*.png;*.tif;*.jpg|all files (*.*)|*.*";
            this.openFileDialog2.Multiselect = true;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(5, 604);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txtResult.Size = new System.Drawing.Size(204, 65);
            this.txtResult.TabIndex = 80;
            this.txtResult.Text = "结果";
            // 
            // roiActUnit1
            // 
            this.roiActUnit1.Location = new System.Drawing.Point(5, 410);
            this.roiActUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.roiActUnit1.Name = "roiActUnit1";
            this.roiActUnit1.RoiController = null;
            this.roiActUnit1.Size = new System.Drawing.Size(202, 155);
            this.roiActUnit1.TabIndex = 81;
            this.roiActUnit1.UseSearchRoi = true;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.hWndUnit1);
            this.panel2.Location = new System.Drawing.Point(5, 26);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(625, 378);
            this.panel2.TabIndex = 94;
            // 
            // hWndUnit1
            // 
            this.hWndUnit1.BackColor = System.Drawing.SystemColors.Control;
            this.hWndUnit1.CameraMessage = null;
            this.hWndUnit1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWndUnit1.Location = new System.Drawing.Point(0, 0);
            this.hWndUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.hWndUnit1.Name = "hWndUnit1";
            this.hWndUnit1.Size = new System.Drawing.Size(625, 378);
            this.hWndUnit1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dataGridView_resultspp);
            this.panel3.Controls.Add(this.button2);
            this.panel3.Controls.Add(this.button1);
            this.panel3.Location = new System.Drawing.Point(226, 411);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(404, 290);
            this.panel3.TabIndex = 95;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(39, 569);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 32);
            this.label7.TabIndex = 113;
            this.label7.Text = "检测半径";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // circRad
            // 
            this.circRad.Location = new System.Drawing.Point(101, 576);
            this.circRad.Name = "circRad";
            this.circRad.Size = new System.Drawing.Size(69, 21);
            this.circRad.TabIndex = 114;
            this.circRad.Text = "20";
            this.circRad.TextChanged += new System.EventHandler(this.circRad_TextChanged);
            // 
            // PinCheckToolUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.circRad);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.roiActUnit1);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.numericUpDown2);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "PinCheckToolUnit";
            this.Size = new System.Drawing.Size(972, 708);
            this.Load += new System.EventHandler(this.AreaJudgmentToolUnit_Load);
            this.Controls.SetChildIndex(this.numericUpDown2, 0);
            this.Controls.SetChildIndex(this.tabControl, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.roiActUnit1, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.panel3, 0);
            this.Controls.SetChildIndex(this.label7, 0);
            this.Controls.SetChildIndex(this.circRad, 0);
            this.tabControl.ResumeLayout(false);
            this.tabPageCreateModel.ResumeLayout(false);
            this.groupBoxCreateModel.ResumeLayout(false);
            this.groupBoxCreateModel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_results)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBoxCreateROI.ResumeLayout(false);
            this.groupBoxCreateROI.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CloseCircleValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OpenCircleValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UpDownThresholdMax)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_resultspp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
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
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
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
        private System.Windows.Forms.RadioButton radioButton8;
        private System.Windows.Forms.DataGridView dataGridView_results;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.CheckBox chkUseCon3D;
        private System.Windows.Forms.RadioButton radioButton10;
        private System.Windows.Forms.RadioButton radioButton9;
        private System.Windows.Forms.CheckBox ckb_regionclose;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_scale;
        private System.Windows.Forms.Panel panel2;
        private ImageControl.HWndUnit hWndUnit1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown CloseCircleValue;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown OpenCircleValue;
        private System.Windows.Forms.RadioButton radioButton11;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView_resultspp;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox circRad;
    }
}
