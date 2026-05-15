using System;
using System.Windows.Forms;
using Yoga.Frame;

namespace Yoga.Units
{
    public partial class ShowUnit : UserControl
    {
        FrmMain _pMainFrame;
        public ShowUnit(FrmMain mainframe)
        {
            _pMainFrame = mainframe;
            CreateChildFrame();
            InitializeComponent();
        }
        public AutoUnit FrameAuto;
        public IOUnit FrameIO;
        public SysConfigUnit FrameConfig;
        //public AngleResultFrame Frame_AngleResult;
        //对象创建关联
        void CreateChildFrame()
        {
            //窗口创建
           FrameAuto = new AutoUnit(_pMainFrame);
            FrameIO = new IOUnit();
            FrameConfig = new SysConfigUnit(_pMainFrame);
        }

        //布局
        void LayOutInit()
        {

            FrameAuto.BorderStyle = BorderStyle.None;
            FrameAuto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Controls.Add(FrameAuto);

            FrameIO.BorderStyle = BorderStyle.None;
            FrameIO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Controls.Add(FrameIO);

            FrameConfig.BorderStyle = BorderStyle.None;
            FrameConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Controls.Add(FrameConfig);

            FrameAuto.Show();
        }
        private void DebugFrame_Load(object sender, EventArgs e)
        {
            LayOutInit();
        }
        public void ShowControls(UserControl sender)
        {
            foreach (UserControl o in this.Controls)
            {
                if (sender == o)
                {
                    sender.Show();
                }
                else
                {
                    o.Hide();
                }
            }
        }
        public void MenuViewClick(object sender, EventArgs e)
        {
            FrameAuto.MenuViewClick(sender, e);           
        }

        public void MenuClick(object sender, EventArgs e)
        {
            FrameAuto.menuClick(sender, e);
        }

        public void AddTools(object sender, EventArgs e)
        {
            FrameAuto.btnAddTool_Click(sender, e);
        }
        public void OnClose()
        {
            FrameAuto.OnClose();
        }

        public void EnableJobStation(Tools.JobStation  jobsta)
        {
            FrameAuto.InitDgvShow(jobsta);
        }
    }
    
}
