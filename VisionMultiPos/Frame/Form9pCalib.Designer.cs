namespace Yoga.Frame
{
    partial class Form9pCalib
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form9pCalib));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column_no = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.column_rx = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.column_ry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_px = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_py = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_do_calib = new System.Windows.Forms.Button();
            this.button_save_CalibFile = new System.Windows.Forms.Button();
            this.button_calib = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 28;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column_no,
            this.column_rx,
            this.column_ry,
            this.Column_px,
            this.Column_py});
            this.dataGridView1.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.dataGridView1.Location = new System.Drawing.Point(0, 3);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 21;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(432, 669);
            this.dataGridView1.TabIndex = 103;
            // 
            // Column_no
            // 
            this.Column_no.FillWeight = 30F;
            this.Column_no.HeaderText = "序号";
            this.Column_no.Name = "Column_no";
            this.Column_no.ReadOnly = true;
            // 
            // column_rx
            // 
            this.column_rx.HeaderText = "机械X";
            this.column_rx.Name = "column_rx";
            this.column_rx.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // column_ry
            // 
            this.column_ry.HeaderText = "机械Y";
            this.column_ry.Name = "column_ry";
            this.column_ry.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column_px
            // 
            this.Column_px.HeaderText = "图像X";
            this.Column_px.Name = "Column_px";
            // 
            // Column_py
            // 
            this.Column_py.HeaderText = "图像Y";
            this.Column_py.Name = "Column_py";
            // 
            // button_do_calib
            // 
            this.button_do_calib.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_do_calib.Location = new System.Drawing.Point(438, 171);
            this.button_do_calib.Name = "button_do_calib";
            this.button_do_calib.Size = new System.Drawing.Size(118, 51);
            this.button_do_calib.TabIndex = 115;
            this.button_do_calib.Text = "生成标定文件";
            this.button_do_calib.UseVisualStyleBackColor = true;
            this.button_do_calib.Click += new System.EventHandler(this.button_do_calib_Click);
            // 
            // button_save_CalibFile
            // 
            this.button_save_CalibFile.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_save_CalibFile.Location = new System.Drawing.Point(438, 231);
            this.button_save_CalibFile.Name = "button_save_CalibFile";
            this.button_save_CalibFile.Size = new System.Drawing.Size(118, 51);
            this.button_save_CalibFile.TabIndex = 113;
            this.button_save_CalibFile.Text = "保存标定文件";
            this.button_save_CalibFile.UseVisualStyleBackColor = true;
            this.button_save_CalibFile.Click += new System.EventHandler(this.button_save_CalibFile_Click);
            // 
            // button_calib
            // 
            this.button_calib.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_calib.Location = new System.Drawing.Point(438, 111);
            this.button_calib.Name = "button_calib";
            this.button_calib.Size = new System.Drawing.Size(118, 51);
            this.button_calib.TabIndex = 114;
            this.button_calib.Text = "开始标定";
            this.button_calib.UseVisualStyleBackColor = true;
            this.button_calib.Click += new System.EventHandler(this.button_calib_Click);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "标定文件|*.tup;";
            // 
            // timer1
            // 
            this.timer1.Interval = 200;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form9pCalib
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(559, 672);
            this.Controls.Add(this.button_do_calib);
            this.Controls.Add(this.button_save_CalibFile);
            this.Controls.Add(this.button_calib);
            this.Controls.Add(this.dataGridView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form9pCalib";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "九点标定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form9pCalib_FormClosing);
            this.Load += new System.EventHandler(this.Form9pCalib_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_no;
        private System.Windows.Forms.DataGridViewTextBoxColumn column_rx;
        private System.Windows.Forms.DataGridViewTextBoxColumn column_ry;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_px;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_py;
        private System.Windows.Forms.Button button_do_calib;
        private System.Windows.Forms.Button button_save_CalibFile;
        private System.Windows.Forms.Button button_calib;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Timer timer1;
    }
}