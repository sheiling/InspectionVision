namespace Yoga.Frame
{
    partial class FormPLC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPLC));
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.drpBaudRate = new System.Windows.Forms.ComboBox();
            this.label25 = new System.Windows.Forms.Label();
            this.drpParity = new System.Windows.Forms.ComboBox();
            this.label26 = new System.Windows.Forms.Label();
            this.drpDataBits = new System.Windows.Forms.ComboBox();
            this.label27 = new System.Windows.Forms.Label();
            this.Portnamebox = new System.Windows.Forms.ComboBox();
            this.drpStopBits = new System.Windows.Forms.ComboBox();
            this.ztlabel = new System.Windows.Forms.Label();
            this.ztBox = new System.Windows.Forms.TextBox();
            this.zckBox = new System.Windows.Forms.CheckBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.xvalue = new System.Windows.Forms.TextBox();
            this.rightbtn = new System.Windows.Forms.Button();
            this.leftbtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.picbtn1 = new System.Windows.Forms.Button();
            this.picbtn2 = new System.Windows.Forms.Button();
            this.comzt = new System.Windows.Forms.Label();
            this.picbtn3 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.picbtn4 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.picbtn5 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.putbtn = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.outbtn = new System.Windows.Forms.Button();
            this.picture1 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.picture2 = new System.Windows.Forms.TextBox();
            this.putdelay = new System.Windows.Forms.TextBox();
            this.picture3 = new System.Windows.Forms.TextBox();
            this.outdelay = new System.Windows.Forms.TextBox();
            this.picture4 = new System.Windows.Forms.TextBox();
            this.picount = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.sdspeed = new System.Windows.Forms.TextBox();
            this.putbox = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.zdspeed = new System.Windows.Forms.TextBox();
            this.outbox = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.uploadbtn = new System.Windows.Forms.Button();
            this.picture5 = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.button_load_plc = new System.Windows.Forms.Button();
            this.drpComList = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox6.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.label23);
            this.groupBox6.Controls.Add(this.label24);
            this.groupBox6.Controls.Add(this.drpBaudRate);
            this.groupBox6.Controls.Add(this.label25);
            this.groupBox6.Controls.Add(this.drpParity);
            this.groupBox6.Controls.Add(this.label26);
            this.groupBox6.Controls.Add(this.drpDataBits);
            this.groupBox6.Controls.Add(this.label27);
            this.groupBox6.Controls.Add(this.Portnamebox);
            this.groupBox6.Controls.Add(this.drpStopBits);
            this.groupBox6.Location = new System.Drawing.Point(5, 15);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(152, 150);
            this.groupBox6.TabIndex = 116;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "串口";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(19, 20);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(29, 12);
            this.label23.TabIndex = 36;
            this.label23.Text = "串口";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(7, 44);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(41, 12);
            this.label24.TabIndex = 38;
            this.label24.Text = "波特率";
            // 
            // drpBaudRate
            // 
            this.drpBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.drpBaudRate.FormattingEnabled = true;
            this.drpBaudRate.Items.AddRange(new object[] {
            "300",
            "600",
            "1200",
            "2400",
            "4800",
            "9600",
            "19200",
            "38400",
            "43000",
            "56000",
            "57600",
            "115200"});
            this.drpBaudRate.Location = new System.Drawing.Point(59, 41);
            this.drpBaudRate.Name = "drpBaudRate";
            this.drpBaudRate.Size = new System.Drawing.Size(89, 20);
            this.drpBaudRate.TabIndex = 39;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(7, 70);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(41, 12);
            this.label25.TabIndex = 40;
            this.label25.Text = "校验位";
            // 
            // drpParity
            // 
            this.drpParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.drpParity.FormattingEnabled = true;
            this.drpParity.Items.AddRange(new object[] {
            "None",
            "Odd",
            "Even",
            "Mark",
            "Space"});
            this.drpParity.Location = new System.Drawing.Point(59, 67);
            this.drpParity.Name = "drpParity";
            this.drpParity.Size = new System.Drawing.Size(89, 20);
            this.drpParity.TabIndex = 41;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(7, 96);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(41, 12);
            this.label26.TabIndex = 42;
            this.label26.Text = "数据位";
            // 
            // drpDataBits
            // 
            this.drpDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.drpDataBits.FormattingEnabled = true;
            this.drpDataBits.Items.AddRange(new object[] {
            "8",
            "7",
            "6"});
            this.drpDataBits.Location = new System.Drawing.Point(59, 93);
            this.drpDataBits.Name = "drpDataBits";
            this.drpDataBits.Size = new System.Drawing.Size(89, 20);
            this.drpDataBits.TabIndex = 43;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(7, 122);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(41, 12);
            this.label27.TabIndex = 44;
            this.label27.Text = "停止位";
            // 
            // Portnamebox
            // 
            this.Portnamebox.FormattingEnabled = true;
            this.Portnamebox.Location = new System.Drawing.Point(59, 13);
            this.Portnamebox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Portnamebox.Name = "Portnamebox";
            this.Portnamebox.Size = new System.Drawing.Size(89, 20);
            this.Portnamebox.TabIndex = 109;
            this.Portnamebox.SelectedIndexChanged += new System.EventHandler(this.Portnamebox_SelectedIndexChanged);
            // 
            // drpStopBits
            // 
            this.drpStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.drpStopBits.FormattingEnabled = true;
            this.drpStopBits.Items.AddRange(new object[] {
            "1",
            "2"});
            this.drpStopBits.Location = new System.Drawing.Point(59, 119);
            this.drpStopBits.Name = "drpStopBits";
            this.drpStopBits.Size = new System.Drawing.Size(89, 20);
            this.drpStopBits.TabIndex = 45;
            // 
            // ztlabel
            // 
            this.ztlabel.AutoSize = true;
            this.ztlabel.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ztlabel.Location = new System.Drawing.Point(10, 309);
            this.ztlabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ztlabel.Name = "ztlabel";
            this.ztlabel.Size = new System.Drawing.Size(118, 24);
            this.ztlabel.TabIndex = 97;
            this.ztlabel.Text = "设备状态:";
            // 
            // ztBox
            // 
            this.ztBox.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ztBox.Location = new System.Drawing.Point(133, 302);
            this.ztBox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.ztBox.Name = "ztBox";
            this.ztBox.Size = new System.Drawing.Size(268, 41);
            this.ztBox.TabIndex = 98;
            // 
            // zckBox
            // 
            this.zckBox.Appearance = System.Windows.Forms.Appearance.Button;
            this.zckBox.Location = new System.Drawing.Point(405, 299);
            this.zckBox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.zckBox.Name = "zckBox";
            this.zckBox.Size = new System.Drawing.Size(84, 42);
            this.zckBox.TabIndex = 99;
            this.zckBox.Text = "自  动";
            this.zckBox.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.zckBox.UseVisualStyleBackColor = true;
            this.zckBox.CheckedChanged += new System.EventHandler(this.zckBox_CheckedChanged);
            // 
            // timer1
            // 
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(2, 281);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 20);
            this.label7.TabIndex = 65;
            this.label7.Text = "当前位:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(120, 281);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 20);
            this.label6.TabIndex = 64;
            this.label6.Text = "plus";
            // 
            // xvalue
            // 
            this.xvalue.Location = new System.Drawing.Point(56, 279);
            this.xvalue.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.xvalue.Name = "xvalue";
            this.xvalue.ReadOnly = true;
            this.xvalue.Size = new System.Drawing.Size(63, 26);
            this.xvalue.TabIndex = 63;
            // 
            // rightbtn
            // 
            this.rightbtn.Location = new System.Drawing.Point(91, 226);
            this.rightbtn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.rightbtn.Name = "rightbtn";
            this.rightbtn.Size = new System.Drawing.Size(63, 38);
            this.rightbtn.TabIndex = 62;
            this.rightbtn.Text = "JOG-";
            this.rightbtn.UseVisualStyleBackColor = true;
            this.rightbtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.rightbtn_MouseDown);
            this.rightbtn.MouseUp += new System.Windows.Forms.MouseEventHandler(this.rightbtn_MouseUp);
            // 
            // leftbtn
            // 
            this.leftbtn.Location = new System.Drawing.Point(12, 226);
            this.leftbtn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.leftbtn.Name = "leftbtn";
            this.leftbtn.Size = new System.Drawing.Size(63, 38);
            this.leftbtn.TabIndex = 61;
            this.leftbtn.Text = "JOG+";
            this.leftbtn.UseVisualStyleBackColor = true;
            this.leftbtn.MouseDown += new System.Windows.Forms.MouseEventHandler(this.leftbtn_MouseDown);
            this.leftbtn.MouseUp += new System.Windows.Forms.MouseEventHandler(this.leftbtn_MouseUp);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 204);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 20);
            this.label1.TabIndex = 90;
            this.label1.Text = "手动运行";
            // 
            // picbtn1
            // 
            this.picbtn1.Location = new System.Drawing.Point(275, 115);
            this.picbtn1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picbtn1.Name = "picbtn1";
            this.picbtn1.Size = new System.Drawing.Size(68, 28);
            this.picbtn1.TabIndex = 72;
            this.picbtn1.Text = "拍照位1";
            this.picbtn1.UseVisualStyleBackColor = true;
            this.picbtn1.Click += new System.EventHandler(this.picbtn1_Click);
            // 
            // picbtn2
            // 
            this.picbtn2.Location = new System.Drawing.Point(275, 150);
            this.picbtn2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picbtn2.Name = "picbtn2";
            this.picbtn2.Size = new System.Drawing.Size(68, 28);
            this.picbtn2.TabIndex = 73;
            this.picbtn2.Text = "拍照位2";
            this.picbtn2.UseVisualStyleBackColor = true;
            this.picbtn2.Click += new System.EventHandler(this.picbtn2_Click);
            // 
            // comzt
            // 
            this.comzt.AutoSize = true;
            this.comzt.Location = new System.Drawing.Point(12, 168);
            this.comzt.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.comzt.Name = "comzt";
            this.comzt.Size = new System.Drawing.Size(79, 20);
            this.comzt.TabIndex = 93;
            this.comzt.Text = "端口未打开";
            // 
            // picbtn3
            // 
            this.picbtn3.Location = new System.Drawing.Point(275, 185);
            this.picbtn3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picbtn3.Name = "picbtn3";
            this.picbtn3.Size = new System.Drawing.Size(68, 28);
            this.picbtn3.TabIndex = 74;
            this.picbtn3.Text = "拍照位3";
            this.picbtn3.UseVisualStyleBackColor = true;
            this.picbtn3.Click += new System.EventHandler(this.picbtn3_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(161, 118);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 20);
            this.label3.TabIndex = 94;
            this.label3.Text = "拍照位1";
            // 
            // picbtn4
            // 
            this.picbtn4.Location = new System.Drawing.Point(275, 218);
            this.picbtn4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picbtn4.Name = "picbtn4";
            this.picbtn4.Size = new System.Drawing.Size(68, 28);
            this.picbtn4.TabIndex = 75;
            this.picbtn4.Text = "拍照位4";
            this.picbtn4.UseVisualStyleBackColor = true;
            this.picbtn4.Click += new System.EventHandler(this.picbtn4_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(161, 151);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 20);
            this.label4.TabIndex = 95;
            this.label4.Text = "拍照位2";
            // 
            // picbtn5
            // 
            this.picbtn5.Location = new System.Drawing.Point(275, 251);
            this.picbtn5.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picbtn5.Name = "picbtn5";
            this.picbtn5.Size = new System.Drawing.Size(68, 28);
            this.picbtn5.TabIndex = 76;
            this.picbtn5.Text = "拍照位5";
            this.picbtn5.UseVisualStyleBackColor = true;
            this.picbtn5.Click += new System.EventHandler(this.picbtn5_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(161, 188);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 20);
            this.label5.TabIndex = 96;
            this.label5.Text = "拍照位3";
            // 
            // putbtn
            // 
            this.putbtn.Location = new System.Drawing.Point(275, 50);
            this.putbtn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.putbtn.Name = "putbtn";
            this.putbtn.Size = new System.Drawing.Size(68, 28);
            this.putbtn.TabIndex = 81;
            this.putbtn.Text = "放料位";
            this.putbtn.UseVisualStyleBackColor = true;
            this.putbtn.Click += new System.EventHandler(this.putbtn_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(161, 221);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 20);
            this.label8.TabIndex = 97;
            this.label8.Text = "拍照位4";
            // 
            // outbtn
            // 
            this.outbtn.Location = new System.Drawing.Point(275, 82);
            this.outbtn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.outbtn.Name = "outbtn";
            this.outbtn.Size = new System.Drawing.Size(68, 28);
            this.outbtn.TabIndex = 82;
            this.outbtn.Text = "出料位";
            this.outbtn.UseVisualStyleBackColor = true;
            this.outbtn.Click += new System.EventHandler(this.outbtn_Click);
            // 
            // picture1
            // 
            this.picture1.Location = new System.Drawing.Point(216, 115);
            this.picture1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picture1.Name = "picture1";
            this.picture1.Size = new System.Drawing.Size(53, 26);
            this.picture1.TabIndex = 98;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(343, 52);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(65, 20);
            this.label13.TabIndex = 83;
            this.label13.Text = "来料延时";
            // 
            // picture2
            // 
            this.picture2.Location = new System.Drawing.Point(216, 149);
            this.picture2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picture2.Name = "picture2";
            this.picture2.Size = new System.Drawing.Size(53, 26);
            this.picture2.TabIndex = 99;
            // 
            // putdelay
            // 
            this.putdelay.Location = new System.Drawing.Point(408, 50);
            this.putdelay.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.putdelay.Name = "putdelay";
            this.putdelay.Size = new System.Drawing.Size(25, 26);
            this.putdelay.TabIndex = 84;
            // 
            // picture3
            // 
            this.picture3.Location = new System.Drawing.Point(216, 185);
            this.picture3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picture3.Name = "picture3";
            this.picture3.Size = new System.Drawing.Size(53, 26);
            this.picture3.TabIndex = 100;
            // 
            // outdelay
            // 
            this.outdelay.Location = new System.Drawing.Point(409, 82);
            this.outdelay.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.outdelay.Name = "outdelay";
            this.outdelay.Size = new System.Drawing.Size(25, 26);
            this.outdelay.TabIndex = 85;
            // 
            // picture4
            // 
            this.picture4.Location = new System.Drawing.Point(216, 218);
            this.picture4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picture4.Name = "picture4";
            this.picture4.Size = new System.Drawing.Size(53, 26);
            this.picture4.TabIndex = 101;
            // 
            // picount
            // 
            this.picount.Location = new System.Drawing.Point(408, 115);
            this.picount.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picount.Name = "picount";
            this.picount.Size = new System.Drawing.Size(25, 26);
            this.picount.TabIndex = 86;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Enabled = false;
            this.label10.Location = new System.Drawing.Point(161, 23);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(68, 20);
            this.label10.TabIndex = 102;
            this.label10.Text = "参数设置:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(343, 85);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(65, 20);
            this.label14.TabIndex = 87;
            this.label14.Text = "出料延时";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(161, 52);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 20);
            this.label12.TabIndex = 103;
            this.label12.Text = "放料位";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(343, 118);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(65, 20);
            this.label15.TabIndex = 88;
            this.label15.Text = "拍照次数";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(161, 85);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(51, 20);
            this.label11.TabIndex = 104;
            this.label11.Text = "出料位";
            // 
            // sdspeed
            // 
            this.sdspeed.Location = new System.Drawing.Point(408, 149);
            this.sdspeed.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.sdspeed.Name = "sdspeed";
            this.sdspeed.Size = new System.Drawing.Size(42, 26);
            this.sdspeed.TabIndex = 90;
            // 
            // putbox
            // 
            this.putbox.Location = new System.Drawing.Point(216, 50);
            this.putbox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.putbox.Name = "putbox";
            this.putbox.Size = new System.Drawing.Size(53, 26);
            this.putbox.TabIndex = 105;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(343, 151);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(65, 20);
            this.label16.TabIndex = 91;
            this.label16.Text = "手动速度";
            // 
            // zdspeed
            // 
            this.zdspeed.Location = new System.Drawing.Point(411, 185);
            this.zdspeed.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.zdspeed.Name = "zdspeed";
            this.zdspeed.Size = new System.Drawing.Size(42, 26);
            this.zdspeed.TabIndex = 92;
            // 
            // outbox
            // 
            this.outbox.Location = new System.Drawing.Point(216, 82);
            this.outbox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.outbox.Name = "outbox";
            this.outbox.Size = new System.Drawing.Size(53, 26);
            this.outbox.TabIndex = 106;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(343, 188);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(65, 20);
            this.label17.TabIndex = 93;
            this.label17.Text = "自动速度";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(161, 256);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 20);
            this.label9.TabIndex = 107;
            this.label9.Text = "拍照位5";
            // 
            // uploadbtn
            // 
            this.uploadbtn.Location = new System.Drawing.Point(347, 257);
            this.uploadbtn.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.uploadbtn.Name = "uploadbtn";
            this.uploadbtn.Size = new System.Drawing.Size(103, 38);
            this.uploadbtn.TabIndex = 94;
            this.uploadbtn.Text = "下载至PLC";
            this.uploadbtn.UseVisualStyleBackColor = true;
            this.uploadbtn.Click += new System.EventHandler(this.uploadbtn_Click);
            // 
            // picture5
            // 
            this.picture5.Location = new System.Drawing.Point(216, 253);
            this.picture5.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.picture5.Name = "picture5";
            this.picture5.Size = new System.Drawing.Size(53, 26);
            this.picture5.TabIndex = 108;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(455, 190);
            this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(37, 20);
            this.label18.TabIndex = 110;
            this.label18.Text = "plus";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(452, 151);
            this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(37, 20);
            this.label19.TabIndex = 111;
            this.label19.Text = "plus";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(437, 120);
            this.label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(23, 20);
            this.label20.TabIndex = 112;
            this.label20.Text = "次";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(439, 87);
            this.label21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(52, 20);
            this.label21.TabIndex = 113;
            this.label21.Text = "100ms";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(440, 54);
            this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(52, 20);
            this.label22.TabIndex = 114;
            this.label22.Text = "100ms";
            // 
            // button_load_plc
            // 
            this.button_load_plc.Location = new System.Drawing.Point(347, 217);
            this.button_load_plc.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.button_load_plc.Name = "button_load_plc";
            this.button_load_plc.Size = new System.Drawing.Size(103, 38);
            this.button_load_plc.TabIndex = 115;
            this.button_load_plc.Text = "加载PLC数据";
            this.button_load_plc.UseVisualStyleBackColor = true;
            this.button_load_plc.Click += new System.EventHandler(this.button_load_plc_Click);
            // 
            // drpComList
            // 
            this.drpComList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.drpComList.FormattingEnabled = true;
            this.drpComList.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4",
            "COM5",
            "COM6",
            "COM7",
            "COM8",
            "COM9"});
            this.drpComList.Location = new System.Drawing.Point(297, 16);
            this.drpComList.Name = "drpComList";
            this.drpComList.Size = new System.Drawing.Size(89, 28);
            this.drpComList.TabIndex = 37;
            this.drpComList.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox6);

            this.groupBox1.Controls.Add(this.drpComList);
            this.groupBox1.Controls.Add(this.button_load_plc);
            this.groupBox1.Controls.Add(this.label22);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.label19);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.picture5);
            this.groupBox1.Controls.Add(this.uploadbtn);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.outbox);
            this.groupBox1.Controls.Add(this.zdspeed);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.putbox);
            this.groupBox1.Controls.Add(this.sdspeed);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.picount);
            this.groupBox1.Controls.Add(this.picture4);
            this.groupBox1.Controls.Add(this.outdelay);
            this.groupBox1.Controls.Add(this.picture3);
            this.groupBox1.Controls.Add(this.putdelay);
            this.groupBox1.Controls.Add(this.picture2);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.picture1);
            this.groupBox1.Controls.Add(this.outbtn);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.putbtn);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.picbtn5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.picbtn4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.picbtn3);
            this.groupBox1.Controls.Add(this.comzt);
            this.groupBox1.Controls.Add(this.picbtn2);
            this.groupBox1.Controls.Add(this.picbtn1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.leftbtn);
            this.groupBox1.Controls.Add(this.rightbtn);
            this.groupBox1.Controls.Add(this.xvalue);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Location = new System.Drawing.Point(3, -3);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupBox1.Size = new System.Drawing.Size(499, 355);
            this.groupBox1.TabIndex = 96;
            this.groupBox1.TabStop = false;
            // 
            // FormPLC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(507, 359);
            this.Controls.Add(this.ztlabel);
            this.Controls.Add(this.ztBox);
            this.Controls.Add(this.zckBox);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPLC";
            this.Text = "PLC控制";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormPLC_FormClosing_1);
            this.Load += new System.EventHandler(this.FormPLC_Load);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox Portnamebox;
        private System.Windows.Forms.Label ztlabel;
        private System.Windows.Forms.TextBox ztBox;
        private System.Windows.Forms.CheckBox zckBox;
        private System.Windows.Forms.Timer timer1;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.ComboBox drpBaudRate;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.ComboBox drpParity;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.ComboBox drpDataBits;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.ComboBox drpStopBits;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox xvalue;
        private System.Windows.Forms.Button rightbtn;
        private System.Windows.Forms.Button leftbtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button picbtn1;
        private System.Windows.Forms.Button picbtn2;
        private System.Windows.Forms.Label comzt;
        private System.Windows.Forms.Button picbtn3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button picbtn4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button picbtn5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button putbtn;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button outbtn;
        private System.Windows.Forms.TextBox picture1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox picture2;
        private System.Windows.Forms.TextBox putdelay;
        private System.Windows.Forms.TextBox picture3;
        private System.Windows.Forms.TextBox outdelay;
        private System.Windows.Forms.TextBox picture4;
        private System.Windows.Forms.TextBox picount;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox sdspeed;
        private System.Windows.Forms.TextBox putbox;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox zdspeed;
        private System.Windows.Forms.TextBox outbox;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button uploadbtn;
        private System.Windows.Forms.TextBox picture5;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Button button_load_plc;
        private System.Windows.Forms.ComboBox drpComList;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}