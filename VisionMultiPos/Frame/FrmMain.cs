using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yoga.Camera;
using Yoga.Units;
using System.Drawing;
using System.IO;
using System.Collections;


using GlassDemo;

namespace Yoga.Frame
{
    public partial class FrmMain : Form
    {
        Process kbpr;
        ToolStripMenuItem[] tsmi;
        public FrmMain()
        {
            
            InitializeComponent();
            CreateChildFrame();

            //SetFormBorderStyle(FormBorderStyle.Sizable);
            //布局
            InitLayOut();
        }
        public void SetFormBorderStyle(FormBorderStyle formBorderStyle)
        {
            this.FormBorderStyle = formBorderStyle;
            this.WindowState = FormWindowState.Maximized;
        }
        private void MainFrame_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            //this.BackColor = Color.FromArgb(214,219,233);
            this.Top = 0;
            this.Left = 0;
            this.Width = Screen.PrimaryScreen.WorkingArea.Width;
            //this.Height = Screen.PrimaryScreen.WorkingArea.Height;

            int   cameraCount = IniStatus.Instance.CamearCount;

            tsmi = new ToolStripMenuItem[cameraCount+1];

            for(int i = 1; i <= cameraCount;i++)
            {
                tsmi[i-1] = new ToolStripMenuItem();
                tsmi[i - 1].Name = "btnCamera" + i.ToString();
                tsmi[i - 1].Text ="相机"+ i.ToString();
                tsmi[i - 1].Click += new System.EventHandler(this.视图ToolStripMenuItem_Click);
                视图ToolStripMenuItem.DropDownItems.Add(tsmi[i - 1]);
            }
            tsmi[cameraCount] = new ToolStripMenuItem();
            tsmi[cameraCount].Name = "btnCameraAll";
            tsmi[cameraCount].Text = "所有相机" ;
            tsmi[cameraCount].Click += new System.EventHandler(this.视图ToolStripMenuItem_Click);
            视图ToolStripMenuItem.DropDownItems.Add(tsmi[cameraCount]);

            set_cam_button_color(1);

            //this.TopMost = false;
            //(硬件)初始化
            InitSetting();
        }
        /// <summary>
        /// 硬件初始化
        /// </summary>
        public void InitSetting()
        {
            
            //PLC.PanasonicPLCComm.Instance.CreateCom();
        }
        #region 窗口类
        //声明
        /*Architecture*/
        public ShowUnit Frame_Show;            //显示界面
                                               /*ChildFrame*/
        public TopInfoUnit Frame_TopInfo;          //顶部信息状态栏
        public DockUnit Frame_Dock;             //左侧停靠栏
        //private CtrlCardBase cardItem = null;
        //对象创建关联
        void CreateChildFrame()
        {
            //Architecture
            Frame_Show = new ShowUnit(this);
            Frame_Dock = new DockUnit(this);
            Frame_TopInfo = new TopInfoUnit(this);
        }
        //CallBack
        //布局
        void InitLayOut()
        {

            //Point p1, p2;//p1,p2点坐标
            //Graphics g = splitContainer1.CreatGraphics();

            //g.DrawLine(new Pen(Color.Black), p1.X, p1.Y, p2.X, p2.Y);

            //Architecture
            Frame_Show.BorderStyle = BorderStyle.None;
            Frame_Show.Dock = System.Windows.Forms.DockStyle.Fill;
            //splitContainer2.Panel2.Controls.Add(Frame_Show);
            //顶部信息状态栏
            Frame_TopInfo.BorderStyle = BorderStyle.None;
            Frame_TopInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            //splitContainer1.Panel1.Controls.Add(Frame_TopInfo);

            //Dock
            //Frame_Dock.BorderStyle = BorderStyle.None;
            //Frame_Dock.Dock = System.Windows.Forms.DockStyle.Fill;
            //splitContainer2.Panel1.Controls.Add(Frame_Dock);

            this.panel2.Controls.Add(Frame_Show);


            //Frame_Dock.Visible = false;

            //Frame_Show.ShowControls(Frame_Show.Frame_Automation);
            //toolStripStatusLabel1.Text = "要退出软";
        }
        //
        #endregion

        public void MainFrame_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("确定要退出软件？请先检查工程是否修改,修改后需要保存后才能下次有效!!", "警告", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result != DialogResult.OK)
            {
                e.Cancel = true;
                return;
            }
            try
            {
                Frame_Show.OnClose();
                //Application.Exit();
                CameraManger.Close();

                PLC.PanasonicPLCComm.Instance.CloseCom();
                //关闭所有线程
                Process.GetCurrentProcess().Kill();
                Application.ExitThread();
            }
            catch (Exception ex)
            {
                //Util.writelogsss("服务器地址：//192.168.0.31:8088/WMI.asmx" + "绑定-str1-" + str1);
                Environment.Exit(0);
            }

        }

            int[] log = new int[4];
        //int act0 = 0, spd0 = 0;
        private void timerTick_Tick(object sender, EventArgs e)
        {
            toolStripStatusLabel_time.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            bool delet = false;
            DeleteOverdueSaveData(IniStatus.savaImageDay, ref delet);
            //Label_Time.Text = DateTime.Now.ToLongTimeString().ToString();
        }
        private void DeleteOverdueSaveData(int dayLimit, ref bool _deletAllFlag)
        {
            //2020-2-11 lhj 由于使用事件来推算会把没有生产的日期也算进去，所以修改为保留最近的1个文件夹的数据。
            try
            {
                if (dayLimit == 0)
                {
                    dayLimit = 1;
                }
                DirectoryInfo folder = new DirectoryInfo("D:\\生产图片\\Image");
                DirectoryInfo[] infos = folder.GetDirectories();
                FileComparer fc = new FileComparer();
                if (!_deletAllFlag)
                {

                    Array.Sort(infos, fc);
                    int temp = 0;
                    foreach (DirectoryInfo item in infos)
                    {
                        if ((DateTime.Now - item.CreationTime).Minutes == 0)
                        {
                            continue;
                        }
                        int dirLength = infos.Length;
                        if (dirLength != 0)
                        {
                            temp++;
                        }
                        if (temp > dayLimit || dirLength == 0)
                        {
                            item.Delete(true);
                        }
                    }
                    

                    //for (int i = 0; i < infos.Length; i++)
                    //{
                    //    DirectoryInfo[] infosTemp = infos[i].GetDirectories();
                    //    Array.Sort(infosTemp, fc);
                    //    int temp = 0;
                    //    foreach (DirectoryInfo item in infosTemp)
                    //    {
                    //        if ((DateTime.Now - item.CreationTime).Minutes == 0)
                    //        {
                    //            continue;
                    //        }
                    //        int dirLength = infos[i].GetDirectories().Length;
                    //        if (dirLength != 0)
                    //        {
                    //            temp++;
                    //        }
                    //        if (temp > dayLimit || dirLength == 0)
                    //        {
                    //            item.Delete(true);
                    //        }
                    //    }
                    //}
                    _deletAllFlag = true;
                }
                else
                {
                    for (int i = 0; i < infos.Length; i++)
                    {
                        DirectoryInfo[] infosTemp = infos[i].GetDirectories();
                        foreach (DirectoryInfo item in infosTemp)
                        {
                            item.Delete(true);
                        }
                        _deletAllFlag = false;
                    }
                }
            }
            catch (Exception ex)
            {
                //LogHelper.Log.Error("删除过期图片数据异常", ex);
            }
        }
        public class FileComparer : IComparer
        {
            int IComparer.Compare(Object obj1, Object obj2)
            {
                DirectoryInfo file1 = obj1 as DirectoryInfo;
                DirectoryInfo file2 = obj2 as DirectoryInfo;

                return file2.CreationTime.CompareTo(file1.CreationTime);
            }
        }
        private void 视图ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frame_Show.MenuViewClick(sender, e);
        }

        private void button_func(object sender, EventArgs e)
        {
            Button bt = sender as Button;
            switch(bt.Text)
            {
                case "保存工程":
                    button_save_file.Enabled = false;
                    Frame_Show.MenuClick(保存工程ToolStripMenuItem, e);

                    break;
                case "打开工程":
                    Frame_Show.MenuClick(打开工程ToolStripMenuItem, e);
                    break;
                case "用户登入":
                    toolStripMenuItem_login_Click(sender, e);
                    break;
                case "软键盘":
                    try
                    {
                        if (kbpr != null && !kbpr.HasExited)
                        {
                            kbpr.Kill();
                        }
                        else
                        {
                            kbpr = System.Diagnostics.Process.Start("osk.exe"); // 打开系统键盘
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("软键盘操作异常:" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    break;

                case "相机设置":
                    新建NToolStripButton_Click(相机设置ToolStripMenuItem, e);
                    break;
            }
        }
        private void set_cam_button_color(int showIdx)
        {
            button_cam1.BackColor = SystemColors.GradientInactiveCaption;
            button_cam2.BackColor = SystemColors.GradientInactiveCaption;
            button_cam3.BackColor = SystemColors.GradientInactiveCaption;
            button_cam4.BackColor = SystemColors.GradientInactiveCaption;

            switch (showIdx)
            {
                case 1:
                    button_cam1.BackColor = Color.CadetBlue;
                    break;
                case 2:
                    button_cam2.BackColor = Color.CadetBlue;
                    break;
                case 3:
                    button_cam3.BackColor = Color.CadetBlue;
                    break;
                case 4:
                    button_cam4.BackColor = Color.CadetBlue;
                    break;
            }
        }
        private void button_cam_func(object sender, EventArgs e)
        {
            Button bt = sender as Button;
            switch (bt.Text)
            {
                case "相机1":
                    set_cam_button_color(1);

                    
                    视图ToolStripMenuItem_Click(tsmi[0], e);
                    break;
                case "相机2":
                    set_cam_button_color(2);

                    视图ToolStripMenuItem_Click(tsmi[1], e);
                    break;
                case "相机3":
                    set_cam_button_color(3);

                    视图ToolStripMenuItem_Click(tsmi[2], e);
                    break;
                case "相机4":
                    set_cam_button_color(4);
                    视图ToolStripMenuItem_Click(tsmi[3], e);
                    break;
                case "所有相机":
                    视图ToolStripMenuItem_Click(tsmi[IniStatus.Instance.CamearCount], e);
                    break;
            }
        }

        //private void button_cam_func(object sender, EventArgs e)
        //{
        //    Button bt = sender as Button;
        //    switch (bt.Text)
        //    {
        //        case "相机1":
        //            视图ToolStripMenuItem_Click(tsmi[0], e);
        //            break;
        //        case "相机2":
        //            视图ToolStripMenuItem_Click(tsmi[1], e);
        //            break;
        //        case "相机3":
        //            视图ToolStripMenuItem_Click(tsmi[2], e);
        //            break;
        //        case "相机4":
        //            视图ToolStripMenuItem_Click(tsmi[3], e);
        //            break;
        //        case "所有相机":
        //            视图ToolStripMenuItem_Click(tsmi[IniStatus.Instance.CamearCount], e);
        //            break;
        //    }
        //}


        private void 打开工程ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frame_Show.MenuClick(sender, e);
        }

        private void 关于捷牛智能ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frame_Dock.Btn_About_Click(sender, e);
        }

        private void 新建NToolStripButton_Click(object sender, EventArgs e)
        {
            Frame_Show.MenuClick(sender, e);
        }


        private void 精度设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAccuracySet formAccuracySet = new FormAccuracySet();
            formAccuracySet.ShowDialog();
            Frame_Show.FrameAuto.InitBtnLayersVisible();
        }

        private void 位置补偿ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormOffset formOffset = new FormOffset();
            formOffset.ShowDialog();

        }

        private void 上部相机标定ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frame_Show.FrameAuto.ShowCalibForm();
        }
        private void 九点标定ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frame_Show.FrameAuto.Show9PCalibForm();

        }


        private void 添加工具PToolStripButton_Click(object sender, EventArgs e)
        {
            Frame_Show.AddTools(sender, e);
        }

        private void toolStripMenuItem_login_Click(object sender, EventArgs e)
        {
            Frame_Dock.btnLogin_Click(sender, e);
        }


        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if(null == Frame_Show.FrameAuto.plcFrm)
                Frame_Show.FrameAuto.plcFrm = new FormPLC();
            Frame_Show.FrameAuto.plcFrm.ShowDialog();
            Thread.Sleep(1000);
            Frame_Show.FrameAuto.plcFrm.hReceiveDataEvent.Set();
        }


        private void button_quit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void 测试位置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormInputTestPos frm = new FormInputTestPos();
            frm.ShowDialog();

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

