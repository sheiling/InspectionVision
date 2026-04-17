namespace Yoga.Frame
{
    partial class FrmMain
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

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.timerTick = new System.Windows.Forms.Timer(this.components);
            this.button_softkeybroad = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel_project_name = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel_time = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.文件ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.打开工程ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.保存工程ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.另存为ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.视图ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.设置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_login = new System.Windows.Forms.ToolStripMenuItem();
            this.相机设置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.精度设置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.帮助ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.关于捷牛智能ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button_login = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button_open_file = new System.Windows.Forms.Button();
            this.button_save_file = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button_camera_set = new System.Windows.Forms.Button();
            this.button_cam_all = new System.Windows.Forms.Button();
            this.button_cam4 = new System.Windows.Forms.Button();
            this.button_cam3 = new System.Windows.Forms.Button();
            this.button_cam2 = new System.Windows.Forms.Button();
            this.button_cam1 = new System.Windows.Forms.Button();
            this.button_quit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.statusStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerTick
            // 
            this.timerTick.Enabled = true;
            this.timerTick.Interval = 1000;
            this.timerTick.Tick += new System.EventHandler(this.timerTick_Tick);
            // 
            // button_softkeybroad
            // 
            this.button_softkeybroad.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.button_softkeybroad.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_softkeybroad.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_softkeybroad.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_softkeybroad.Location = new System.Drawing.Point(355, 45);
            this.button_softkeybroad.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_softkeybroad.Name = "button_softkeybroad";
            this.button_softkeybroad.Size = new System.Drawing.Size(107, 38);
            this.button_softkeybroad.TabIndex = 12;
            this.button_softkeybroad.Text = "软键盘";
            this.button_softkeybroad.UseVisualStyleBackColor = false;
            this.button_softkeybroad.Click += new System.EventHandler(this.button_func);
            // 
            // statusStrip1
            // 
            this.statusStrip1.AutoSize = false;
            this.statusStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripStatusLabel_project_name,
            this.toolStripStatusLabel_time});
            this.statusStrip1.Location = new System.Drawing.Point(0, 728);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1760, 32);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(44, 27);
            this.toolStripStatusLabel1.Text = "就绪";
            // 
            // toolStripStatusLabel_project_name
            // 
            this.toolStripStatusLabel_project_name.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.toolStripStatusLabel_project_name.Name = "toolStripStatusLabel_project_name";
            this.toolStripStatusLabel_project_name.Size = new System.Drawing.Size(78, 27);
            this.toolStripStatusLabel_project_name.Text = "当前作业";
            this.toolStripStatusLabel_project_name.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // toolStripStatusLabel_time
            // 
            this.toolStripStatusLabel_time.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.toolStripStatusLabel_time.Margin = new System.Windows.Forms.Padding(1000, 3, 0, 2);
            this.toolStripStatusLabel_time.Name = "toolStripStatusLabel_time";
            this.toolStripStatusLabel_time.Size = new System.Drawing.Size(167, 27);
            this.toolStripStatusLabel_time.Text = "2019/4/28 17:17:25";
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.menuStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.文件ToolStripMenuItem,
            this.视图ToolStripMenuItem,
            this.设置ToolStripMenuItem,
            this.帮助ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 4);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(1, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(531, 32);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 文件ToolStripMenuItem
            // 
            this.文件ToolStripMenuItem.BackColor = System.Drawing.SystemColors.Control;
            this.文件ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.打开工程ToolStripMenuItem,
            this.保存工程ToolStripMenuItem,
            this.另存为ToolStripMenuItem});
            this.文件ToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("文件ToolStripMenuItem.Image")));
            this.文件ToolStripMenuItem.Name = "文件ToolStripMenuItem";
            this.文件ToolStripMenuItem.Size = new System.Drawing.Size(100, 28);
            this.文件ToolStripMenuItem.Text = "文件(F)";
            // 
            // 打开工程ToolStripMenuItem
            // 
            this.打开工程ToolStripMenuItem.Name = "打开工程ToolStripMenuItem";
            this.打开工程ToolStripMenuItem.Size = new System.Drawing.Size(158, 28);
            this.打开工程ToolStripMenuItem.Text = "打开工程";
            this.打开工程ToolStripMenuItem.Click += new System.EventHandler(this.打开工程ToolStripMenuItem_Click);
            // 
            // 保存工程ToolStripMenuItem
            // 
            this.保存工程ToolStripMenuItem.Enabled = false;
            this.保存工程ToolStripMenuItem.Name = "保存工程ToolStripMenuItem";
            this.保存工程ToolStripMenuItem.Size = new System.Drawing.Size(158, 28);
            this.保存工程ToolStripMenuItem.Text = "保存工程";
            this.保存工程ToolStripMenuItem.Click += new System.EventHandler(this.打开工程ToolStripMenuItem_Click);
            // 
            // 另存为ToolStripMenuItem
            // 
            this.另存为ToolStripMenuItem.Name = "另存为ToolStripMenuItem";
            this.另存为ToolStripMenuItem.Size = new System.Drawing.Size(158, 28);
            this.另存为ToolStripMenuItem.Text = "另存为";
            this.另存为ToolStripMenuItem.Click += new System.EventHandler(this.打开工程ToolStripMenuItem_Click);
            // 
            // 视图ToolStripMenuItem
            // 
            this.视图ToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("视图ToolStripMenuItem.Image")));
            this.视图ToolStripMenuItem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.视图ToolStripMenuItem.Name = "视图ToolStripMenuItem";
            this.视图ToolStripMenuItem.Size = new System.Drawing.Size(102, 28);
            this.视图ToolStripMenuItem.Text = "视图(V)";
            // 
            // 设置ToolStripMenuItem
            // 
            this.设置ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_login,
            this.相机设置ToolStripMenuItem,
            this.精度设置ToolStripMenuItem});
            this.设置ToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("设置ToolStripMenuItem.Image")));
            this.设置ToolStripMenuItem.Name = "设置ToolStripMenuItem";
            this.设置ToolStripMenuItem.Size = new System.Drawing.Size(100, 28);
            this.设置ToolStripMenuItem.Text = "设置(S)";
            // 
            // toolStripMenuItem_login
            // 
            this.toolStripMenuItem_login.Name = "toolStripMenuItem_login";
            this.toolStripMenuItem_login.Size = new System.Drawing.Size(181, 28);
            this.toolStripMenuItem_login.Text = "用户登入";
            this.toolStripMenuItem_login.Click += new System.EventHandler(this.toolStripMenuItem_login_Click);
            // 
            // 相机设置ToolStripMenuItem
            // 
            this.相机设置ToolStripMenuItem.Name = "相机设置ToolStripMenuItem";
            this.相机设置ToolStripMenuItem.Size = new System.Drawing.Size(181, 28);
            this.相机设置ToolStripMenuItem.Text = "相机设置";
            this.相机设置ToolStripMenuItem.Click += new System.EventHandler(this.新建NToolStripButton_Click);
            // 
            // 精度设置ToolStripMenuItem
            // 
            this.精度设置ToolStripMenuItem.Name = "精度设置ToolStripMenuItem";
            this.精度设置ToolStripMenuItem.Size = new System.Drawing.Size(181, 28);
            this.精度设置ToolStripMenuItem.Text = "PLC控制";
            this.精度设置ToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // 帮助ToolStripMenuItem
            // 
            this.帮助ToolStripMenuItem.BackColor = System.Drawing.Color.AliceBlue;
            this.帮助ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.关于捷牛智能ToolStripMenuItem});
            this.帮助ToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("帮助ToolStripMenuItem.Image")));
            this.帮助ToolStripMenuItem.Name = "帮助ToolStripMenuItem";
            this.帮助ToolStripMenuItem.Size = new System.Drawing.Size(104, 28);
            this.帮助ToolStripMenuItem.Text = "帮助(H)";
            // 
            // 关于捷牛智能ToolStripMenuItem
            // 
            this.关于捷牛智能ToolStripMenuItem.Name = "关于捷牛智能ToolStripMenuItem";
            this.关于捷牛智能ToolStripMenuItem.Size = new System.Drawing.Size(158, 28);
            this.关于捷牛智能ToolStripMenuItem.Text = "关于灵龙";
            this.关于捷牛智能ToolStripMenuItem.Click += new System.EventHandler(this.关于捷牛智能ToolStripMenuItem_Click);
            // 
            // button_login
            // 
            this.button_login.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.button_login.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_login.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_login.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_login.Location = new System.Drawing.Point(237, 45);
            this.button_login.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_login.Name = "button_login";
            this.button_login.Size = new System.Drawing.Size(107, 38);
            this.button_login.TabIndex = 11;
            this.button_login.Text = "用户登入";
            this.button_login.UseVisualStyleBackColor = false;
            this.button_login.Click += new System.EventHandler(this.button_func);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.AliceBlue;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(1, 91);
            this.panel2.Margin = new System.Windows.Forms.Padding(1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1758, 636);
            this.panel2.TabIndex = 8;
            // 
            // button_open_file
            // 
            this.button_open_file.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.button_open_file.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_open_file.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_open_file.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_open_file.Location = new System.Drawing.Point(121, 45);
            this.button_open_file.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_open_file.Name = "button_open_file";
            this.button_open_file.Size = new System.Drawing.Size(107, 38);
            this.button_open_file.TabIndex = 10;
            this.button_open_file.Text = "打开工程";
            this.button_open_file.UseVisualStyleBackColor = false;
            this.button_open_file.Click += new System.EventHandler(this.button_func);
            // 
            // button_save_file
            // 
            this.button_save_file.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.button_save_file.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_save_file.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_save_file.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_save_file.Location = new System.Drawing.Point(4, 45);
            this.button_save_file.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_save_file.Name = "button_save_file";
            this.button_save_file.Size = new System.Drawing.Size(107, 38);
            this.button_save_file.TabIndex = 9;
            this.button_save_file.Text = "保存工程";
            this.button_save_file.UseVisualStyleBackColor = false;
            this.button_save_file.Click += new System.EventHandler(this.button_func);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.Controls.Add(this.button_camera_set);
            this.panel1.Controls.Add(this.button_cam_all);
            this.panel1.Controls.Add(this.button_cam4);
            this.panel1.Controls.Add(this.button_cam3);
            this.panel1.Controls.Add(this.button_cam2);
            this.panel1.Controls.Add(this.button_cam1);
            this.panel1.Controls.Add(this.button_quit);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Controls.Add(this.button_softkeybroad);
            this.panel1.Controls.Add(this.button_save_file);
            this.panel1.Controls.Add(this.button_open_file);
            this.panel1.Controls.Add(this.button_login);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1752, 82);
            this.panel1.TabIndex = 13;
            // 
            // button_camera_set
            // 
            this.button_camera_set.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.button_camera_set.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_camera_set.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_camera_set.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_camera_set.Location = new System.Drawing.Point(472, 45);
            this.button_camera_set.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_camera_set.Name = "button_camera_set";
            this.button_camera_set.Size = new System.Drawing.Size(107, 38);
            this.button_camera_set.TabIndex = 20;
            this.button_camera_set.Text = "相机设置";
            this.button_camera_set.UseVisualStyleBackColor = false;
            this.button_camera_set.Click += new System.EventHandler(this.button_func);
            // 
            // button_cam_all
            // 
            this.button_cam_all.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.button_cam_all.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_cam_all.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_cam_all.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_cam_all.Location = new System.Drawing.Point(1057, 45);
            this.button_cam_all.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_cam_all.Name = "button_cam_all";
            this.button_cam_all.Size = new System.Drawing.Size(107, 38);
            this.button_cam_all.TabIndex = 19;
            this.button_cam_all.Text = "所有相机";
            this.button_cam_all.UseVisualStyleBackColor = false;
            this.button_cam_all.Visible = false;
            this.button_cam_all.Click += new System.EventHandler(this.button_cam_func);
            // 
            // button_cam4
            // 
            this.button_cam4.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.button_cam4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_cam4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_cam4.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_cam4.Location = new System.Drawing.Point(940, 45);
            this.button_cam4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_cam4.Name = "button_cam4";
            this.button_cam4.Size = new System.Drawing.Size(107, 38);
            this.button_cam4.TabIndex = 18;
            this.button_cam4.Text = "相机4";
            this.button_cam4.UseVisualStyleBackColor = false;
            this.button_cam4.Visible = false;
            this.button_cam4.Click += new System.EventHandler(this.button_cam_func);
            // 
            // button_cam3
            // 
            this.button_cam3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.button_cam3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_cam3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_cam3.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_cam3.Location = new System.Drawing.Point(823, 45);
            this.button_cam3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_cam3.Name = "button_cam3";
            this.button_cam3.Size = new System.Drawing.Size(107, 38);
            this.button_cam3.TabIndex = 17;
            this.button_cam3.Text = "相机3";
            this.button_cam3.UseVisualStyleBackColor = false;
            this.button_cam3.Visible = false;
            this.button_cam3.Click += new System.EventHandler(this.button_cam_func);
            // 
            // button_cam2
            // 
            this.button_cam2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.button_cam2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_cam2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_cam2.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_cam2.Location = new System.Drawing.Point(707, 45);
            this.button_cam2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_cam2.Name = "button_cam2";
            this.button_cam2.Size = new System.Drawing.Size(107, 38);
            this.button_cam2.TabIndex = 16;
            this.button_cam2.Text = "相机2";
            this.button_cam2.UseVisualStyleBackColor = false;
            this.button_cam2.Click += new System.EventHandler(this.button_cam_func);
            // 
            // button_cam1
            // 
            this.button_cam1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.button_cam1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_cam1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_cam1.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_cam1.Location = new System.Drawing.Point(589, 45);
            this.button_cam1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_cam1.Name = "button_cam1";
            this.button_cam1.Size = new System.Drawing.Size(107, 38);
            this.button_cam1.TabIndex = 15;
            this.button_cam1.Text = "相机1";
            this.button_cam1.UseVisualStyleBackColor = false;
            this.button_cam1.Click += new System.EventHandler(this.button_cam_func);
            // 
            // button_quit
            // 
            this.button_quit.BackColor = System.Drawing.Color.Snow;
            this.button_quit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button_quit.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.button_quit.Location = new System.Drawing.Point(1173, 42);
            this.button_quit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_quit.Name = "button_quit";
            this.button_quit.Size = new System.Drawing.Size(109, 40);
            this.button_quit.TabIndex = 14;
            this.button_quit.Text = "系统退出";
            this.button_quit.UseVisualStyleBackColor = false;
            this.button_quit.Click += new System.EventHandler(this.button_quit_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Highlight;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Location = new System.Drawing.Point(0, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1821, 2);
            this.label1.TabIndex = 13;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoScroll = true;
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.statusStrip1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1760, 760);
            this.tableLayoutPanel1.TabIndex = 0;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1760, 760);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "深圳市捷牛智能装备有限公司";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFrame_FormClosing);
            this.Load += new System.EventHandler(this.MainFrame_Load);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timerTick;
        private System.Windows.Forms.Button button_softkeybroad;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        public System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel_project_name;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel_time;
        private System.Windows.Forms.MenuStrip menuStrip1;
        public System.Windows.Forms.ToolStripMenuItem 文件ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 打开工程ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 保存工程ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 另存为ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 视图ToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem 设置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_login;
        private System.Windows.Forms.ToolStripMenuItem 相机设置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 精度设置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 帮助ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 关于捷牛智能ToolStripMenuItem;
        private System.Windows.Forms.Button button_login;
        private System.Windows.Forms.Panel panel2;
        public  System.Windows.Forms.Button button_save_file;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_quit;
        private System.Windows.Forms.Button button_cam1;
        private System.Windows.Forms.Button button_cam4;
        private System.Windows.Forms.Button button_cam3;
        private System.Windows.Forms.Button button_cam2;
        private System.Windows.Forms.Button button_cam_all;
        public System.Windows.Forms.Button button_camera_set;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        public System.Windows.Forms.Button button_open_file;
    }
}

