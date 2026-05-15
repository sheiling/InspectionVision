namespace Yoga.Tools.NutHeight
{
    partial class NutHeightUnit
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.hWndUnit1 = new Yoga.ImageControl.HWndUnit();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageCreateModel = new System.Windows.Forms.TabPage();
            this.groupBoxCreateModel = new System.Windows.Forms.GroupBox();
            this.groupBoxCreateROI = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridView_resultsST = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnLoadImg = new System.Windows.Forms.Button();
            this.TestModelButton = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.highTail = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.circRad = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dataGridView_results = new System.Windows.Forms.DataGridView();
            this.comboBox_model = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.mat2DMangerUnit1 = new Yoga.Tools.Mat2DMangerUnit();
            this.chkUseCon3D = new System.Windows.Forms.CheckBox();
            this.roiActUnit1 = new Yoga.ImageControl.ROIActUnit();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.bossRad = new System.Windows.Forms.TextBox();
            this.tabControl.SuspendLayout();
            this.tabPageCreateModel.SuspendLayout();
            this.groupBoxCreateModel.SuspendLayout();
            this.groupBoxCreateROI.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_resultsST)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_results)).BeginInit();
            this.SuspendLayout();
            // 
            // hWndUnit1
            // 
            this.hWndUnit1.BackColor = System.Drawing.SystemColors.Control;
            this.hWndUnit1.CameraMessage = null;
            this.hWndUnit1.Location = new System.Drawing.Point(5, 39);
            this.hWndUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.hWndUnit1.Name = "hWndUnit1";
            this.hWndUnit1.Size = new System.Drawing.Size(468, 494);
            this.hWndUnit1.TabIndex = 81;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageCreateModel);
            this.tabControl.Location = new System.Drawing.Point(471, 10);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(504, 683);
            this.tabControl.TabIndex = 82;
            // 
            // tabPageCreateModel
            // 
            this.tabPageCreateModel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tabPageCreateModel.Controls.Add(this.groupBoxCreateModel);
            this.tabPageCreateModel.Location = new System.Drawing.Point(4, 22);
            this.tabPageCreateModel.Name = "tabPageCreateModel";
            this.tabPageCreateModel.Size = new System.Drawing.Size(496, 657);
            this.tabPageCreateModel.TabIndex = 0;
            this.tabPageCreateModel.Text = "  创建模型";
            // 
            // groupBoxCreateModel
            // 
            this.groupBoxCreateModel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.groupBoxCreateModel.Controls.Add(this.groupBoxCreateROI);
            this.groupBoxCreateModel.Location = new System.Drawing.Point(0, 0);
            this.groupBoxCreateModel.Name = "groupBoxCreateModel";
            this.groupBoxCreateModel.Size = new System.Drawing.Size(500, 657);
            this.groupBoxCreateModel.TabIndex = 55;
            this.groupBoxCreateModel.TabStop = false;
            // 
            // groupBoxCreateROI
            // 
            this.groupBoxCreateROI.Controls.Add(this.bossRad);
            this.groupBoxCreateROI.Controls.Add(this.label6);
            this.groupBoxCreateROI.Controls.Add(this.label3);
            this.groupBoxCreateROI.Controls.Add(this.dataGridView_resultsST);
            this.groupBoxCreateROI.Controls.Add(this.groupBox3);
            this.groupBoxCreateROI.Controls.Add(this.button1);
            this.groupBoxCreateROI.Controls.Add(this.comboBox1);
            this.groupBoxCreateROI.Controls.Add(this.label2);
            this.groupBoxCreateROI.Controls.Add(this.panel1);
            this.groupBoxCreateROI.Controls.Add(this.mat2DMangerUnit1);
            this.groupBoxCreateROI.Location = new System.Drawing.Point(7, 11);
            this.groupBoxCreateROI.Name = "groupBoxCreateROI";
            this.groupBoxCreateROI.Size = new System.Drawing.Size(486, 639);
            this.groupBoxCreateROI.TabIndex = 77;
            this.groupBoxCreateROI.TabStop = false;
            this.groupBoxCreateROI.Text = "参数设置";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(10, 373);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 36);
            this.label3.TabIndex = 113;
            this.label3.Text = "基准点";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dataGridView_resultsST
            // 
            this.dataGridView_resultsST.AllowUserToAddRows = false;
            this.dataGridView_resultsST.AllowUserToDeleteRows = false;
            this.dataGridView_resultsST.AllowUserToResizeRows = false;
            this.dataGridView_resultsST.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_resultsST.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
            this.dataGridView_resultsST.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_resultsST.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView_resultsST.ColumnHeadersHeight = 22;
            this.dataGridView_resultsST.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.dataGridView_resultsST.GridColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dataGridView_resultsST.Location = new System.Drawing.Point(4, 412);
            this.dataGridView_resultsST.MultiSelect = false;
            this.dataGridView_resultsST.Name = "dataGridView_resultsST";
            this.dataGridView_resultsST.RowHeadersVisible = false;
            this.dataGridView_resultsST.RowTemplate.Height = 18;
            this.dataGridView_resultsST.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_resultsST.Size = new System.Drawing.Size(473, 221);
            this.dataGridView_resultsST.TabIndex = 112;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnLoadImg);
            this.groupBox3.Controls.Add(this.TestModelButton);
            this.groupBox3.Location = new System.Drawing.Point(215, 11);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(139, 90);
            this.groupBox3.TabIndex = 78;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "图像";
            // 
            // btnLoadImg
            // 
            this.btnLoadImg.Location = new System.Drawing.Point(11, 56);
            this.btnLoadImg.Name = "btnLoadImg";
            this.btnLoadImg.Size = new System.Drawing.Size(105, 28);
            this.btnLoadImg.TabIndex = 4;
            this.btnLoadImg.Text = "加载图像...";
            // 
            // TestModelButton
            // 
            this.TestModelButton.Location = new System.Drawing.Point(11, 20);
            this.TestModelButton.Name = "TestModelButton";
            this.TestModelButton.Size = new System.Drawing.Size(105, 30);
            this.TestModelButton.TabIndex = 73;
            this.TestModelButton.Text = "测试图像";
            this.TestModelButton.Click += new System.EventHandler(this.TestModelButton_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(85, 376);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(85, 30);
            this.button1.TabIndex = 111;
            this.button1.Text = "设置基准点";
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(414, 31);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(66, 20);
            this.comboBox1.TabIndex = 110;
            this.comboBox1.Visible = false;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(360, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 36);
            this.label2.TabIndex = 109;
            this.label2.Text = "图形来源";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.highTail);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.circRad);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.dataGridView_results);
            this.panel1.Controls.Add(this.comboBox_model);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(1, 108);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(479, 262);
            this.panel1.TabIndex = 21;
            // 
            // highTail
            // 
            this.highTail.Location = new System.Drawing.Point(384, 9);
            this.highTail.Name = "highTail";
            this.highTail.Size = new System.Drawing.Size(69, 21);
            this.highTail.TabIndex = 112;
            this.highTail.Text = "0.25";
            this.highTail.TextChanged += new System.EventHandler(this.highTail_TextChanged);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(341, 3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 32);
            this.label5.TabIndex = 111;
            this.label5.Text = "高尾部";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // circRad
            // 
            this.circRad.Location = new System.Drawing.Point(249, 9);
            this.circRad.Name = "circRad";
            this.circRad.Size = new System.Drawing.Size(69, 21);
            this.circRad.TabIndex = 110;
            this.circRad.Text = "35";
            this.circRad.TextChanged += new System.EventHandler(this.circRad_TextChanged);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(193, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 32);
            this.label4.TabIndex = 109;
            this.label4.Text = "螺母半径";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dataGridView_results
            // 
            this.dataGridView_results.AllowUserToAddRows = false;
            this.dataGridView_results.AllowUserToDeleteRows = false;
            this.dataGridView_results.AllowUserToResizeRows = false;
            this.dataGridView_results.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_results.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
            this.dataGridView_results.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_results.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridView_results.ColumnHeadersHeight = 22;
            this.dataGridView_results.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.dataGridView_results.GridColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.dataGridView_results.Location = new System.Drawing.Point(3, 36);
            this.dataGridView_results.MultiSelect = false;
            this.dataGridView_results.Name = "dataGridView_results";
            this.dataGridView_results.RowHeadersVisible = false;
            this.dataGridView_results.RowTemplate.Height = 18;
            this.dataGridView_results.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_results.Size = new System.Drawing.Size(473, 221);
            this.dataGridView_results.TabIndex = 108;
            // 
            // comboBox_model
            // 
            this.comboBox_model.FormattingEnabled = true;
            this.comboBox_model.Location = new System.Drawing.Point(84, 10);
            this.comboBox_model.Name = "comboBox_model";
            this.comboBox_model.Size = new System.Drawing.Size(85, 20);
            this.comboBox_model.TabIndex = 107;
            this.comboBox_model.SelectedIndexChanged += new System.EventHandler(this.comboBox_model_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(8, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 36);
            this.label1.TabIndex = 106;
            this.label1.Text = "模板来源";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // mat2DMangerUnit1
            // 
            this.mat2DMangerUnit1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.mat2DMangerUnit1.Location = new System.Drawing.Point(12, 18);
            this.mat2DMangerUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.mat2DMangerUnit1.Name = "mat2DMangerUnit1";
            this.mat2DMangerUnit1.Size = new System.Drawing.Size(208, 84);
            this.mat2DMangerUnit1.TabIndex = 20;
            // 
            // chkUseCon3D
            // 
            this.chkUseCon3D.AutoSize = true;
            this.chkUseCon3D.Location = new System.Drawing.Point(221, 542);
            this.chkUseCon3D.Name = "chkUseCon3D";
            this.chkUseCon3D.Size = new System.Drawing.Size(96, 16);
            this.chkUseCon3D.TabIndex = 92;
            this.chkUseCon3D.Text = "使用3D转换图";
            this.chkUseCon3D.UseVisualStyleBackColor = true;
            this.chkUseCon3D.CheckedChanged += new System.EventHandler(this.chkUseCon3D_CheckedChanged);
            // 
            // roiActUnit1
            // 
            this.roiActUnit1.Location = new System.Drawing.Point(5, 534);
            this.roiActUnit1.Margin = new System.Windows.Forms.Padding(4);
            this.roiActUnit1.Name = "roiActUnit1";
            this.roiActUnit1.RoiController = null;
            this.roiActUnit1.Size = new System.Drawing.Size(202, 155);
            this.roiActUnit1.TabIndex = 84;
            this.roiActUnit1.UseSearchRoi = true;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(214, 585);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txtResult.Size = new System.Drawing.Size(234, 90);
            this.txtResult.TabIndex = 83;
            this.txtResult.Text = "结果";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(342, 542);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(105, 30);
            this.button2.TabIndex = 93;
            this.button2.Text = "测试模板";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(194, 375);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 32);
            this.label6.TabIndex = 114;
            this.label6.Text = "BOSS半径";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bossRad
            // 
            this.bossRad.Location = new System.Drawing.Point(250, 382);
            this.bossRad.Name = "bossRad";
            this.bossRad.Size = new System.Drawing.Size(69, 21);
            this.bossRad.TabIndex = 115;
            this.bossRad.Text = "35";
            this.bossRad.TextChanged += new System.EventHandler(this.bossRad_TextChanged);
            // 
            // NutHeightUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button2);
            this.Controls.Add(this.chkUseCon3D);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.roiActUnit1);
            this.Controls.Add(this.hWndUnit1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "NutHeightUnit";
            this.Size = new System.Drawing.Size(989, 693);
            this.Load += new System.EventHandler(this.MatchingsUnit_Load);
            this.Controls.SetChildIndex(this.hWndUnit1, 0);
            this.Controls.SetChildIndex(this.roiActUnit1, 0);
            this.Controls.SetChildIndex(this.tabControl, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.chkUseCon3D, 0);
            this.Controls.SetChildIndex(this.button2, 0);
            this.tabControl.ResumeLayout(false);
            this.tabPageCreateModel.ResumeLayout(false);
            this.groupBoxCreateModel.ResumeLayout(false);
            this.groupBoxCreateROI.ResumeLayout(false);
            this.groupBoxCreateROI.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_resultsST)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_results)).EndInit();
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
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox_model;
        private System.Windows.Forms.TextBox txtResult;
        private ImageControl.ROIActUnit roiActUnit1;
        private System.Windows.Forms.DataGridView dataGridView_results;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkUseCon3D;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dataGridView_resultsST;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox circRad;
        private System.Windows.Forms.TextBox highTail;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox bossRad;
        private System.Windows.Forms.Label label6;
    }
}
