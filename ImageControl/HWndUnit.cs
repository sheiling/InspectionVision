using HalconDotNet;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Yoga.ImageControl
{
    public partial class HWndUnit : UserControl
    {
        private HWndCtrl hWndCtrl;
        private string cameraName;
      
        //private bool locked;
        public HWndUnit()
        {
            InitializeComponent();
            hWindowControl1.Size = this.Size;
            
            //locked = true;
            //cmbImageShow.DataSource = System.Enum.GetNames(typeof(ResultShow));
            //cmbImageShow.SelectedIndex= cmbImageShow.FindString(HWndCtrl.ResultShow.ToString());

            //locked = false;
        }

        public HWndCtrl HWndCtrl
        {
            get
            {
                if (hWndCtrl == null)
                {
                    hWindowControl1.Size = this.Size;
                    hWndCtrl = new HWndCtrl(hWindowControl1);
                    hWndCtrl.NotifyIconEvent += MView_NotifyIconEvent;
                }

                return hWndCtrl;
            }
        }

        public string CameraMessage
        {
            get
            {
                return cameraName;
            }

            set
            {
                this.lblName.Text = value;
                this.lblName.Visible = true;
                cameraName = value;
            }
        }

        private void MView_NotifyIconEvent(object sender, ViewEventArgs e)
        {
            switch (e.ViewMessage)
            {
                case ViewMessage.MouseMove:
                    if (lblMouseMessage.Visible==false)
                    {
                        lblMouseMessage.Visible = true;
                    }
                    lblMouseMessage.Text = hWndCtrl.MousePosMessage;
                    lblMouseMessage.Refresh();
                    break;
                default:
                    break;
            }
        }
        private  string ToHexColor(Color color)
        {
            if (color.IsEmpty)
                return "#000000";
            string R = Convert.ToString(color.R, 16);
            if (R == "0")
                R = "00";
            string G = Convert.ToString(color.G, 16);
            if (G == "0")
                G = "00";
            string B = Convert.ToString(color.B, 16);
            if (B == "0")
                B = "00";
            string HexColor = "#" + R + G + B;
            return HexColor.ToUpper();
        }
        private void HWndUnit_SizeChanged(object sender, EventArgs e)
        {
            HWndCtrl.ResetWindow();
            hWndCtrl.Repaint();
        }

        private void HWndUnit_Load(object sender, EventArgs e)
        {
        }
    }
}
