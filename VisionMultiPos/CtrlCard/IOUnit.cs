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



namespace Yoga.CtrlCard
{
    public partial class IOUnit : UserControl
    {
        private CtrlCardBase cardItem;

        private List<Button> listbtOutput = new List<Button>();
        private List<Button> listbtOutput2 = new List<Button>();
        private List<Output> listOutput = new List<Output>();
        private List<Output2> listOutput2 = new List<Output2>();

        private List<Button> listbtInput = new List<Button>();
        private List<Button> listbtInput2 = new List<Button>();
        private List<Input> listInput = new List<Input>();
        private List<Input2> listInput2 = new List<Input2>();

        public IOUnit()
        {
            InitializeComponent();

            foreach (Control control in this.Controls)
            {
                if (control is Button)
                {
                    Button bt = control as Button;
                    if(bt.Name.Contains("out"))
                    {
                        listbtOutput.Add(bt);

                    }
                }
            }
        }



        private void IOUnit_Layout(object sender, LayoutEventArgs e)
        {

            int index = 0;
            foreach (int myCode in Enum.GetValues(typeof(Output)))
            {
                string strName = Enum.GetName(typeof(Output), myCode);//获取名称

                listbtOutput[index++].Text = strName;
                listOutput.Add((Output)myCode);
            }


        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if(null == cardItem)
            {
                cardItem = CtrlCardBase.CtrlCardItem;
            }
            else
            {
                bool bret = false;

                for (int i = 0; i < listInput.Count; i++)
                {
                    if ((i == listInput.Count - 1) ||
                        (Input.X报警输出 == listInput[i]) ||
                        (Input.Y报警输出 == listInput[i]) ||
                        (Input.Z报警输出 == listInput[i]) ||
                         (Input.R报警输出 == listInput[i]))

                        bret = cardItem.ReadInput(0, listInput[i], 1);
                    else
                        bret = cardItem.ReadInput(0, listInput[i], 0);

                    listbtInput[i].BackColor = bret ? Color.Red : Color.Lime;
                }

                for (int i = 0; i < listInput2.Count; i++)
                {
                    if (i == listInput2.Count - 1)
                        bret = cardItem.ReadInput(2, listInput2[i], 1);//急停
                    else
                        bret = cardItem.ReadInput(2, listInput2[i], 0);

                    listbtInput2[i].BackColor = bret ? Color.Red : Color.Lime;
                }

                for(int i = 0; i<16; i++)
                {

                    listbtOutput[i].BackColor = cardItem.GetOutput(0, i) ? Color.Red : Color.Lime;
                    listbtOutput[i+16].BackColor = cardItem.GetOutput(2, i) ? Color.Red : Color.Lime;

                }


            }
        }



    }
}
