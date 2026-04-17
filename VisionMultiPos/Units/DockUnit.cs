using System;
using System.Reflection;
using System.Windows.Forms;
using Yoga.Frame;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Yoga.Units
{
    public partial class DockUnit : UserControl
    {
        FrmMain _pMainFrame;
        //Process kbpr;
        public DockUnit(FrmMain mainframe)
        {
            _pMainFrame = mainframe;
            InitializeComponent();
        }
        private void Btn_Quit_Click(object sender, EventArgs e)
        {
            _pMainFrame.Close();
        }


        private void Btn_IO_Click(object sender, EventArgs e)
        {
            _pMainFrame.Frame_Show.ShowControls(_pMainFrame.Frame_Show.FrameIO);
        }


        private void Btn_Automation_Click(object sender, EventArgs e)
        {
            _pMainFrame.Frame_Show.ShowControls(_pMainFrame.Frame_Show.FrameAuto);
        }

        private void button_CtrlCard_Click(object sender, EventArgs e)
        {
            //Yoga.Frame.CtrlCard CtrlCard = new Yoga.Frame.CtrlCard();
            //CtrlCard.ShowDialog();


        }

        public void Btn_About_Click(object sender, EventArgs e)
        {
            frmAbout about = new frmAbout();
            about.ShowDialog();
        }

        private void Clock_Tick(object sender, EventArgs e)
        {
            //Label_Date.Text = DateTime.Now.Date.ToString("yyyy/MM/dd");
            //Label_Time.Text = DateTime.Now.ToLongTimeString().ToString();
        }

        private void DockFrame_Load(object sender, EventArgs e)
        {
            //int ii = 0;
            string version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
            string time = System.IO.File.GetLastWriteTime(this.GetType().Assembly.Location).
                ToString("yy_MM_dd");
            Label_Version.Text = "V"+ version+"\r\n"+time;
        }
        public void btnLogin_Click(object sender, EventArgs e)
        {
            frmLogin Frame_Login = new frmLogin();
            bool isLogin = false;
            if (Frame_Login.ShowDialog() != DialogResult.OK)
            {
              StatusManger.Instance.IsLogin=  isLogin = false;
                //_pMainFrame.Frame_Show.FrameAuto.LoginSetting(false);
                //btnSetting.Enabled = false;
                //return;
            }
            else
            {
                StatusManger.Instance.IsLogin = isLogin = true;
                timerLogin.Interval = 90000* IniStatus.Instance.LogionDelay;
                timerLogin.Enabled = true;
            }

            LoginSetting(isLogin);
        }

        public void LoginSetting(bool isLogin)
        {
            _pMainFrame.Frame_Show.FrameAuto.LoginSetting(isLogin);
            btnStopRun.Enabled = isLogin;

           // Btn_Quit.Enabled = isLogin;
        }
        private void btnSetting_Click(object sender, EventArgs e)
        {
            _pMainFrame.Frame_Show.ShowControls(_pMainFrame.Frame_Show.FrameConfig);
        }

        private void Btn_START_RUN_Click(object sender, EventArgs e)
        {
            Btn_START_RUN.Enabled = false;
            //button_RESET_RUN.Enabled = false;
            _pMainFrame.Frame_Show.FrameAuto.button_run_Click(sender,e);
        }


        private /*async*/ void button_RESET_RUN_Click(object sender, EventArgs e)
        {
            //button_RESET_RUN.Enabled = false;
            //Btn_START_RUN.Enabled = false;
            //await Task.Run(() =>
            //{
            //    _pMainFrame.Frame_Show.FrameAuto.button_reset_Click(sender, e);
            //});

            //button_RESET_RUN.Enabled = true;
            //Btn_START_RUN.Enabled= true;
            frmAbout about = new frmAbout();

            about.ShowDialog();

        }

        private void btnStopRun_Click(object sender, EventArgs e)
        {
            btnStopRun.Enabled = false;
            //_pMainFrame.Frame_Show.FrameAuto.button2_Click(sender,e);

            //button_RESET_RUN.Enabled = true;
            _pMainFrame.Frame_Show.FrameAuto.button_stop_Click(sender, e);

            Btn_START_RUN.Enabled = true;
            btnStopRun.Enabled = true;
        }

        private void button_data_DEL_ALL_Click(object sender, EventArgs e)
        {
            _pMainFrame.Frame_Show.FrameAuto.btnDeleteResult_Click(sender,e);
        }


        private void btnSoftKeyBoard_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (kbpr != null && !kbpr.HasExited)
            //    {
            //        kbpr.Kill();
            //    }
            //    else
            //    {
            //        kbpr = System.Diagnostics.Process.Start("osk.exe"); // 打开系统键盘
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("软键盘操作异常:" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }

        private void timerLogin_Tick(object sender, EventArgs e)
        {
            StatusManger.Instance.IsLogin  = false;

            LoginSetting(false);
            timerLogin.Enabled = false;
        }
    }
}
