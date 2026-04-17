namespace Yoga.Frame
{
    partial class frmRegistered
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
            this.tbSoftKey = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_machine_code = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // tbSoftKey
            // 
            this.tbSoftKey.Location = new System.Drawing.Point(104, 39);
            this.tbSoftKey.Name = "tbSoftKey";
            this.tbSoftKey.Size = new System.Drawing.Size(407, 21);
            this.tbSoftKey.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "注册码";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(217, 67);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "确定";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(44, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 6;
            this.label2.Text = "机器码";
            // 
            // textBox_machine_code
            // 
            this.textBox_machine_code.Location = new System.Drawing.Point(104, 12);
            this.textBox_machine_code.Name = "textBox_machine_code";
            this.textBox_machine_code.ReadOnly = true;
            this.textBox_machine_code.Size = new System.Drawing.Size(407, 21);
            this.textBox_machine_code.TabIndex = 5;
            // 
            // frmRegistered
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 102);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_machine_code);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbSoftKey);
            this.Name = "frmRegistered";
            this.Text = "软件注册";
            this.Load += new System.EventHandler(this.frmRegistered_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbSoftKey;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_machine_code;
    }
}