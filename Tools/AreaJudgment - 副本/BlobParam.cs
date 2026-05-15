using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yoga.Tools.AreaJudgment
{
    public enum UseType
    {
        面积=0,
        长度=1,
        宽度 =2,
    }
    [Serializable]
    public class BlobParam
    {
        public int id;
        private UseType usetype= UseType.面积;//
        private int imgchannel=0;//
        public double trainval;//
        public double val;//
        private double min;//
        private double max;//
        public double minarea;
        public double thresmin;//
        public double thresmax;//
        public bool IsReverseJudgement;//是否反向判断
        [NonSerialized]
        public bool isOk;
        public BlobParam(int id)
        {
            this.id = id;
            usetype = UseType.面积;
            thresmin = 100;
            thresmax = 255;
            minarea = 10;
        }

        public int 序号
        {
            get { return id; }
            protected set { id = value; }
        }
        public double 训练值
        {
            get { return trainval; }
            protected set { trainval = value; }
        }

        public double 测试值
        {
            get { return val; }
            protected set { val = value; }
        }
        public double 最小值
        {
            get { return min; }
            set { min = value; }
        }
        public bool IsOK
        {
            get
            {
                return isOk;
            }
            set
            {
                isOk = value;
            }
        }


    }
}
