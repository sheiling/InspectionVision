namespace Yoga.Tools.Calib9Point
{
    partial class Calib9PointToolUnit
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
            this.openFileDialog2 = new System.Windows.Forms.OpenFileDialog();
            this.btnMatchingSetting = new System.Windows.Forms.Button();
            this.btnCalib = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnMetrologySetting = new System.Windows.Forms.Button();
            this.dgvRealPos = new System.Windows.Forms.DataGridView();
            this.btnSaveResult = new System.Windows.Forms.Button();
            this.saveResultDialog = new System.Windows.Forms.SaveFileDialog();
            this.TestModelButton = new System.Windows.Forms.Button();
            this.btnLoadImg = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPageTestModel = new System.Windows.Forms.TabPage();
            this.textBox_gap_Y = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_gap_X = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_Y = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_X = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewMessage = new System.Windows.Forms.DataGridView();
            this.column_rx = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.column_ry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_px = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_py = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_FindMark = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealPos)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPageTestModel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMessage)).BeginInit();
            this.SuspendLayout();
            // 
            // hWndUnit1
            // 
            this.hWndUnit1.BackColor = System.Drawing.SystemColors.Control;
            this.hWndUnit1.CameraMessage = null;
            this.hWndUnit1.Location = new System.Drawing.Point(5, 47);
            this.hWndUnit1.Name = "hWndUnit1";
            this.hWndUnit1.Size = new System.Drawing.Size(543, 386);
            this.hWndUnit1.TabIndex = 0;
            // 
            // openFileDialog2
            // 
            this.openFileDialog2.Filter = "图像文件 |*.bmp;*.png;*.tif;*.jpg|all files (*.*)|*.*";
            this.openFileDialog2.Multiselect = true;
            // 
            // btnMatchingSetting
            // 
            this.btnMatchingSetting.Location = new System.Drawing.Point(368, 493);
            this.btnMatchingSetting.Name = "btnMatchingSetting";
            this.btnMatchingSetting.Size = new System.Drawing.Size(135, 28);
            this.btnMatchingSetting.TabIndex = 74;
            this.btnMatchingSetting.Text = "模板匹配设置";
            this.btnMatchingSetting.Click += new System.EventHandler(this.btnMatchingSetting_Click);
            // 
            // btnCalib
            // 
            this.btnCalib.Location = new System.Drawing.Point(652, 405);
            this.btnCalib.Name = "btnCalib";
            this.btnCalib.Size = new System.Drawing.Size(135, 28);
            this.btnCalib.TabIndex = 80;
            this.btnCalib.Text = "标定";
            this.btnCalib.Click += new System.EventHandler(this.btnCalib_Click);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(22, 493);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.txtResult.Size = new System.Drawing.Size(257, 126);
            this.txtResult.TabIndex = 81;
            this.txtResult.Text = "结果";
            // 
            // btnMetrologySetting
            // 
            this.btnMetrologySetting.Location = new System.Drawing.Point(368, 552);
            this.btnMetrologySetting.Name = "btnMetrologySetting";
            this.btnMetrologySetting.Size = new System.Drawing.Size(135, 28);
            this.btnMetrologySetting.TabIndex = 82;
            this.btnMetrologySetting.Text = "模板圆拟合设置";
            this.btnMetrologySetting.Click += new System.EventHandler(this.btnMetrologySetting_Click);
            // 
            // dgvRealPos
            // 
            this.dgvRealPos.AllowUserToAddRows = false;
            this.dgvRealPos.AllowUserToResizeColumns = false;
            this.dgvRealPos.AllowUserToResizeRows = false;
            this.dgvRealPos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRealPos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRealPos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRealPos.Location = new System.Drawing.Point(6, 33);
            this.dgvRealPos.MultiSelect = false;
            this.dgvRealPos.Name = "dgvRealPos";
            this.dgvRealPos.RowTemplate.Height = 20;
            this.dgvRealPos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvRealPos.Size = new System.Drawing.Size(253, 258);
            this.dgvRealPos.TabIndex = 83;
            this.dgvRealPos.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dgvRealPos_RowStateChanged);
            // 
            // btnSaveResult
            // 
            this.btnSaveResult.Location = new System.Drawing.Point(812, 405);
            this.btnSaveResult.Name = "btnSaveResult";
            this.btnSaveResult.Size = new System.Drawing.Size(135, 28);
            this.btnSaveResult.TabIndex = 84;
            this.btnSaveResult.Text = "结果导出";
            this.btnSaveResult.Click += new System.EventHandler(this.btnSaveResult_Click);
            // 
            // saveResultDialog
            // 
            this.saveResultDialog.Filter = "结果文件|*.csv;";
            // 
            // TestModelButton
            // 
            this.TestModelButton.Location = new System.Drawing.Point(286, 543);
            this.TestModelButton.Name = "TestModelButton";
            this.TestModelButton.Size = new System.Drawing.Size(76, 28);
            this.TestModelButton.TabIndex = 73;
            this.TestModelButton.Text = "测试图像";
            this.TestModelButton.Click += new System.EventHandler(this.TestModelButton_Click);
            // 
            // btnLoadImg
            // 
            this.btnLoadImg.Location = new System.Drawing.Point(285, 504);
            this.btnLoadImg.Name = "btnLoadImg";
            this.btnLoadImg.Size = new System.Drawing.Size(77, 28);
            this.btnLoadImg.TabIndex = 4;
            this.btnLoadImg.Text = "加载图像...";
            this.btnLoadImg.Click += new System.EventHandler(this.btnLoadImg_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPageTestModel);
            this.tabControl1.Location = new System.Drawing.Point(576, 43);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(607, 356);
            this.tabControl1.TabIndex = 85;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage1.Controls.Add(this.dgvRealPos);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(599, 330);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "CCD在顶部";
            // 
            // tabPageTestModel
            // 
            this.tabPageTestModel.Controls.Add(this.textBox_gap_Y);
            this.tabPageTestModel.Controls.Add(this.label4);
            this.tabPageTestModel.Controls.Add(this.textBox_gap_X);
            this.tabPageTestModel.Controls.Add(this.label3);
            this.tabPageTestModel.Controls.Add(this.textBox_Y);
            this.tabPageTestModel.Controls.Add(this.label2);
            this.tabPageTestModel.Controls.Add(this.textBox_X);
            this.tabPageTestModel.Controls.Add(this.label1);
            this.tabPageTestModel.Controls.Add(this.dataGridViewMessage);
            this.tabPageTestModel.Location = new System.Drawing.Point(4, 22);
            this.tabPageTestModel.Name = "tabPageTestModel";
            this.tabPageTestModel.Size = new System.Drawing.Size(595, 330);
            this.tabPageTestModel.TabIndex = 1;
            this.tabPageTestModel.Text = "CCD在底部";
            // 
            // textBox_gap_Y
            // 
            this.textBox_gap_Y.Location = new System.Drawing.Point(511, 114);
            this.textBox_gap_Y.Name = "textBox_gap_Y";
            this.textBox_gap_Y.Size = new System.Drawing.Size(72, 21);
            this.textBox_gap_Y.TabIndex = 101;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(461, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 12);
            this.label4.TabIndex = 100;
            this.label4.Text = "列间距:";
            // 
            // textBox_gap_X
            // 
            this.textBox_gap_X.Location = new System.Drawing.Point(511, 83);
            this.textBox_gap_X.Name = "textBox_gap_X";
            this.textBox_gap_X.Size = new System.Drawing.Size(72, 21);
            this.textBox_gap_X.TabIndex = 99;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(461, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 12);
            this.label3.TabIndex = 98;
            this.label3.Text = "行间距:";
            // 
            // textBox_Y
            // 
            this.textBox_Y.Location = new System.Drawing.Point(511, 52);
            this.textBox_Y.Name = "textBox_Y";
            this.textBox_Y.Size = new System.Drawing.Size(72, 21);
            this.textBox_Y.TabIndex = 97;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(461, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 96;
            this.label2.Text = "列数:";
            // 
            // textBox_X
            // 
            this.textBox_X.Location = new System.Drawing.Point(511, 21);
            this.textBox_X.Name = "textBox_X";
            this.textBox_X.Size = new System.Drawing.Size(72, 21);
            this.textBox_X.TabIndex = 95;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(461, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 12);
            this.label1.TabIndex = 94;
            this.label1.Text = "行数:";
            // 
            // dataGridViewMessage
            // 
            this.dataGridViewMessage.AllowUserToAddRows = false;
            this.dataGridViewMessage.AllowUserToDeleteRows = false;
            this.dataGridViewMessage.AllowUserToResizeRows = false;
            this.dataGridViewMessage.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMessage.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewMessage.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridViewMessage.ColumnHeadersHeight = 28;
            this.dataGridViewMessage.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.column_rx,
            this.column_ry,
            this.Column_px,
            this.Column_py});
            this.dataGridViewMessage.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.dataGridViewMessage.Location = new System.Drawing.Point(3, 13);
            this.dataGridViewMessage.MultiSelect = false;
            this.dataGridViewMessage.Name = "dataGridViewMessage";
            this.dataGridViewMessage.ReadOnly = true;
            this.dataGridViewMessage.RowHeadersVisible = false;
            this.dataGridViewMessage.RowTemplate.Height = 21;
            this.dataGridViewMessage.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMessage.Size = new System.Drawing.Size(452, 245);
            this.dataGridViewMessage.TabIndex = 93;
            // 
            // column_rx
            // 
            this.column_rx.HeaderText = "机械X";
            this.column_rx.Name = "column_rx";
            this.column_rx.ReadOnly = true;
            this.column_rx.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // column_ry
            // 
            this.column_ry.HeaderText = "机械Y";
            this.column_ry.Name = "column_ry";
            this.column_ry.ReadOnly = true;
            this.column_ry.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column_px
            // 
            this.Column_px.HeaderText = "图像X";
            this.Column_px.Name = "Column_px";
            this.Column_px.ReadOnly = true;
            // 
            // Column_py
            // 
            this.Column_py.HeaderText = "图像Y";
            this.Column_py.Name = "Column_py";
            this.Column_py.ReadOnly = true;
            // 
            // button_FindMark
            // 
            this.button_FindMark.Location = new System.Drawing.Point(509, 506);
            this.button_FindMark.Name = "button_FindMark";
            this.button_FindMark.Size = new System.Drawing.Size(135, 28);
            this.button_FindMark.TabIndex = 74;
            this.button_FindMark.Text = "几何查找设置";
            this.button_FindMark.Click += new System.EventHandler(this.button_FindMark_Click);
            // 
            // Calib9PointToolUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.TestModelButton);
            this.Controls.Add(this.btnLoadImg);
            this.Controls.Add(this.btnSaveResult);
            this.Controls.Add(this.btnMetrologySetting);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnCalib);
            this.Controls.Add(this.button_FindMark);
            this.Controls.Add(this.btnMatchingSetting);
            this.Controls.Add(this.hWndUnit1);
            this.Name = "Calib9PointToolUnit";
            this.Size = new System.Drawing.Size(1212, 633);
            this.Controls.SetChildIndex(this.hWndUnit1, 0);
            this.Controls.SetChildIndex(this.btnMatchingSetting, 0);
            this.Controls.SetChildIndex(this.button_FindMark, 0);
            this.Controls.SetChildIndex(this.btnCalib, 0);
            this.Controls.SetChildIndex(this.txtResult, 0);
            this.Controls.SetChildIndex(this.btnMetrologySetting, 0);
            this.Controls.SetChildIndex(this.btnSaveResult, 0);
            this.Controls.SetChildIndex(this.btnLoadImg, 0);
            this.Controls.SetChildIndex(this.TestModelButton, 0);
            this.Controls.SetChildIndex(this.tabControl1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealPos)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPageTestModel.ResumeLayout(false);
            this.tabPageTestModel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMessage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ImageControl.HWndUnit hWndUnit1;
        private System.Windows.Forms.OpenFileDialog openFileDialog2;
        private System.Windows.Forms.Button btnMatchingSetting;
        private System.Windows.Forms.Button btnCalib;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnMetrologySetting;
        private System.Windows.Forms.DataGridView dgvRealPos;
        private System.Windows.Forms.Button btnSaveResult;
        private System.Windows.Forms.SaveFileDialog saveResultDialog;
        private System.Windows.Forms.Button TestModelButton;
        private System.Windows.Forms.Button btnLoadImg;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPageTestModel;
        private System.Windows.Forms.Button button_FindMark;
        private System.Windows.Forms.DataGridView dataGridViewMessage;
        private System.Windows.Forms.DataGridViewTextBoxColumn column_rx;
        private System.Windows.Forms.DataGridViewTextBoxColumn column_ry;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_px;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_py;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_X;
        private System.Windows.Forms.TextBox textBox_Y;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_gap_Y;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_gap_X;
        private System.Windows.Forms.Label label3;
    }
}
