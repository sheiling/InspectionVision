namespace Yoga.Tools
{
    partial class ToolsSettingUnit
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
            this.lblToolsName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblToolsName
            // 
            this.lblToolsName.AutoSize = true;
            this.lblToolsName.Location = new System.Drawing.Point(4, 12);
            this.lblToolsName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblToolsName.Name = "lblToolsName";
            this.lblToolsName.Size = new System.Drawing.Size(67, 15);
            this.lblToolsName.TabIndex = 3;
            this.lblToolsName.Text = "工具名称";
            // 
            // ToolsSettingUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.Controls.Add(this.lblToolsName);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ToolsSettingUnit";
            this.Size = new System.Drawing.Size(627, 375);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblToolsName;
    }
}
