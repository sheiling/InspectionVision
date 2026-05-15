namespace Yoga.Units
{
    partial class CCDataUnit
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
            this.dataGridView_CCD_Result = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_ccd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rowX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.row_Y = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.row_R = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_CCD_Result)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView_CCD_Result
            // 
            this.dataGridView_CCD_Result.AllowUserToAddRows = false;
            this.dataGridView_CCD_Result.AllowUserToDeleteRows = false;
            this.dataGridView_CCD_Result.AllowUserToResizeRows = false;
            this.dataGridView_CCD_Result.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_CCD_Result.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView_CCD_Result.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_CCD_Result.ColumnHeadersHeight = 28;
            this.dataGridView_CCD_Result.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.Column_ccd,
            this.rowX,
            this.row_Y,
            this.row_R});
            this.dataGridView_CCD_Result.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.dataGridView_CCD_Result.Location = new System.Drawing.Point(2, 3);
            this.dataGridView_CCD_Result.MultiSelect = false;
            this.dataGridView_CCD_Result.Name = "dataGridView_CCD_Result";
            this.dataGridView_CCD_Result.ReadOnly = true;
            this.dataGridView_CCD_Result.RowHeadersVisible = false;
            this.dataGridView_CCD_Result.RowTemplate.Height = 21;
            this.dataGridView_CCD_Result.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_CCD_Result.Size = new System.Drawing.Size(478, 124);
            this.dataGridView_CCD_Result.TabIndex = 97;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.FillWeight = 65F;
            this.dataGridViewTextBoxColumn1.HeaderText = "工位";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column_ccd
            // 
            this.Column_ccd.FillWeight = 65F;
            this.Column_ccd.HeaderText = "CCD";
            this.Column_ccd.Name = "Column_ccd";
            this.Column_ccd.ReadOnly = true;
            // 
            // rowX
            // 
            this.rowX.HeaderText = "基准位置";
            this.rowX.Name = "rowX";
            this.rowX.ReadOnly = true;
            this.rowX.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // row_Y
            // 
            this.row_Y.HeaderText = "实际位置";
            this.row_Y.Name = "row_Y";
            this.row_Y.ReadOnly = true;
            // 
            // row_R
            // 
            this.row_R.HeaderText = "偏移量";
            this.row_R.Name = "row_R";
            this.row_R.ReadOnly = true;
            // 
            // CCDataUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridView_CCD_Result);
            this.Name = "CCDataUnit";
            this.Size = new System.Drawing.Size(492, 134);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_CCD_Result)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView_CCD_Result;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_ccd;
        private System.Windows.Forms.DataGridViewTextBoxColumn rowX;
        private System.Windows.Forms.DataGridViewTextBoxColumn row_Y;
        private System.Windows.Forms.DataGridViewTextBoxColumn row_R;
    }
}
