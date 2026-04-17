namespace Yoga.Tools
{
    partial class frmToolSelect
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmToolSelect));
            this.lsbxTools = new System.Windows.Forms.ListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lsbxTools
            // 
            this.lsbxTools.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.lsbxTools.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.lsbxTools.FormattingEnabled = true;
            this.lsbxTools.ItemHeight = 27;
            this.lsbxTools.Location = new System.Drawing.Point(0, 0);
            this.lsbxTools.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lsbxTools.Name = "lsbxTools";
            this.lsbxTools.Size = new System.Drawing.Size(256, 436);
            this.lsbxTools.TabIndex = 1;
            this.lsbxTools.SelectedIndexChanged += new System.EventHandler(this.lsbxTools_SelectedIndexChanged);
            this.lsbxTools.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsbxTools_MouseDoubleClick);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button1.Location = new System.Drawing.Point(56, 460);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(123, 36);
            this.button1.TabIndex = 3;
            this.button1.Text = "退 出";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmToolSelect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.ClientSize = new System.Drawing.Size(257, 502);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lsbxTools);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmToolSelect";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "工具选择";
            this.Load += new System.EventHandler(this.frmToolSelect_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lsbxTools;
        private System.Windows.Forms.Button button1;
    }
}