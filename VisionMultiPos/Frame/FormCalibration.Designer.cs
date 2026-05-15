namespace Yoga.Frame
{
    partial class FormCalibration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCalibration));
            this.button_calib = new System.Windows.Forms.Button();
            this.button_save_CalibFile = new System.Windows.Forms.Button();
            this.button_do_calib = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.hWndUnit1 = new Yoga.ImageControl.HWndUnit();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button_calib
            // 
            this.button_calib.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_calib.Location = new System.Drawing.Point(1060, 164);
            this.button_calib.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button_calib.Name = "button_calib";
            this.button_calib.Size = new System.Drawing.Size(181, 82);
            this.button_calib.TabIndex = 111;
            this.button_calib.Text = "开始标定";
            this.button_calib.UseVisualStyleBackColor = true;
            this.button_calib.Click += new System.EventHandler(this.button_calib_Click);
            // 
            // button_save_CalibFile
            // 
            this.button_save_CalibFile.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_save_CalibFile.Location = new System.Drawing.Point(1060, 351);
            this.button_save_CalibFile.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button_save_CalibFile.Name = "button_save_CalibFile";
            this.button_save_CalibFile.Size = new System.Drawing.Size(181, 82);
            this.button_save_CalibFile.TabIndex = 111;
            this.button_save_CalibFile.Text = "保存标定文件";
            this.button_save_CalibFile.UseVisualStyleBackColor = true;
            this.button_save_CalibFile.Click += new System.EventHandler(this.button_save_CalibFile_Click);
            // 
            // button_do_calib
            // 
            this.button_do_calib.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_do_calib.Location = new System.Drawing.Point(1060, 257);
            this.button_do_calib.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button_do_calib.Name = "button_do_calib";
            this.button_do_calib.Size = new System.Drawing.Size(181, 82);
            this.button_do_calib.TabIndex = 112;
            this.button_do_calib.Text = "显示标定后图像";
            this.button_do_calib.UseVisualStyleBackColor = true;
            this.button_do_calib.Click += new System.EventHandler(this.button_do_calib_Click);
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "标定文件|*.tup;";
            // 
            // hWndUnit1
            // 
            this.hWndUnit1.BackColor = System.Drawing.SystemColors.Control;
            this.hWndUnit1.CameraMessage = null;
            this.hWndUnit1.Location = new System.Drawing.Point(1, -4);
            this.hWndUnit1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.hWndUnit1.Name = "hWndUnit1";
            this.hWndUnit1.Size = new System.Drawing.Size(1046, 821);
            this.hWndUnit1.TabIndex = 113;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.label1.Location = new System.Drawing.Point(1055, 107);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 21);
            this.label1.TabIndex = 114;
            this.label1.Text = "每格子像素:";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.textBox1.Location = new System.Drawing.Point(1148, 104);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(79, 29);
            this.textBox1.TabIndex = 115;
            // 
            // FormCalibration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 650);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.hWndUnit1);
            this.Controls.Add(this.button_do_calib);
            this.Controls.Add(this.button_save_CalibFile);
            this.Controls.Add(this.button_calib);
            this.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCalibration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "相机标定";
            this.Load += new System.EventHandler(this.FormCalibration_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button_calib;
        private System.Windows.Forms.Button button_save_CalibFile;
        private System.Windows.Forms.Button button_do_calib;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private ImageControl.HWndUnit hWndUnit1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
    }
}