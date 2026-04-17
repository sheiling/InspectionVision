namespace Yoga.Frame
{
    partial class FormOffset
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormOffset));
            this.offset1 = new System.Windows.Forms.Label();
            this.Offset_X = new System.Windows.Forms.NumericUpDown();
            this.Offset_Y = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.Offset_R = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Offset_X)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Offset_Y)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Offset_R)).BeginInit();
            this.SuspendLayout();
            // 
            // offset1
            // 
            this.offset1.AutoSize = true;
            this.offset1.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.offset1.Location = new System.Drawing.Point(14, 34);
            this.offset1.Name = "offset1";
            this.offset1.Size = new System.Drawing.Size(60, 21);
            this.offset1.TabIndex = 0;
            this.offset1.Text = "X(mm)";
            // 
            // Offset_X
            // 
            this.Offset_X.DecimalPlaces = 2;
            this.Offset_X.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.Offset_X.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.Offset_X.Location = new System.Drawing.Point(83, 30);
            this.Offset_X.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Offset_X.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.Offset_X.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.Offset_X.Name = "Offset_X";
            this.Offset_X.Size = new System.Drawing.Size(80, 29);
            this.Offset_X.TabIndex = 45;
            this.Offset_X.Value = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.Offset_X.ValueChanged += new System.EventHandler(this.Offset_X_ValueChanged);
            // 
            // Offset_Y
            // 
            this.Offset_Y.DecimalPlaces = 2;
            this.Offset_Y.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.Offset_Y.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.Offset_Y.Location = new System.Drawing.Point(83, 84);
            this.Offset_Y.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Offset_Y.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.Offset_Y.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.Offset_Y.Name = "Offset_Y";
            this.Offset_Y.Size = new System.Drawing.Size(80, 29);
            this.Offset_Y.TabIndex = 47;
            this.Offset_Y.Value = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.Offset_Y.ValueChanged += new System.EventHandler(this.Offset_Y_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.label1.Location = new System.Drawing.Point(14, 88);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 21);
            this.label1.TabIndex = 46;
            this.label1.Text = "Y(mm)";
            // 
            // Offset_R
            // 
            this.Offset_R.DecimalPlaces = 2;
            this.Offset_R.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.Offset_R.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.Offset_R.Location = new System.Drawing.Point(83, 138);
            this.Offset_R.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Offset_R.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.Offset_R.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.Offset_R.Name = "Offset_R";
            this.Offset_R.Size = new System.Drawing.Size(80, 29);
            this.Offset_R.TabIndex = 51;
            this.Offset_R.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.Offset_R.ValueChanged += new System.EventHandler(this.Offset_Z_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.label3.Location = new System.Drawing.Point(14, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 21);
            this.label3.TabIndex = 50;
            this.label3.Text = "θ(°)";
            // 
            // FormOffset
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(213, 207);
            this.Controls.Add(this.Offset_R);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Offset_Y);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Offset_X);
            this.Controls.Add(this.offset1);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormOffset";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "位置补偿";
            ((System.ComponentModel.ISupportInitialize)(this.Offset_X)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Offset_Y)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Offset_R)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label offset1;
        private System.Windows.Forms.NumericUpDown Offset_X;
        private System.Windows.Forms.NumericUpDown Offset_Y;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown Offset_R;
        private System.Windows.Forms.Label label3;
    }
}