namespace Yoga.Units
{
    partial class DockUnit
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
            this.components = new System.ComponentModel.Container();
            this.Label_Version = new System.Windows.Forms.Label();
            this.Clock = new System.Windows.Forms.Timer(this.components);
            this.btnLogin = new System.Windows.Forms.Button();
            this.Btn_Automation = new System.Windows.Forms.Button();
            this.Btn_START_RUN = new System.Windows.Forms.Button();
            this.Btn_Quit = new System.Windows.Forms.Button();
            this.btnStopRun = new System.Windows.Forms.Button();
            this.btnSoftKeyBoard = new System.Windows.Forms.Button();
            this.timerLogin = new System.Windows.Forms.Timer(this.components);
            this.button_CtrlCard = new System.Windows.Forms.Button();
            this.button_RESET_RUN = new System.Windows.Forms.Button();
            this.button_data_DEL_ALL = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Label_Version
            // 
            this.Label_Version.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Label_Version.AutoSize = true;
            this.Label_Version.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label_Version.Location = new System.Drawing.Point(-1, 678);
            this.Label_Version.Name = "Label_Version";
            this.Label_Version.Size = new System.Drawing.Size(48, 20);
            this.Label_Version.TabIndex = 16;
            this.Label_Version.Text = "V1.0.0";
            // 
            // Clock
            // 
            this.Clock.Interval = 1000;
            this.Clock.Tick += new System.EventHandler(this.Clock_Tick);
            // 
            // btnLogin
            // 
            this.btnLogin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnLogin.FlatAppearance.BorderSize = 2;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnLogin.Location = new System.Drawing.Point(1, 5);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(160, 55);
            this.btnLogin.TabIndex = 18;
            this.btnLogin.Text = "用户登录";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // Btn_Automation
            // 
            this.Btn_Automation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Automation.BackColor = System.Drawing.SystemColors.Control;
            this.Btn_Automation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Automation.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.Btn_Automation.FlatAppearance.BorderSize = 2;
            this.Btn_Automation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Automation.Font = new System.Drawing.Font("微软雅黑", 14.25F);
            this.Btn_Automation.Location = new System.Drawing.Point(1, 66);
            this.Btn_Automation.Name = "Btn_Automation";
            this.Btn_Automation.Size = new System.Drawing.Size(160, 55);
            this.Btn_Automation.TabIndex = 21;
            this.Btn_Automation.Text = "运行画面";
            this.Btn_Automation.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.Btn_Automation.UseVisualStyleBackColor = false;
            this.Btn_Automation.Click += new System.EventHandler(this.Btn_Automation_Click);
            // 
            // Btn_START_RUN
            // 
            this.Btn_START_RUN.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_START_RUN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_START_RUN.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.Btn_START_RUN.FlatAppearance.BorderSize = 2;
            this.Btn_START_RUN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_START_RUN.Font = new System.Drawing.Font("微软雅黑", 14.25F);
            this.Btn_START_RUN.Location = new System.Drawing.Point(1, 127);
            this.Btn_START_RUN.Name = "Btn_START_RUN";
            this.Btn_START_RUN.Size = new System.Drawing.Size(160, 55);
            this.Btn_START_RUN.TabIndex = 10;
            this.Btn_START_RUN.Text = "运行";
            this.Btn_START_RUN.UseVisualStyleBackColor = true;
            this.Btn_START_RUN.Click += new System.EventHandler(this.Btn_START_RUN_Click);
            // 
            // Btn_Quit
            // 
            this.Btn_Quit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Quit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Btn_Quit.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.Btn_Quit.FlatAppearance.BorderSize = 2;
            this.Btn_Quit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Quit.Font = new System.Drawing.Font("微软雅黑", 14.25F);
            this.Btn_Quit.Location = new System.Drawing.Point(1, 432);
            this.Btn_Quit.Name = "Btn_Quit";
            this.Btn_Quit.Size = new System.Drawing.Size(160, 55);
            this.Btn_Quit.TabIndex = 9;
            this.Btn_Quit.Text = "退出";
            this.Btn_Quit.UseVisualStyleBackColor = true;
            this.Btn_Quit.Click += new System.EventHandler(this.Btn_Quit_Click);
            // 
            // btnStopRun
            // 
            this.btnStopRun.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStopRun.BackColor = System.Drawing.SystemColors.Control;
            this.btnStopRun.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStopRun.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnStopRun.FlatAppearance.BorderSize = 2;
            this.btnStopRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopRun.Font = new System.Drawing.Font("微软雅黑", 14.25F);
            this.btnStopRun.Location = new System.Drawing.Point(1, 188);
            this.btnStopRun.Name = "btnStopRun";
            this.btnStopRun.Size = new System.Drawing.Size(160, 55);
            this.btnStopRun.TabIndex = 22;
            this.btnStopRun.Text = "停止";
            this.btnStopRun.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnStopRun.UseVisualStyleBackColor = false;
            this.btnStopRun.Click += new System.EventHandler(this.btnStopRun_Click);
            // 
            // btnSoftKeyBoard
            // 
            this.btnSoftKeyBoard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSoftKeyBoard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSoftKeyBoard.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnSoftKeyBoard.FlatAppearance.BorderSize = 2;
            this.btnSoftKeyBoard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSoftKeyBoard.Font = new System.Drawing.Font("微软雅黑", 14.25F);
            this.btnSoftKeyBoard.Location = new System.Drawing.Point(1, 310);
            this.btnSoftKeyBoard.Name = "btnSoftKeyBoard";
            this.btnSoftKeyBoard.Size = new System.Drawing.Size(160, 55);
            this.btnSoftKeyBoard.TabIndex = 23;
            this.btnSoftKeyBoard.Text = "开/关软键盘";
            this.btnSoftKeyBoard.UseVisualStyleBackColor = true;
            this.btnSoftKeyBoard.Click += new System.EventHandler(this.btnSoftKeyBoard_Click);
            // 
            // timerLogin
            // 
            this.timerLogin.Interval = 1000;
            this.timerLogin.Tick += new System.EventHandler(this.timerLogin_Tick);
            // 
            // button_CtrlCard
            // 
            this.button_CtrlCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button_CtrlCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_CtrlCard.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.button_CtrlCard.FlatAppearance.BorderSize = 2;
            this.button_CtrlCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_CtrlCard.Font = new System.Drawing.Font("微软雅黑", 14.25F);
            this.button_CtrlCard.Location = new System.Drawing.Point(0, 544);
            this.button_CtrlCard.Name = "button_CtrlCard";
            this.button_CtrlCard.Size = new System.Drawing.Size(160, 55);
            this.button_CtrlCard.TabIndex = 24;
            this.button_CtrlCard.Text = "用户调机";
            this.button_CtrlCard.UseVisualStyleBackColor = true;
            this.button_CtrlCard.Visible = false;
            this.button_CtrlCard.Click += new System.EventHandler(this.button_CtrlCard_Click);
            // 
            // button_RESET_RUN
            // 
            this.button_RESET_RUN.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button_RESET_RUN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_RESET_RUN.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.button_RESET_RUN.FlatAppearance.BorderSize = 2;
            this.button_RESET_RUN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_RESET_RUN.Font = new System.Drawing.Font("微软雅黑", 14.25F);
            this.button_RESET_RUN.Location = new System.Drawing.Point(1, 249);
            this.button_RESET_RUN.Name = "button_RESET_RUN";
            this.button_RESET_RUN.Size = new System.Drawing.Size(160, 55);
            this.button_RESET_RUN.TabIndex = 23;
            this.button_RESET_RUN.Text = "关于软件";
            this.button_RESET_RUN.UseVisualStyleBackColor = true;
            this.button_RESET_RUN.Click += new System.EventHandler(this.button_RESET_RUN_Click);
            // 
            // button_data_DEL_ALL
            // 
            this.button_data_DEL_ALL.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.button_data_DEL_ALL.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_data_DEL_ALL.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.button_data_DEL_ALL.FlatAppearance.BorderSize = 2;
            this.button_data_DEL_ALL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_data_DEL_ALL.Font = new System.Drawing.Font("微软雅黑", 14.25F);
            this.button_data_DEL_ALL.Location = new System.Drawing.Point(1, 371);
            this.button_data_DEL_ALL.Name = "button_data_DEL_ALL";
            this.button_data_DEL_ALL.Size = new System.Drawing.Size(160, 55);
            this.button_data_DEL_ALL.TabIndex = 25;
            this.button_data_DEL_ALL.Text = "数据清零";
            this.button_data_DEL_ALL.UseVisualStyleBackColor = true;
            this.button_data_DEL_ALL.Click += new System.EventHandler(this.button_data_DEL_ALL_Click);
            // 
            // DockUnit
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.button_data_DEL_ALL);
            this.Controls.Add(this.button_CtrlCard);
            this.Controls.Add(this.button_RESET_RUN);
            this.Controls.Add(this.btnSoftKeyBoard);
            this.Controls.Add(this.btnStopRun);
            this.Controls.Add(this.Btn_Automation);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.Label_Version);
            this.Controls.Add(this.Btn_Quit);
            this.Controls.Add(this.Btn_START_RUN);
            this.Name = "DockUnit";
            this.Size = new System.Drawing.Size(164, 720);
            this.Load += new System.EventHandler(this.DockFrame_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label Label_Version;
        private System.Windows.Forms.Timer Clock;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button Btn_Automation;
        private System.Windows.Forms.Button Btn_START_RUN;
        private System.Windows.Forms.Button Btn_Quit;
        private System.Windows.Forms.Button btnStopRun;
        private System.Windows.Forms.Button btnSoftKeyBoard;
        private System.Windows.Forms.Button button_CtrlCard;
        private System.Windows.Forms.Button button_RESET_RUN;
        private System.Windows.Forms.Button button_data_DEL_ALL;
        public System.Windows.Forms.Timer timerLogin;
    }
}
