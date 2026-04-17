using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yoga.Tools.PinCheck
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
        private string thename = "";//

        public double trainval;//
        private double val;//
        private double min;//
        private double max=-1;//
        public double minarea;
        public double thresmin;//
        public double thresmax;//
        public int opencircle;//
        public int closecircle;//


        [NonSerialized]
        public double row = 0.0;
        [NonSerialized]
        public double col = 0.0;

        private bool isReverseJudgement;//是否反向判断
        [NonSerialized]
        public bool isOk;
        public BlobParam(int id)
        {
            this.id = id;
            usetype = UseType.面积;
            thresmin = 100;
            thresmax = 255;
            minarea = 10;
            opencircle = 0;
            closecircle = 0;
        }

        public int Num
        {
            get { return id; }
            protected set { id = value; }
        }

        [Browsable(false)]
        public double Trainval
        {
            get { return trainval; }
            protected set { trainval = value; }
        }

        public double Value
        {
            get { return val; }
            set { val = value; }
        }
        public double Min
        {
            get { return min; }
            set { min = value; }
        }
        public double Max
        {
            get { return max; }
            set { max = value; }
        }
        public bool Invert
        {
            get { return isReverseJudgement; }
            set { isReverseJudgement = value;}
        }
        public string Name
        {
            get { return thename; }
            set { thename = value; }
        }
        public bool IsOK
        {
            get
            {
                return isOk;
            }
            protected  set
            {
                isOk = value;
            }
        }
    }


    [Serializable]
    public class PositionParam
    {
        public int id;
        private UseType usetype = UseType.面积;//
        private int imgchannel = 0;//
        private string thename = "";//

        public double trainval;//
        private int p1;//c
        private int p2;//c

        private double val;//
        private double score=10;//
        private double shilft=0;//

        private double up=0;//
        private double down = 100;//
        public double minarea;
        public double thresmin;//
        public double thresmax;//
        public int opencircle;//
        public int closecircle;//


        private bool isReverseJudgement;//是否反向判断
        [NonSerialized]
        public bool isOk;
        public PositionParam(int id)
        {
            this.id = id;
            usetype = UseType.面积;
            thresmin = 100;
            thresmax = 255;
            minarea = 10;
            opencircle = 0;
            closecircle = 0;
        }

        public int Num
        {
            get { return id; }
            protected set { id = value; }
        }

        [Browsable(false)]
        public double Trainval
        {
            get { return trainval; }
            protected set { trainval = value; }
        }

        public int P1
        {
            get { return p1; }
            set { p1 = value; }
        }
        public int P2
        {
            get { return p2; }
            set { p2 = value; }
        }

        public double Value
        {
            get { return val; }
            set { val = value; }
            //protected set { val = value; }

        }
        public double Score
        {
            get { return score; }
            set { score = value; }
        }

        public double Up
        {
            get { return up; }
            set { up = value; }
        }
        public double Down
        {
            get { return down; }
            set { down = value; }
        }
        public double Shilft
        {
            get { return shilft; }
            set { shilft = value; }
        }
        //public bool Invert
        //{
        //    get { return isReverseJudgement; }
        //    set { isReverseJudgement = value; }
        //}
        public string Name
        {
            get { return thename; }
            set { thename = value; }
        }
        public bool IsOK
        {
            get
            {
                return isOk;
            }
            protected set
            {
                isOk = value;
            }
        }
    }
}
