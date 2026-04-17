using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GlassDemo;
using System.Threading;

namespace Yoga.CtrlCard
{
    public partial class AxisPosUnit : UserControl
    {

        private CtrlCardBase cardItem = null;

        private bool bClose = false;
        Thread ThreadCardMonitor;
        List<Label> listLabel = new List<Label>();

        public delegate void TestDelegate(int idx, int val);

        public TestDelegate mainThread;


        public AxisPosUnit()
        {
            InitializeComponent();

            //Control.CheckForIllegalCrossThreadCalls = false;//线程里面设置控件的值需要加这个

            mainThread += UpdataUi;

        }
        public void UpdataUi(int idx, int val)
        {
            listLabel[idx].Text = val.ToString();
        }

        private void CardMonitorProc()
        {
            int log0 = 0, act0 = 0, spd0 = 0;
            while (true)
            {
                if (bClose)
                {
                    bClose = false;
                    return;
                }

                Thread.Sleep(2);

                for (int i = 1; i <= 4; i++)
                {
                    cardItem.GetCurrentInf(0, (Axis)i, out log0, out act0, out spd0);
                    if (bClose)
                    {
                        bClose = false;
                        return;
                    }

                    UpdataUi(i - 1, log0);
                }
            }
        }
        public void OnClose()
        {
            bClose = true;
            Thread.Sleep(10);
            if (null != ThreadCardMonitor)
                ThreadCardMonitor.Abort();
        }
        private void AxisPosUnit_Load(object sender, EventArgs e)
        {
            listLabel.Add(label_X);
            listLabel.Add(label_Y);
            listLabel.Add(label_Z);
            listLabel.Add(label_R);

        }

        public void SetCard(CtrlCardBase card)
        {
            cardItem = card;
            ThreadCardMonitor = new Thread(CardMonitorProc);
            ThreadCardMonitor.IsBackground = true;
            ThreadCardMonitor.Start();

        }


    }
}
