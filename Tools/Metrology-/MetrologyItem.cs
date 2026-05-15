using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yoga.Tools.Metrology
{
    [Serializable]
   public class MetrologyItem
    {
        public int  mode=0;
        public string toolitem1;
        public string toolitem2;
        private string name;//
        private double val;//
        private double standrdval;
        private double minval=0.3;
        private double maxval=-0.3;

        public MetrologyItem(int mode, string item1,string item2,string name,double val)
        {
            this.mode = mode;
            this.toolitem1 = item1;
            this.toolitem2 = item2;
            this.name = name;
            this.val = val;
            this.standrdval = val;
        }

        public string 测量项
        {
            get { return name; }
            set { name = value; }
        }
        public double 测量值
        {
            get { return val; }
            protected set { val = value; }
        }
        public double 标准值
        {
            get { return standrdval; }
            set { standrdval = value; }
        }
        public double 上公差
        {
            get { return minval; }
            set { minval = value; }
        }
        public double 下公差
        {
            get { return maxval; }
            set { maxval = value; }
        }

    }
}
