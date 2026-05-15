using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using Yoga.ImageControl;

namespace Yoga.Frame
{
    public partial class FormTest : Form
    {

        /// <summary>halcon窗体控制</summary>
        public HWndCtrl mView;
        /// <summary>ROI 管理控制</summary>
		public ROIController ROIController;
        HRegion hregion;
        HObject TrainImage=null;
        public FormTest()
        {
            InitializeComponent();

            mView = hWndUnit1.HWndCtrl;
            ROIController = new ROIController();
            mView.NotifyIconEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            ROIController.ROINotifyEvent += new EventHandler<ViewEventArgs>(UpdateViewData);
            mView.useROIController(ROIController);

            ROIController.SetROISign(ROIOperation.Positive);

        }


        private void UpdateViewData(object sender, ViewEventArgs e)
        {
            switch (e.ViewMessage)
            {
                case ViewMessage.ChangedROISign:
                case ViewMessage.DeletedActROI:
                case ViewMessage.DelectedAllROIs:
                case ViewMessage.UpdateROI:
                case ViewMessage.ActivatedROI:
                case ViewMessage.CreatedROI:
                    bool genROI = ROIController.DefineModelROI();
                    hregion =  ROIController.GetModelRegion();
                    ROI searchRoi = ROIController.ROIList.Find(x => x.OperatorFlag == ROIOperation.None);
                    if (searchRoi != null)
                    {
                        //tool.SearchRegion = searchRoi.GetRegion();
                        //tool.ROIList = ROIController.ROIList;
                        //ShowModelGraphics();
                    }
                    break;
                case ViewMessage.ErrReadingImage:

                    break;
                default:
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ROIController.SetROIShape(new ROIRectangle1());

        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void FormTest_Load(object sender, EventArgs e)
        {
            mView.ClearList();
            mView.AddIconicVar(TrainImage);
            mView.Repaint();

        }
    }
}
