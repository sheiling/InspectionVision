namespace Yoga.Tools
{
    partial class frmToolSetting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmToolSetting));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panelDgvTools = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(945, 620);
            this.panel1.TabIndex = 0;
            // 
            // panelDgvTools
            // 
            this.panelDgvTools.BackColor = System.Drawing.Color.Transparent;
            this.panelDgvTools.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDgvTools.Font = new System.Drawing.Font("微软雅黑", 8F);
            this.panelDgvTools.Location = new System.Drawing.Point(951, 2);
            this.panelDgvTools.Name = "panelDgvTools";
            this.panelDgvTools.Size = new System.Drawing.Size(184, 111);
            this.panelDgvTools.TabIndex = 94;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 14F);
            this.label1.ForeColor = System.Drawing.Color.DarkCyan;
            this.label1.Location = new System.Drawing.Point(949, 571);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(230, 31);
            this.label1.TabIndex = 95;
            this.label1.Text = "请添加一个算法工具";
            this.label1.Visible = false;
            // 
            // frmToolSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.ClientSize = new System.Drawing.Size(1350, 700);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panelDgvTools);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("宋体", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmToolSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "工具设置";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmToolSetting_FormClosing);
            this.Load += new System.EventHandler(this.frmToolSetting_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panelDgvTools;
        private System.Windows.Forms.Label label1;
    }
}