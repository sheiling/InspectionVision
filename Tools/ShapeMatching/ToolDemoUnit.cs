using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yoga.ImageControl;

namespace Yoga.Tools.ShapeMatching
{
    public partial class ToolDemoUnit : ToolsSettingUnit
    {
        public bool locked = false;
        private ShapeMatchingTool tool;
        /// <summary>halcon窗体控制</summary>
        private HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
        private ROIController ROIController;
        public ToolDemoUnit(ShapeMatchingTool tool)
        {
            InitializeComponent();
            mView = hWndUnit1.HWndCtrl;
            ROIController = new ROIController();

            mView.NotifyIconEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            ROIController.ROINotifyEvent += new EventHandler<ViewEventArgs>(UpdateViewData);

            mView.useROIController(ROIController);

            ROIController.SetROISign(ROIOperation.Positive);
            this.tool = tool;
            locked = true;
            Init();
            base.Init(tool.Name, tool);
            locked = false;
        }

        private void Init()
        {
            //throw new NotImplementedException();
        }

        private void UpdateViewData(object sender, ViewEventArgs e)
        {
           // throw new NotImplementedException();
        }
    }
}
