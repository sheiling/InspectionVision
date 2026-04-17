using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

using GlassDemo;
namespace Yoga.CtrlCard
{
    public partial class AxisInfoUnit : UserControl
    {
        //ADTCtrlCard adtCard = new ADTCtrlCard();

        private CtrlCardBase cardItem = null;

        private bool bClose = false;
        List<TextBox> listTextBox1 = new List<TextBox>();
        List<TextBox> listTextBox2 = new List<TextBox>();
        List<TextBox> listTextBox3 = new List<TextBox>();

        List<Button> listButton = new List<Button>();
        Thread ThreadCardMonitor;
        public AxisInfoUnit()
        {
            InitializeComponent();
            Control.CheckForIllegalCrossThreadCalls = false;
            listTextBox1.Add( textBox1);
            listTextBox1.Add( textBox4);
            listTextBox1.Add( textBox7);
            listTextBox1.Add( textBox10);
            listTextBox1.Add( textBox13);
            listTextBox1.Add( textBox16);
            listTextBox1.Add( textBox19);
            listTextBox1.Add(textBox22);

            listTextBox2.Add( textBox2);
            listTextBox2.Add( textBox5);
            listTextBox2.Add( textBox8);
            listTextBox2.Add( textBox11);
            listTextBox2.Add( textBox14);
            listTextBox2.Add( textBox17);
            listTextBox2.Add( textBox20);
            listTextBox2.Add(textBox23);

            listTextBox3.Add(textBox3);
            listTextBox3.Add( textBox6);
            listTextBox3.Add( textBox9);
            listTextBox3.Add( textBox12);
            listTextBox3.Add( textBox15);
            listTextBox3.Add( textBox18);
            listTextBox3.Add( textBox21);
            listTextBox3.Add(textBox24);

            listButton.Add(button1);
            listButton.Add(button2);
            listButton.Add(button3);
            listButton.Add(button4);
            listButton.Add(button5);
            listButton.Add(button6);
            listButton.Add(button7);
            listButton.Add(button8);
            listButton.Add(button9);
            listButton.Add(button10);
            listButton.Add(button11);
            listButton.Add(button12);
            listButton.Add(button13);
            listButton.Add(button14);
            listButton.Add(button15);
            listButton.Add(button16);
            listButton.Add(button17);
            listButton.Add(button18);
            listButton.Add(button19);
            listButton.Add(button20);
            listButton.Add(button21);
            listButton.Add(button22);
            listButton.Add(button23);
            listButton.Add(button24);
        }


        private void AxisInfoUnit_Load(object sender, EventArgs e)
        {

        }
        public void SetCard(CtrlCardBase  card)
        {
            cardItem = card;
            ThreadCardMonitor = new Thread(CardMonitorProc);
            ThreadCardMonitor.IsBackground = true;
            ThreadCardMonitor.Start();
        }

        public void OnClose()
        {
            bClose = true;
            Thread.Sleep(10);
            ThreadCardMonitor.Abort();
        }
        

        private  void CardMonitorProc()
        {
            while(true)
            {
                if (bClose)
                {
                    bClose = false;
                    return ;
                }
                    
                Thread.Sleep(5);
                int log0, act0, spd0;
                int log1, act1, spd1;

                for (int i = 1; i <= 4; i++)
                {

                    cardItem.GetCurrentInf(0, (Axis)i, out log0, out act0, out spd0);
                    cardItem.GetCurrentInf(2, (Axis)i, out log1, out act1, out spd1);
                    if (bClose)
                    {
                        bClose = false;
                        return;
                    }

                    listTextBox1[i - 1].Text = log0.ToString();
                    listTextBox1[i - 1 + 4].Text = log1.ToString();

                    listTextBox2[i - 1].Text = act0.ToString();
                    listTextBox2[i - 1 + 4].Text = act1.ToString();

                    listTextBox3[i - 1].Text = spd0.ToString();
                    listTextBox3[i - 1 + 4].Text = spd1.ToString();

                    //for(int n=0; n < 12; n++)
                    //{
                    //    bool bcheck1 = cardItem.ReadInput(0, inputNum[n], 0);
                    //    bool bcheck2 = cardItem.ReadInput(1, inputNum[n], 0);

                    //    listButton[n].BackColor = bcheck1 ? Color.Red : Color.Green;
                    //    listButton[12+n].BackColor = bcheck2 ? Color.Red : Color.Green;

                    //}
                }
                //else if (ctrlCardName == GUGAO_CARD)
                //{

                //}
            }
        }

        // 卡1所有轴输入点
        int[] inputNum = { 0, 1, 2, 6, 7, 8, 12, 13, 14, 18, 19, 20 };

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (null != cardItem)
            {
                for (int i = 0; i < inputNum.Length;i++)
                {
                    listButton[i].BackColor = cardItem.ReadInput(0, inputNum[i], 0) ? Color.Red: Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
                }

            }


        }
    }
}

