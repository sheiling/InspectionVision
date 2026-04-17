using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.Tools;

namespace GlassDemo
{
    public enum Axis
    {
        X = 1,
        Y = 2,
        Z = 3,
        R = 4,

        A = 1,
        B = 2,
        C = 3,
        D = 4,
    }

    public enum Station
    {
        None = 0,
        左工位 = 1,
        右工位 = 2,
    }


    public enum RUNMODE
    {
        LinkAge = 0,
        Sym_Absolute,
        Sym_Relative,
        Sym_InpMove,
    }


    public enum Input
    {
        左吸嘴真空 = 3,
        左吸嘴气缸上 = 5,
        左吸嘴气缸下 = 4,
        右吸嘴真空 = 9,
        右吸嘴气缸上 = 10,
        右吸嘴气缸下 = 11,
        X报警输出 = 24,
        Y报警输出 = 25,
        Z报警输出 = 26,
        R报警输出 = 27,
        左送料器点动 = 28,
        左送料器压紧 = 29,
        左送料器清零 = 30,
        急停 = 31,
    }

    public enum Input2
    {
        左送料器气缸下 = 2,
        左送料器气缸上 = 3,
        右送料器气缸下 = 4,
        右送料器气缸上 = 5,
        左收放料光纤 = 8,
        夹具真空表 = 9,
        上左接近开关 = 10,
        上右接近开关 = 11,
        顶升磁性开关上 = 16,
        顶升磁性开关下 = 17,

        右收放料光纤 = 20,
        下左接近开关 = 22,
        下右接近开关 = 23,
        右送料器点动 = 24,
        右送料器压紧 = 25,
        右送料器清零 = 26,
        启动 = 28,
        暂停 = 29,
        停止 = 30,
        急停2 = 31,
    }

    public enum Output
    {
        NONE = -1,
        红灯 = 0,
        黄灯 = 1,
        绿灯 = 2,
        上相机外触发 = 3,
        使能X轴 = 4,
        使能Y轴 = 5,
        使能Z轴 = 6,
        使能R轴 = 7,
        X轴报警清除 = 8,
        Y轴报警清除 = 9,
        Z轴报警清除 = 10,
        R轴报警清除 = 11,
        Z轴刹车 = 12,
        上皮带线 = 13,
        下皮带线 = 14,
        下相机外触发 = 15,
    }

    public enum Output2
    {
        皮带线上左气缸 = 0,
        皮带线上右气缸 = 1,
        皮带线下左气缸 = 2,
        皮带线下右气缸 = 3,
        夹具气缸 = 4,
        夹具真空 = 5,
        左压紧气缸 = 6,
        左压料真空 = 7,
        右压紧气缸 = 8,
        右压料真空 = 9,
        左吸嘴气缸 = 10,
        左吸嘴真空 = 11,
        左吸嘴吹气 = 12,
        右吸嘴气缸 = 13,
        右吸嘴真空 = 14,
        右吸嘴吹气 = 15,
    }

    public class CardEventArgs : EventArgs
    {
        public readonly Station station;//工位号
        public readonly int num;//点位号

        public CardEventArgs(Station parStation, int parNum)
        {
            station = parStation;
            num = parNum;
        }
    }

    public class CalibEventArgs : EventArgs
    {
        public readonly int row;//
        public readonly int col;//

        public readonly int gapRow;//
        public readonly int gapCol;//

        public CalibEventArgs(int r, int c,int gr,int gc)
        {
            row = r;
            col = c;
            gapRow = gr;
            gapCol = gc;
        }
    }


    public class CCData
    {
        public int cameraIndex;
        public  tagPos2  offsetpos;
        public CCData(int idx, tagPos2 p)
        {
            cameraIndex = idx;
            offsetpos = p;
        }
    }

    public abstract class CtrlCardBase
    {
        private static CtrlCardBase cardItem;

        private bool bStopRun = false;
        public virtual bool StopRunFlag
        {
           get { return bStopRun; }
            set { bStopRun = value; }
        }

        public static CtrlCardBase CtrlCardItem
        {
            get { return cardItem; }
            set { cardItem = value; }
        }

        //public List<tagPos2> listCcData1 = new List<tagPos2>();
        //public List<tagPos2> listCcData2 = new List<tagPos2>();

        public Dictionary<int, List<tagPos2>> dicCcData = new Dictionary<int, List<tagPos2>>();

        public abstract CtrlCardBase GetInstance();
        public abstract int InitCard(string filename);
        public abstract void CloseCard();

        //public abstract bool[] ReadInput(int cardNo, int num, int mode);
        public abstract bool ReadInput(int cardNo, Input num, int mode);
        public abstract bool ReadInput(int cardNo, Input2 num, int mode);
        public abstract bool ReadInput(int cardNo, int num, int mode);

        public abstract bool WriteOutput(int cardNo, int num, int val);

        public abstract bool GetOutput(int cardNo, int num);
        public abstract int GetCurrentInf(Int32 cardNo, Axis axis, out Int32 LogPos, out Int32 ActPos, out Int32 Speed);
        public abstract int GetStatus(int cardNo, Axis axis, int mode);
        public abstract void OnMove(int cardNo, Axis axis, double startV, double speed, int add, int pulse, RUNMODE runmode, double tacc=0.1,double decc=0.1, double vacc=0.1);
        public abstract void OnWaitAxisStoping(int cardNo, Axis axis1, Axis axis2 =0, Axis axis3 =0, Axis axis4 =0, Axis axis5 =0, Axis axis6 =0);

        public abstract void OnInpMove2(int cardNo, Axis axis1, Axis axis2, int pluse1, int pluse2, int lspd, int hspd, RUNMODE runmode = RUNMODE.Sym_Absolute, double tacc=0.1);
        public abstract void OnInpMove3(int cardNo, Axis axis1, Axis axis2, Axis axis3, int pluse1, int pluse2, int pluse3, int lspd, int hspd, RUNMODE runmode = RUNMODE.Sym_Absolute, double tacc = 0.1);

        public abstract void OnWaitInpStoping(int cardNo,int axis);

        public abstract void OnStop(int cardNo, Axis axis);
        public abstract bool Go_Home();
        public abstract void Run();
        public abstract void StopRun();
        public abstract void RunCatchPartToCamPos(int lspd, int hspd);
        public abstract void CalibEvent(object sender, CalibEventArgs e);

        public abstract bool OnDetachPartOnce(Station station);
        public abstract void OnCCDFinish(int ccdIndex);//


        object o = new object();
        public  void OnSetPos(int ccdIndex, tagPos2 pos)
        {
            lock (o)
            {
                if (dicCcData.ContainsKey(ccdIndex) == false)
                {
                    List<tagPos2> listpos2 = new List<tagPos2>();
                    listpos2.Add(pos);
                    dicCcData.Add(ccdIndex, listpos2);
                }
                else
                {
                    dicCcData[ccdIndex].Add(pos);
                }
            }
        }
    }
}
