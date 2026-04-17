using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Threading;
using System.Windows.Forms;

namespace Yoga.Frame
{
	public class FormPLC1 : Form
	{
		public string sendOut;

		public string sjsendOut;

		public string adres;

		public int receivedIn;

		public int signNum;

		private IContainer components = null;

		private Button picbtn1;

		private Button picbtn2;

		private Button picbtn3;

		private Button picbtn4;

		private Button picbtn5;

		private Button outbtn;

		private Button putbtn;

		private SerialPort serialPort1;

		private System.Windows.Forms.Timer timer1;

		private Button uploadbtn;

		private Label label13;

		private TextBox putdelay;

		private TextBox outdelay;

		private TextBox picount;

		private Label label14;

		private Label label15;

		private TextBox sdspeed;

		private Label label16;

		private TextBox zdspeed;

		private Label label17;

		private Label label7;

		private Label label6;

		private TextBox xvalue;

		private Button rightbtn;

		private Button leftbtn;

		private Label ztlabel;

		private TextBox ztBox;

		private CheckBox zckBox;

		private Label label1;

		private Label label2;

		private Label comzt;

		private Label label3;

		private Label label4;

		private Label label5;

		private Label label8;

		private TextBox picture1;

		private TextBox picture2;

		private TextBox picture3;

		private TextBox picture4;

		private Label label10;

		private Label label12;

		private Label label11;

		private TextBox putbox;

		private TextBox outbox;

		private Label label9;

		private TextBox picture5;

		private GroupBox groupBox1;

		private ComboBox Portnamebox;

		private Label label22;

		private Label label21;

		private Label label20;

		private Label label19;

		private Label label18;

        public FormPLC1()
		{
			this.InitializeComponent();
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			string[] ports = SerialPort.GetPortNames();
			string[] portNames = SerialPort.GetPortNames();
			for (int i = 0; i < portNames.Length; i++)
			{
				string s = portNames[i];
				this.Portnamebox.Items.Add(s);
			}
			this.serialPort1.BaudRate = 115200;
			this.serialPort1.DataBits = 8;
			this.serialPort1.StopBits = StopBits.One;
			this.serialPort1.Parity = Parity.Odd;
		}

		private void Portnamebox_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.serialPort1.PortName = this.Portnamebox.Text;
			try
			{
				this.serialPort1.Open();
				if (this.serialPort1.IsOpen)
				{
					this.comzt.Text = "串口连接成功";
					this.zckBox.CheckState = CheckState.Checked;
					this.zckBox.Text = "自 动";
					this.zckBox.ForeColor = Color.Green;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void sendmvzt()
		{
			string str = "%01#WCS" + this.sendOut + "**\r";
			this.serialPort1.Write(str);
		}

		private void recedsj()
		{
			string str = "%01#RD" + this.sjsendOut + "**\r";
			this.serialPort1.Write(str);
			Thread.Sleep(25);
			if (this.serialPort1.BytesToRead > 0)
			{
				string str2 = this.serialPort1.ReadExisting();
				string str3 = str2.Substring(6, 2);
				string str4 = str2.Substring(8, 2);
				string str5 = str2.Substring(10, 2);
				string str6 = str2.Substring(12, 2);
				string str7 = str6 + str5 + str4 + str3;
				this.receivedIn = Convert.ToInt32(str7, 16);
				this.serialPort1.DiscardInBuffer();
				this.dateVtion();
			}
		}

		private void recedstsj()
		{
			string str = "%01#RD" + this.sjsendOut + "**\r";
			this.serialPort1.Write(str);
			Thread.Sleep(25);
			if (this.serialPort1.BytesToRead > 0)
			{
				string str2 = this.serialPort1.ReadExisting();
				string str3 = str2.Substring(6, 2);
				string str4 = str2.Substring(8, 2);
				string str5 = str4 + str3;
				this.receivedIn = Convert.ToInt32(str5, 16);
				this.serialPort1.DiscardInBuffer();
				this.dateVtion();
			}
		}

		private void sendzt()
		{
			int num = Convert.ToInt32(this.sendOut.Substring(5, 1));
			string str = "%01#WCS" + this.sendOut + "**\r";
			this.serialPort1.Write(str);
			Thread.Sleep(120);
			if (this.serialPort1.BytesToRead > 0)
			{
				this.serialPort1.DiscardInBuffer();
			}
			if (num == 0 && this.signNum > 0)
			{
				this.recedsj();
			}
		}

		private void sendsj()
		{
			string str2 = this.sendOut;
			while (str2.Length < 8)
			{
				str2 = "0" + str2;
			}
			string str3 = str2.Substring(0, 2);
			string str4 = str2.Substring(2, 2);
			string str5 = str2.Substring(4, 2);
			string str6 = str2.Substring(6, 2);
			string str7 = str6 + str5 + str4 + str3;
			string str8 = "%01#WD" + this.adres + str7 + "**\r";
			this.serialPort1.Write(str8);
		}

		private void sendstsj()
		{
			string str2 = this.sendOut;
			while (str2.Length < 4)
			{
				str2 = "0" + str2;
			}
			string str3 = str2.Substring(0, 2);
			string str4 = str2.Substring(2, 2);
			string str5 = str4 + str3;
			string str6 = "%01#WD" + this.adres + str5 + "**\r";
			this.serialPort1.Write(str6);
		}

		private void dateVtion()
		{
			switch (this.signNum)
			{
			case 1:
				this.xvalue.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 2:
				this.putbox.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 3:
				this.outbox.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 4:
				this.picture1.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 5:
				this.picture2.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 6:
				this.picture3.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 7:
				this.picture4.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 8:
				this.picture5.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 9:
				this.sdspeed.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 10:
				this.zdspeed.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 11:
				this.putdelay.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 12:
				this.outdelay.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 13:
				this.picount.Text = this.receivedIn.ToString();
				this.signNum = 0;
				break;
			case 14:
				this.signNum = 0;
				this.ztdateVtion();
				break;
			}
		}

		private void ztdateVtion()
		{
			int num = this.receivedIn;
			switch (num)
			{
			case 1:
				this.ztBox.Text = "急停按下！";
				break;
			case 2:
				this.ztBox.Text = "马达负极限报警！";
				break;
			case 3:
				this.ztBox.Text = "马达正极限报警！";
				break;
			case 4:
				this.ztBox.Text = "伺服驱动报警！";
				break;
			default:
				switch (num)
				{
				case 11:
					this.ztBox.Text = "设备运行中！";
					break;
				case 12:
					this.ztBox.Text = "设备待机中！";
					break;
				}
				break;
			}
		}

		private void download()
		{
			for (int i = 1; i < 11; i++)
			{
				this.serialPort1.DiscardInBuffer();
				switch (i)
				{
				case 1:
					this.sjsendOut = "D0010000101";
					this.signNum = 1;
					break;
				case 2:
					this.sjsendOut = "D0240002401";
					this.signNum = 2;
					break;
				case 3:
					this.sjsendOut = "D0240202403";
					this.signNum = 3;
					break;
				case 4:
					this.sjsendOut = "D0240402405";
					this.signNum = 4;
					break;
				case 5:
					this.sjsendOut = "D0240602407";
					this.signNum = 5;
					break;
				case 6:
					this.sjsendOut = "D0240802409";
					this.signNum = 6;
					break;
				case 7:
					this.sjsendOut = "D0241002411";
					this.signNum = 7;
					break;
				case 8:
					this.sjsendOut = "D0241202413";
					this.signNum = 8;
					break;
				case 9:
					this.sjsendOut = "D0241402415";
					this.signNum = 9;
					break;
				case 10:
					this.sjsendOut = "D0241602417";
					this.signNum = 10;
					break;
				}
				this.recedsj();
			}
			this.downloadys();
		}

		private void downloadys()
		{
			for (int i = 1; i < 5; i++)
			{
				this.serialPort1.DiscardInBuffer();
				switch (i)
				{
				case 1:
					this.sjsendOut = "D0249002490";
					this.signNum = 11;
					break;
				case 2:
					this.sjsendOut = "D0249102491";
					this.signNum = 12;
					break;
				case 3:
					this.sjsendOut = "D0249202492";
					this.signNum = 13;
					break;
				case 4:
					this.sjsendOut = "D0008000080";
					this.signNum = 14;
					break;
				}
				this.recedstsj();
			}
		}

		private void zckBox_CheckedChanged(object sender, EventArgs e)
		{
			if (this.zckBox.Checked)
			{
				this.timer1.Enabled = true;
				this.zckBox.Text = "自  动";
				this.zckBox.ForeColor = Color.Green;
				this.groupBox1.Enabled = false;
			}
			else
			{
				this.timer1.Enabled = false;
				this.sendOut = "R00100";
				this.sendmvzt();
				this.zckBox.Text = "手  动";
				this.zckBox.ForeColor = Color.Blue;
				this.zckBox.BackColor = SystemColors.Control;
				this.groupBox1.Enabled = true;
			}
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			this.download();
		}

		private void uploadbtn_Click(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(this.putbox.Text);
			int num2 = Convert.ToInt32(this.outbox.Text);
			int num3 = Convert.ToInt32(this.picture1.Text);
			int num4 = Convert.ToInt32(this.picture2.Text);
			int num5 = Convert.ToInt32(this.picture3.Text);
			int num6 = Convert.ToInt32(this.picture4.Text);
			int num7 = Convert.ToInt32(this.picture5.Text);
			int num8 = Convert.ToInt32(this.sdspeed.Text);
			int num9 = Convert.ToInt32(this.zdspeed.Text);
			int num10 = (int)Convert.ToInt16(this.putdelay.Text);
			int num11 = (int)Convert.ToInt16(this.outdelay.Text);
			int num12 = (int)Convert.ToInt16(this.picount.Text);
			for (int i = 1; i < 13; i++)
			{
				Thread.Sleep(10);
				switch (i)
				{
				case 1:
					this.sendOut = num.ToString();
					this.adres = "D0240002401";
					this.sendsj();
					break;
				case 2:
					this.sendOut = num2.ToString();
					this.adres = "D0240202403";
					this.sendsj();
					break;
				case 3:
					this.sendOut = num3.ToString();
					this.adres = "D0240402405";
					this.sendsj();
					break;
				case 4:
					this.sendOut = num4.ToString();
					this.adres = "D0240602407";
					this.sendsj();
					break;
				case 5:
					this.sendOut = num5.ToString();
					this.adres = "D0240802409";
					this.sendsj();
					break;
				case 6:
					this.sendOut = num6.ToString();
					this.adres = "D0241002411";
					this.sendsj();
					break;
				case 7:
					this.sendOut = num7.ToString();
					this.adres = "D0241202413";
					this.sendsj();
					break;
				case 8:
					this.sendOut = num8.ToString();
					this.adres = "D0241402415";
					this.sendsj();
					break;
				case 9:
					this.sendOut = num9.ToString();
					this.adres = "D0241602417";
					this.sendsj();
					break;
				case 10:
					this.sendOut = num10.ToString();
					this.adres = "D0249002490";
					this.sendstsj();
					break;
				case 11:
					this.sendOut = num11.ToString();
					this.adres = "D0249102491";
					this.sendstsj();
					break;
				case 12:
					this.sendOut = num12.ToString();
					this.adres = "D0249202492";
					this.sendstsj();
					break;
				}
			}
		}

		private void leftbtn_MouseDown(object sender, MouseEventArgs e)
		{
			this.sendOut = "R00501";
			this.leftbtn.BackColor = Color.CadetBlue;
			this.sendzt();
		}

		private void leftbtn_MouseUp(object sender, MouseEventArgs e)
		{
			this.sendOut = "R00500";
			this.leftbtn.BackColor = SystemColors.Control;
			this.sjsendOut = "D0010000101";
			this.signNum = 1;
			this.sendzt();
		}

		private void rightbtn_MouseDown(object sender, MouseEventArgs e)
		{
			this.sendOut = "R00511";
			this.rightbtn.BackColor = Color.CadetBlue;
			this.sendzt();
		}

		private void rightbtn_MouseUp(object sender, MouseEventArgs e)
		{
			this.sendOut = "R00510";
			this.rightbtn.BackColor = SystemColors.Control;
			this.sjsendOut = "D0010000101";
			this.signNum = 1;
			this.sendzt();
		}

		private void putbtn_Click(object sender, EventArgs e)
		{
			this.sendOut = "R00521";
			this.sendmvzt();
			Thread.Sleep(50);
			this.sendOut = "R00520";
			this.sendmvzt();
		}

		private void outbtn_Click(object sender, EventArgs e)
		{
			this.sendOut = "R00531";
			this.sendmvzt();
			Thread.Sleep(50);
			this.sendOut = "R00530";
			this.sendmvzt();
		}

		private void picbtn1_Click(object sender, EventArgs e)
		{
			this.sendOut = "R00541";
			this.sendmvzt();
			Thread.Sleep(50);
			this.sendOut = "R00540";
			this.sendmvzt();
		}

		private void picbtn2_Click(object sender, EventArgs e)
		{
			this.sendOut = "R00551";
			this.sendmvzt();
			Thread.Sleep(50);
			this.sendOut = "R00550";
			this.sendmvzt();
		}

		private void picbtn3_Click(object sender, EventArgs e)
		{
			this.sendOut = "R00561";
			this.sendmvzt();
			Thread.Sleep(50);
			this.sendOut = "R00560";
			this.sendmvzt();
		}

		private void picbtn4_Click(object sender, EventArgs e)
		{
			this.sendOut = "R00571";
			this.sendmvzt();
			Thread.Sleep(50);
			this.sendOut = "R00570";
			this.sendmvzt();
		}

		private void picbtn5_Click(object sender, EventArgs e)
		{
			this.sendOut = "R00581";
			this.sendmvzt();
			Thread.Sleep(50);
			this.sendOut = "R00580";
			this.sendmvzt();
            
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new Container();
			ComponentResourceManager resources = new ComponentResourceManager(typeof(FormPLC));
			this.picbtn1 = new Button();
			this.picbtn2 = new Button();
			this.picbtn3 = new Button();
			this.picbtn4 = new Button();
			this.picbtn5 = new Button();
			this.outbtn = new Button();
			this.putbtn = new Button();
			this.serialPort1 = new SerialPort(this.components);
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.uploadbtn = new Button();
			this.label13 = new Label();
			this.putdelay = new TextBox();
			this.outdelay = new TextBox();
			this.picount = new TextBox();
			this.label14 = new Label();
			this.label15 = new Label();
			this.sdspeed = new TextBox();
			this.label16 = new Label();
			this.zdspeed = new TextBox();
			this.label17 = new Label();
			this.label7 = new Label();
			this.label6 = new Label();
			this.xvalue = new TextBox();
			this.rightbtn = new Button();
			this.leftbtn = new Button();
			this.ztlabel = new Label();
			this.ztBox = new TextBox();
			this.zckBox = new CheckBox();
			this.label1 = new Label();
			this.label2 = new Label();
			this.comzt = new Label();
			this.label3 = new Label();
			this.label4 = new Label();
			this.label5 = new Label();
			this.label8 = new Label();
			this.picture1 = new TextBox();
			this.picture2 = new TextBox();
			this.picture3 = new TextBox();
			this.picture4 = new TextBox();
			this.label10 = new Label();
			this.label12 = new Label();
			this.label11 = new Label();
			this.putbox = new TextBox();
			this.outbox = new TextBox();
			this.label9 = new Label();
			this.picture5 = new TextBox();
			this.groupBox1 = new GroupBox();
			this.Portnamebox = new ComboBox();
			this.label18 = new Label();
			this.label19 = new Label();
			this.label20 = new Label();
			this.label21 = new Label();
			this.label22 = new Label();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.picbtn1.Location = new Point(331, 118);
			this.picbtn1.Name = "picbtn1";
			this.picbtn1.Size = new Size(58, 29);
			this.picbtn1.TabIndex = 72;
			this.picbtn1.Text = "拍照位1";
			this.picbtn1.UseVisualStyleBackColor = true;
			this.picbtn1.Click += new EventHandler(this.picbtn1_Click);
			this.picbtn2.Location = new Point(331, 155);
			this.picbtn2.Name = "picbtn2";
			this.picbtn2.Size = new Size(58, 29);
			this.picbtn2.TabIndex = 73;
			this.picbtn2.Text = "拍照位2";
			this.picbtn2.UseVisualStyleBackColor = true;
			this.picbtn2.Click += new EventHandler(this.picbtn2_Click);
			this.picbtn3.Location = new Point(331, 191);
			this.picbtn3.Name = "picbtn3";
			this.picbtn3.Size = new Size(58, 29);
			this.picbtn3.TabIndex = 74;
			this.picbtn3.Text = "拍照位3";
			this.picbtn3.UseVisualStyleBackColor = true;
			this.picbtn3.Click += new EventHandler(this.picbtn3_Click);
			this.picbtn4.Location = new Point(331, 226);
			this.picbtn4.Name = "picbtn4";
			this.picbtn4.Size = new Size(58, 29);
			this.picbtn4.TabIndex = 75;
			this.picbtn4.Text = "拍照位4";
			this.picbtn4.UseVisualStyleBackColor = true;
			this.picbtn4.Click += new EventHandler(this.picbtn4_Click);
			this.picbtn5.Location = new Point(331, 261);
			this.picbtn5.Name = "picbtn5";
			this.picbtn5.Size = new Size(58, 29);
			this.picbtn5.TabIndex = 76;
			this.picbtn5.Text = "拍照位5";
			this.picbtn5.UseVisualStyleBackColor = true;
			this.picbtn5.Click += new EventHandler(this.picbtn5_Click);
			this.outbtn.Location = new Point(331, 83);
			this.outbtn.Name = "outbtn";
			this.outbtn.Size = new Size(58, 29);
			this.outbtn.TabIndex = 82;
			this.outbtn.Text = "出料位";
			this.outbtn.UseVisualStyleBackColor = true;
			this.outbtn.Click += new EventHandler(this.outbtn_Click);
			this.putbtn.Location = new Point(331, 49);
			this.putbtn.Name = "putbtn";
			this.putbtn.Size = new Size(58, 29);
			this.putbtn.TabIndex = 81;
			this.putbtn.Text = "放料位";
			this.putbtn.UseVisualStyleBackColor = true;
			this.putbtn.Click += new EventHandler(this.putbtn_Click);
			this.timer1.Interval = 500;
			this.timer1.Tick += new EventHandler(this.timer1_Tick);
			this.uploadbtn.Location = new Point(459, 249);
			this.uploadbtn.Name = "uploadbtn";
			this.uploadbtn.Size = new Size(80, 40);
			this.uploadbtn.TabIndex = 94;
			this.uploadbtn.Text = "下载至PLC";
			this.uploadbtn.UseVisualStyleBackColor = true;
			this.uploadbtn.Click += new EventHandler(this.uploadbtn_Click);
			this.label13.AutoSize = true;
			this.label13.Location = new Point(403, 55);
			this.label13.Name = "label13";
			this.label13.Size = new Size(53, 12);
			this.label13.TabIndex = 83;
			this.label13.Text = "来料延时";
			this.putdelay.Location = new Point(466, 52);
			this.putdelay.Name = "putdelay";
			this.putdelay.Size = new Size(30, 21);
			this.putdelay.TabIndex = 84;
			this.outdelay.Location = new Point(466, 86);
			this.outdelay.Name = "outdelay";
			this.outdelay.Size = new Size(30, 21);
			this.outdelay.TabIndex = 85;
			this.picount.Location = new Point(466, 121);
			this.picount.Name = "picount";
			this.picount.Size = new Size(30, 21);
			this.picount.TabIndex = 86;
			this.label14.AutoSize = true;
			this.label14.Location = new Point(403, 89);
			this.label14.Name = "label14";
			this.label14.Size = new Size(53, 12);
			this.label14.TabIndex = 87;
			this.label14.Text = "出料延时";
			this.label15.AutoSize = true;
			this.label15.Location = new Point(403, 124);
			this.label15.Name = "label15";
			this.label15.Size = new Size(53, 12);
			this.label15.TabIndex = 88;
			this.label15.Text = "拍照次数";
			this.sdspeed.Location = new Point(466, 156);
			this.sdspeed.Name = "sdspeed";
			this.sdspeed.Size = new Size(51, 21);
			this.sdspeed.TabIndex = 90;
			this.label16.AutoSize = true;
			this.label16.Location = new Point(403, 159);
			this.label16.Name = "label16";
			this.label16.Size = new Size(53, 12);
			this.label16.TabIndex = 91;
			this.label16.Text = "手动速度";
			this.zdspeed.Location = new Point(466, 194);
			this.zdspeed.Name = "zdspeed";
			this.zdspeed.Size = new Size(51, 21);
			this.zdspeed.TabIndex = 92;
			this.label17.AutoSize = true;
			this.label17.Location = new Point(403, 197);
			this.label17.Name = "label17";
			this.label17.Size = new Size(53, 12);
			this.label17.TabIndex = 93;
			this.label17.Text = "自动速度";
			this.label7.AutoSize = true;
			this.label7.Location = new Point(13, 222);
			this.label7.Name = "label7";
			this.label7.Size = new Size(47, 12);
			this.label7.TabIndex = 65;
			this.label7.Text = "当前位:";
			this.label6.AutoSize = true;
			this.label6.Location = new Point(136, 222);
			this.label6.Name = "label6";
			this.label6.Size = new Size(29, 12);
			this.label6.TabIndex = 64;
			this.label6.Text = "plus";
			this.xvalue.Location = new Point(66, 219);
			this.xvalue.Name = "xvalue";
			this.xvalue.ReadOnly = true;
			this.xvalue.Size = new Size(64, 21);
			this.xvalue.TabIndex = 63;
			this.rightbtn.Location = new Point(114, 162);
			this.rightbtn.Name = "rightbtn";
			this.rightbtn.Size = new Size(60, 40);
			this.rightbtn.TabIndex = 62;
			this.rightbtn.Text = "JOG-";
			this.rightbtn.UseVisualStyleBackColor = true;
			this.rightbtn.MouseDown += new MouseEventHandler(this.rightbtn_MouseDown);
			this.rightbtn.MouseUp += new MouseEventHandler(this.rightbtn_MouseUp);
			this.leftbtn.Location = new Point(15, 162);
			this.leftbtn.Name = "leftbtn";
			this.leftbtn.Size = new Size(60, 40);
			this.leftbtn.TabIndex = 61;
			this.leftbtn.Text = "JOG+";
			this.leftbtn.UseVisualStyleBackColor = true;
			this.leftbtn.MouseDown += new MouseEventHandler(this.leftbtn_MouseDown);
			this.leftbtn.MouseUp += new MouseEventHandler(this.leftbtn_MouseUp);
			this.ztlabel.AutoSize = true;
			this.ztlabel.Font = new Font("宋体", 18f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.ztlabel.Location = new Point(10, 322);
			this.ztlabel.Name = "ztlabel";
			this.ztlabel.Size = new Size(118, 24);
			this.ztlabel.TabIndex = 66;
			this.ztlabel.Text = "设备状态:";
			this.ztBox.Font = new Font("宋体", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.ztBox.Location = new Point(134, 315);
			this.ztBox.Name = "ztBox";
			this.ztBox.Size = new Size(334, 41);
			this.ztBox.TabIndex = 67;
			this.zckBox.Appearance = Appearance.Button;
			this.zckBox.Location = new Point(481, 312);
			this.zckBox.Name = "zckBox";
			this.zckBox.Size = new Size(86, 44);
			this.zckBox.TabIndex = 68;
			this.zckBox.Text = "自  动";
			this.zckBox.TextAlign = ContentAlignment.MiddleCenter;
			this.zckBox.UseVisualStyleBackColor = true;
			this.zckBox.CheckedChanged += new EventHandler(this.zckBox_CheckedChanged);
			this.label1.AutoSize = true;
			this.label1.Location = new Point(13, 141);
			this.label1.Name = "label1";
			this.label1.Size = new Size(53, 12);
			this.label1.TabIndex = 90;
			this.label1.Text = "手动运行";
			this.label2.AutoSize = true;
			this.label2.Location = new Point(13, 24);
			this.label2.Name = "label2";
			this.label2.Size = new Size(59, 12);
			this.label2.TabIndex = 92;
			this.label2.Text = "通讯端口:";
			this.comzt.AutoSize = true;
			this.comzt.Location = new Point(13, 72);
			this.comzt.Name = "comzt";
			this.comzt.Size = new Size(65, 12);
			this.comzt.TabIndex = 93;
			this.comzt.Text = "端口未打开";
			this.label3.AutoSize = true;
			this.label3.Location = new Point(201, 124);
			this.label3.Name = "label3";
			this.label3.Size = new Size(47, 12);
			this.label3.TabIndex = 94;
			this.label3.Text = "拍照位1";
			this.label4.AutoSize = true;
			this.label4.Location = new Point(201, 159);
			this.label4.Name = "label4";
			this.label4.Size = new Size(47, 12);
			this.label4.TabIndex = 95;
			this.label4.Text = "拍照位2";
			this.label5.AutoSize = true;
			this.label5.Location = new Point(201, 197);
			this.label5.Name = "label5";
			this.label5.Size = new Size(47, 12);
			this.label5.TabIndex = 96;
			this.label5.Text = "拍照位3";
			this.label8.AutoSize = true;
			this.label8.Location = new Point(201, 232);
			this.label8.Name = "label8";
			this.label8.Size = new Size(47, 12);
			this.label8.TabIndex = 97;
			this.label8.Text = "拍照位4";
			this.picture1.Location = new Point(256, 121);
			this.picture1.Name = "picture1";
			this.picture1.Size = new Size(65, 21);
			this.picture1.TabIndex = 98;
			this.picture2.Location = new Point(256, 156);
			this.picture2.Name = "picture2";
			this.picture2.Size = new Size(65, 21);
			this.picture2.TabIndex = 99;
			this.picture3.Location = new Point(256, 194);
			this.picture3.Name = "picture3";
			this.picture3.Size = new Size(65, 21);
			this.picture3.TabIndex = 100;
			this.picture4.Location = new Point(256, 229);
			this.picture4.Name = "picture4";
			this.picture4.Size = new Size(65, 21);
			this.picture4.TabIndex = 101;
			this.label10.AutoSize = true;
			this.label10.Location = new Point(201, 24);
			this.label10.Name = "label10";
			this.label10.Size = new Size(59, 12);
			this.label10.TabIndex = 102;
			this.label10.Text = "参数设置:";
			this.label12.AutoSize = true;
			this.label12.Location = new Point(201, 55);
			this.label12.Name = "label12";
			this.label12.Size = new Size(41, 12);
			this.label12.TabIndex = 103;
			this.label12.Text = "放料位";
			this.label11.AutoSize = true;
			this.label11.Location = new Point(201, 89);
			this.label11.Name = "label11";
			this.label11.Size = new Size(41, 12);
			this.label11.TabIndex = 104;
			this.label11.Text = "出料位";
			this.putbox.Location = new Point(256, 52);
			this.putbox.Name = "putbox";
			this.putbox.Size = new Size(65, 21);
			this.putbox.TabIndex = 105;
			this.outbox.Location = new Point(256, 86);
			this.outbox.Name = "outbox";
			this.outbox.Size = new Size(65, 21);
			this.outbox.TabIndex = 106;
			this.label9.AutoSize = true;
			this.label9.Location = new Point(201, 269);
			this.label9.Name = "label9";
			this.label9.Size = new Size(47, 12);
			this.label9.TabIndex = 107;
			this.label9.Text = "拍照位5";
			this.picture5.Location = new Point(256, 266);
			this.picture5.Name = "picture5";
			this.picture5.Size = new Size(65, 21);
			this.picture5.TabIndex = 108;
			this.groupBox1.Controls.Add(this.label22);
			this.groupBox1.Controls.Add(this.label21);
			this.groupBox1.Controls.Add(this.label20);
			this.groupBox1.Controls.Add(this.label19);
			this.groupBox1.Controls.Add(this.label18);
			this.groupBox1.Controls.Add(this.Portnamebox);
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
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.picbtn1);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.leftbtn);
			this.groupBox1.Controls.Add(this.rightbtn);
			this.groupBox1.Controls.Add(this.xvalue);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Location = new Point(14, 5);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new Size(555, 300);
			this.groupBox1.TabIndex = 95;
			this.groupBox1.TabStop = false;
			this.Portnamebox.FormattingEnabled = true;
			this.Portnamebox.Location = new Point(15, 47);
			this.Portnamebox.Name = "Portnamebox";
			this.Portnamebox.Size = new Size(121, 20);
			this.Portnamebox.TabIndex = 109;
			this.Portnamebox.SelectedIndexChanged += new EventHandler(this.Portnamebox_SelectedIndexChanged);
			this.label18.AutoSize = true;
			this.label18.Location = new Point(520, 199);
			this.label18.Name = "label18";
			this.label18.Size = new Size(29, 12);
			this.label18.TabIndex = 110;
			this.label18.Text = "plus";
			this.label19.AutoSize = true;
			this.label19.Location = new Point(520, 159);
			this.label19.Name = "label19";
			this.label19.Size = new Size(29, 12);
			this.label19.TabIndex = 111;
			this.label19.Text = "plus";
			this.label20.AutoSize = true;
			this.label20.Location = new Point(502, 126);
			this.label20.Name = "label20";
			this.label20.Size = new Size(17, 12);
			this.label20.TabIndex = 112;
			this.label20.Text = "次";
			this.label21.AutoSize = true;
			this.label21.Location = new Point(502, 91);
			this.label21.Name = "label21";
			this.label21.Size = new Size(35, 12);
			this.label21.TabIndex = 113;
			this.label21.Text = "100ms";
			this.label22.AutoSize = true;
			this.label22.Location = new Point(504, 57);
			this.label22.Name = "label22";
			this.label22.Size = new Size(35, 12);
			this.label22.TabIndex = 114;
			this.label22.Text = "100ms";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(579, 365);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.ztlabel);
			base.Controls.Add(this.ztBox);
			base.Controls.Add(this.zckBox);
			base.Icon = (Icon)resources.GetObject("$this.Icon");
			base.Name = "Form1";
			this.Text = "桌面形移载式辅料检";
			base.Load += new EventHandler(this.Form1_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
