namespace Yoga.Tools.Matchings
{
    partial class MatchingsUnit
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.hWndUnit1 = new Yoga.ImageControl.HWndUnit();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageCreateModel = new System.Windows.Forms.TabPage();
            this.groupBoxCreateModel = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnLoadImg = new System.Windows.Forms.Button();
            this.TestModelButton = new System.Windows.Forms.Button();
            this.groupBoxCreateROI = new System.Windows.Forms.GroupBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView_results = new System.Windows.Forms.DataGridView();
            this.comboBox_model = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.mat2DMangerUnit1 = new Yoga.Tools.Mat2DMangerUnit();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.roiActUnit1 = new Yoga.ImageControl.ROIActUnit();
            this.tabControl.SuspendLayout();
            this.tabPageCreateModel.SuspendLayout();
            this.groupBoxCreateModel.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBoxCreateROI.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_results)).BeginInit();
            this.SuspendLayout();
            // 
            // hWndUnit1
            // 
            this.hWndUnit1.BackColor = System.Drawing.SystemColors.Control;
            this.hWndUnit1.CameraMessage = null;
            this.hWndUnit1.Location = new System.Drawing.Point(5, 39);
            this.hWndUnit1.Name = "hWndUnit1";
            this.hWndUnit1.Size = new System.Drawing.Size(468, 327);
            this.hWndUnit1.TabIndex = 81;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageCreateModel);
            this.tabControl.Location = new System.Drawing.Point(471, 10);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(504, 556);
            this.tabControl.TabIndex = 82;
            // 
            // tabPageCreateModel
            // 
            this.tabPageCreateModel.Controls.Add(this.groupBoxCreateModel);
            this.tabPageCreateModel.Location = new System.Drawing.Point(4, 22);
            this.tabPageCreateModel.Name = "tabPageCreateModel";
            this.tabPageCreateModel.Size = new System.Drawing.Size(496, 530);
            this.tabPageCreateModel.TabIndex = 0;
            this.tabPageCreateModel.Text = "  创建模型";
            // 
            // groupBoxCreateModel
            // 
            this.groupBoxCreateModel.Controls.Add(this.groupBox3);
            this.groupBoxCreateModel.Controls.Add(this.groupBoxCreateROI);
            this.groupBoxCreateModel.Location = new System.Drawing.Point(0, 0);
            this.groupBoxCreateModel.Name = "groupBoxCreateModel";
            this.groupBoxCreateModel.Size = new System.Drawing.Size(500, 527);
            this.groupBoxCreateModel.TabIndex = 55;
            this.groupBoxCreateModel.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnLoadImg);
            this.groupBox3.Controls.Add(this.TestModelButton);
            this.groupBox3.Location = new System.Drawing.Point(8, 409);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(328, 106);
            this.groupBox3.TabIndex = 78;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "图像";
            // 
            // btnLoadImg
            // 
            this.btnLoadImg.Location = new System.Drawing.Point(11, 56);
            this.btnLoadImg.Name = "btnLoadImg";
            this.btnLoadImg.Size = new System.Drawing.Size(135, 28);
            this.btnLoadImg.TabIndex = 4;
            this.btnLoadImg.Text = "加载图像...";
            // 
            // TestModelButton
            // 
            this.TestModelButton.Location = new System.Drawing.Point(11, 20);
            this.TestModelButton.Name = "TestModelButton";
            this.TestModelButton.Size = new System.Drawing.Size(135, 30);
            this.TestModelButton.TabIndex = 73;
            this.TestModelButton.Text = "测试图像";
            this.TestModelButton.Click += new System.EventHandler(this.TestModelButton_Click);
            // 
            // groupBoxCreateROI
            // 
            this.groupBoxCreateROI.Controls.Add(this.comboBox1);
            this.groupBoxCreateROI.Controls.Add(this.label2);
            this.groupBoxCreateROI.Controls.Add(this.panel1);
            this.groupBoxCreateROI.Controls.Add(this.mat2DMangerUnit1);
            this.groupBoxCreateROI.Location = new System.Drawing.Point(7, 11);
            this.groupBoxCreateROI.Name = "groupBoxCreateROI";
            this.groupBoxCreateROI.Size = new System.Drawing.Size(486, 392);
            this.groupBoxCreateROI.TabIndex = 77;
            this.groupBoxCreateROI.TabStop = false;
            this.groupBoxCreateROI.Text = "参数设置";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(244, 47);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 20);
            this.comboBox1.TabIndex = 110;
            this.comboBox1.Visible = false;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(168, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 36);
            this.label2.TabIndex = 109;
            this.label2.Text = "图形来源";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView_results);
            this.panel1.Controls.Add(this.comboBox_model);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(1, 108);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(479, 262);
            this.panel1.TabIndex = 21;
            // 
            // dataGridView_results
            // 
            this.dataGridView_results.AllowUserToAddRows = false;
            this.dataGridView_results.AllowUserToDeleteRows = false;
            this.dataGridView_results.AllowUserToResizeRows = false;
            this.dataGridView_results.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_results.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridView_results.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_results.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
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
            this.comboBox_model.Size = new System.Drawing.Size(121, 20);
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
            this.mat2DMangerUnit1.Location = new System.Drawing.Point(12, 18);
            this.mat2DMangerUnit1.Name = "mat2DMangerUnit1";
            this.mat2DMangerUnit1.Size = new System.Drawing.Size(208, 84);
            this.mat2DMangerUnit1.TabIndex = 20;
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(15, 373);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txtResult.Size = new System.Drawing.Size(234, 129);
            this.txtResult.TabIndex = 83;
            this.txtResult.Text = "结果";
            // 
            // roiActUnit1
            // 
            this.roiActUnit1.Location = new System.Drawing.Point(260, 369);
            this.roiActUnit1.Name = "roiActUnit1";
            this.roiActUnit1.RoiController = null;
            this.roiActUnit1.Size = new System.Drawing.Size(202, 155);
            this.roiActUnit1.TabIndex = 84;
            this.roiActUnit1.UseSearchRoi = true;
            // 
            // MatchingsUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.roiActUnit1);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.hWndUnit1);
            this.Name = "MatchingsUnit";
            this.Size = new System.Drawing.Size(966, 574);
            this.Load += new System.EventHandler(this.MatchingsUnit_Load);
            this.Controls.SetChildIndex(this.hWndUnit1, 0);
            this.Controls.SetChildIndex(this.tabControl, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.roiActUnit1, 0);
            this.tabControl.ResumeLayout(false);
            this.tabPageCreateModel.ResumeLayout(false);
            this.groupBoxCreateModel.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBoxCreateROI.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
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
    }
}
