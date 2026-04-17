namespace Yoga.Tools.Script
{
    partial class ScriptToolUnit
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
            this.lstAllVariable = new System.Windows.Forms.ListView();
            this.btnAddVariable = new System.Windows.Forms.Button();
            this.btnSubVariable = new System.Windows.Forms.Button();
            this.lstUseVariable = new System.Windows.Forms.ListView();
            this.btnEditScript = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstAllVariable
            // 
            this.lstAllVariable.Location = new System.Drawing.Point(23, 25);
            this.lstAllVariable.Name = "lstAllVariable";
            this.lstAllVariable.Size = new System.Drawing.Size(160, 135);
            this.lstAllVariable.TabIndex = 4;
            this.lstAllVariable.UseCompatibleStateImageBehavior = false;
            // 
            // btnAddVariable
            // 
            this.btnAddVariable.Location = new System.Drawing.Point(291, 58);
            this.btnAddVariable.Name = "btnAddVariable";
            this.btnAddVariable.Size = new System.Drawing.Size(75, 23);
            this.btnAddVariable.TabIndex = 5;
            this.btnAddVariable.Text = ">>";
            this.btnAddVariable.UseVisualStyleBackColor = true;
            this.btnAddVariable.Click += new System.EventHandler(this.btnAddVariable_Click);
            // 
            // btnSubVariable
            // 
            this.btnSubVariable.Location = new System.Drawing.Point(291, 116);
            this.btnSubVariable.Name = "btnSubVariable";
            this.btnSubVariable.Size = new System.Drawing.Size(75, 23);
            this.btnSubVariable.TabIndex = 6;
            this.btnSubVariable.Text = "<<";
            this.btnSubVariable.UseVisualStyleBackColor = true;
            this.btnSubVariable.Click += new System.EventHandler(this.btnSubVariable_Click);
            // 
            // lstUseVariable
            // 
            this.lstUseVariable.Location = new System.Drawing.Point(17, 25);
            this.lstUseVariable.Name = "lstUseVariable";
            this.lstUseVariable.Size = new System.Drawing.Size(160, 205);
            this.lstUseVariable.TabIndex = 7;
            this.lstUseVariable.UseCompatibleStateImageBehavior = false;
            // 
            // btnEditScript
            // 
            this.btnEditScript.Location = new System.Drawing.Point(291, 311);
            this.btnEditScript.Name = "btnEditScript";
            this.btnEditScript.Size = new System.Drawing.Size(75, 23);
            this.btnEditScript.TabIndex = 8;
            this.btnEditScript.Text = "编辑脚本";
            this.btnEditScript.UseVisualStyleBackColor = true;
            this.btnEditScript.Click += new System.EventHandler(this.btnEditScript_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lstAllVariable);
            this.groupBox1.Location = new System.Drawing.Point(61, 33);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 193);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "工具变量";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lstUseVariable);
            this.groupBox2.Location = new System.Drawing.Point(389, 33);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(195, 258);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "脚本使用变量";
            // 
            // ScriptToolUnit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnEditScript);
            this.Controls.Add(this.btnSubVariable);
            this.Controls.Add(this.btnAddVariable);
            this.Name = "ScriptToolUnit";
            this.Size = new System.Drawing.Size(672, 442);
            this.Controls.SetChildIndex(this.btnAddVariable, 0);
            this.Controls.SetChildIndex(this.btnSubVariable, 0);
            this.Controls.SetChildIndex(this.btnEditScript, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.groupBox2, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lstAllVariable;
        private System.Windows.Forms.Button btnAddVariable;
        private System.Windows.Forms.Button btnSubVariable;
        private System.Windows.Forms.ListView lstUseVariable;
        private System.Windows.Forms.Button btnEditScript;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}
