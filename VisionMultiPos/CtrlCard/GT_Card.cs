using System;
using System.Collections.Generic;
//using System.Linq;
using System.Text;
using GlassDemo;
namespace GlassDemo
{
    static class GT_Card
    {
        /// <summary>
        /// Relative 相对运动 Keep jog持续运动 Absolute 绝对运动
        /// </summary>
        public enum MoveType
        {
            Relative,
            Keep,
            Absolute,
            HardStop,
            SmoothStop
        }

        /// <summary>
        /// //获取数字量输入状态,0-正极限状态；1-负极限状态；2-驱动报警；3-原点状态；4通用输入；5-电机到位；10轴使能；11报警解除；12输出状态
        /// </summary>
        public enum StateType
        {
            PositiveState = 0,
            NegativeState = 1,
            AlarmState = 2,
            OriState = 3,
            InputState = 4,
            AxisArrive = 5,

            AxisOn = 10,
            AlarmClear = 11,
            OutputState = 12,
        }


        public static string ReturnResult(short nValue)
        {
            switch (nValue)
            {
                case 1:
                    return "CammandError<--";
                case 2:
                    return "NoLicense<--";
                case 7:
                    return "CammandParamError<--";
                case -1:
                    return "CommunicationFailure<--";
                case -5:
                    return "ConfigError<--";
                case -6:
                    return "OpenFail<--";
                case -7:
                    return "NoResponse<--";
                case 0:
                    return "Success<--";
                default:
                    return "UnknownError<--";
            }
        }



        public static short InitCard(string fileName)
        {
            short result = 0;
            try
            {
               
                result = mc.GT_Close();
                result = mc.GT_Open(0, 1);
                result = mc.GT_Reset();
                result = mc.GT_LoadConfig(fileName);
                result = mc.GT_ClrSts(1, 4);
                //result = mc.GT_AxisOn(1);
                //result = mc.GT_AxisOn(2);
                //result = mc.GT_AxisOn(3);
                //result = mc.GT_AxisOn(4);
                mc.GT_Stop(1 << 0, 1 << 0);
                mc.GT_Stop(1 << 1, 1 << 1);
                mc.GT_Stop(1 << 2, 1 << 2);
                mc.GT_Stop(1 << 3, 1 << 3);

                //short rtn;
                //mc.GT_Close();                           //关闭运动控制器
                //rtn = mc.GT_Open(0, 1);                  //打开运动控制器。参数必须为（0,1），不能修改。
                //rtn += mc.GT_Reset();                    //复位运动控制器。
                //rtn += mc.GT_LoadConfig("GTS800.cfg");   //配置运动控制器。配置文件由mct2008软件生成。
                ////参数：1.配置文件的全路径。
                //rtn += mc.GT_ClrSts(1, 4);               //清除各轴状态
                ////参数：1.要清除状态轴的起始轴号。2.轴数量
                ////注意：GTS运动控制器软件的轴号1~8,分别对应端子板的CN1~CN8      
                //if (rtn != 0)
                //{

                //}
                ////伺服电机需要驱动器使能信号，步进电机可省去
                //rtn = mc.GT_AxisOn(1);                   //使能，参数：轴号
                //rtn = mc.GT_AxisOff(1);                  //去掉使能，参数：轴号
            }
            catch (Exception e)
            {
               string ss =  e.Message;
                return result;
            }
            return result;
        }


        public static bool Go_Home(short Axis, int Pos, double Vel, double Acc, int Offset)
        {
            int pSts;
            uint pClock;
            try
            {
                mc.GT_ClrSts(Axis, 4);

                mc.GT_ZeroPos(Axis, 1);
                mc.TTrapPrm trapParam;
                mc.GT_PrfTrap(Axis);
                mc.GT_GetTrapPrm(Axis, out trapParam);
                trapParam.acc = Acc;
                trapParam.dec = Acc;
                mc.GT_SetTrapPrm(Axis, ref trapParam);
                mc.GT_SetVel(Axis, Vel);
                mc.GT_SetPos(Axis, Pos);
                mc.GT_Update(1 << Axis - 1);
                //mc.GT_GetEncPos()
                do
                {
                    mc.GT_GetSts(Axis, out pSts, 1, out pClock);
                } while ((pSts & (1 << 10)) != 0);

                mc.GT_ZeroPos(Axis, 1);
                mc.GT_ClrSts(Axis, 4);
                mc.GT_GetTrapPrm(Axis, out trapParam);
                trapParam.acc = Acc;
                trapParam.dec = Acc;
                mc.GT_SetTrapPrm(Axis, ref trapParam);
                mc.GT_SetVel(Axis, Vel);
                mc.GT_SetPos(Axis, Offset);
                mc.GT_Update(1 << Axis - 1);
                do
                {
                    mc.GT_GetSts(Axis, out pSts, 1, out pClock);
                } while ((pSts & (1 << 10)) != 0);
                mc.GT_ZeroPos(Axis, 1);
                mc.GT_ClrSts(Axis, 4);


                mc.GT_GetTrapPrm(Axis, out trapParam);
                trapParam.acc = Acc*0.5;
                trapParam.dec = Acc*0.4;
                mc.GT_SetTrapPrm(Axis, ref trapParam);
                mc.GT_SetVel(Axis, Vel*0.1);
                mc.GT_SetPos(Axis, -Offset);
                mc.GT_Update(1 << Axis - 1);
                do
                {
                    mc.GT_GetSts(Axis, out pSts, 1, out pClock);
                } while ((pSts & (1 << 10)) != 0);
                mc.GT_ZeroPos(Axis, 1);
            }
            catch
            {
                return false;
            }
            return true;
        }


        /// <summary>
        /// 根据信号类型获取输入信号
        /// </summary>
        /// <param name="stateType"></param>
        /// <returns></returns>
        public static bool[] GetState(StateType stateType)
        {
            int diState = 0;
            string diStr = "";
            //获取数字量输入状态,0-正极限状态；1-负极限状态；2-驱动报警；3-原点状态；4通用输入；5-电机到位；
            if ((int)stateType >= 10)
            {
                mc.GT_GetDo(Convert.ToInt16(stateType), out diState);
            }
            else
            {
                mc.GT_GetDi(Convert.ToInt16(stateType), out diState);
            }

            //转换为二进制字符串
            if (stateType == StateType.InputState || stateType == StateType.OutputState)
            {
                diStr = Convert.ToString(diState, 2).PadLeft(16, '0');
            }
            else if (stateType == StateType.AxisArrive || stateType == StateType.AxisOn)
            {
                diStr = Convert.ToString(diState, 2).PadLeft(4, '0');
            }
            else
            {
                diStr = Convert.ToString(diState, 2).PadLeft(8, '0');
            }
            #region 判断是否为真，并返回
            bool[] state = new bool[diStr.Length];
            //正限位
            for (int i = 0; i < diStr.Length; i++)
            {
                string strtemp = diStr.Substring(diStr.Length - (i + 1), 1);
                state[i] = strtemp.Equals("0");
            }
            return state;
            #endregion
        }



        /// </summary>
        /// <param name="Axis">轴号</param>
        /// <param name="MoveType">移动模式 （相对，绝对，持续）</param>
        /// <param name="Taget">目标</param>
        /// <param name="Vel">目标速度</param>
        /// <param name="Acc">加速度</param>
        /// <param name="Dec">减速度</param>
        /// <param name="VelStart">初始速度</param>
        /// <param name="SmoothTime">加减速时间</param>
        /// <returns></returns>
        public static bool Move(short Axis, MoveType MoveType, int Taget, double Vel, double Acc, double Dec, double VelStart, short SmoothTime)
        {
            double nPos;
            double pVal;
            uint pClock;
            mc.TTrapPrm traParam;
            mc.TJogPrm jogParam;
            //清除当前轴报警
            mc.GT_ClrSts(Axis, 1);
            switch (MoveType)
            {
                case MoveType.Relative:

                    //mc.TTrapPrm trap;              //设置点位模式参数
                    //trap.acc = 1;                      //加速度
                    //trap.dec = 1;                      //减速度
                    //trap.smoothTime = 5;               //平滑时间
                    //trap.velStart = 3;                 //起跳速度
                    //mc.GT_ClrSts(1, 8);            //运动之前必须调用此函数清除轴状态
                    //mc.GT_PrfTrap(1);              //设置轴为点位模式，参数：轴号
                    //mc.GT_SetTrapPrm(1, ref trap); //设置运动参数
                    //mc.GT_SetVel(1, 10);           //设置运动速度
                    //mc.GT_SetPos(1, 1000);        //设置运动距离，参数为绝对位置，即轴运动到10000这个位置。
                    //mc.GT_Update(0x1);             //启动运动

                    //设置点位模式启动
                    mc.GT_ClrSts(1, 8);            //运动之前必须调用此函数清除轴状态
                    mc.GT_GetPrfPos(Axis, out nPos, 1, out pClock);

                    mc.GT_GetAxisPrfPos(Axis, out pVal, 1, out pClock);
                    mc.GT_PrfTrap(Axis);
                    mc.GT_GetTrapPrm(Axis, out traParam);
                    //设置目标参数
                    traParam.acc = Acc;
                    traParam.dec = Dec;
                    traParam.velStart = VelStart;
                    traParam.smoothTime = SmoothTime;
                    mc.GT_SetTrapPrm(Axis, ref traParam);
                    //设置目标位置及目标速度
                    mc.GT_SetVel(Axis, Vel);
                    mc.GT_SetPos(Axis, Convert.ToInt32(nPos) + Taget);
                   short sret =  mc.GT_Update(1 << Axis - 1);
                    //mc.GT_Update(0x1);
                    break;
                case MoveType.Absolute:
                    //设置点位模式启动
                    mc.GT_PrfTrap(Axis);
                    mc.GT_GetTrapPrm(Axis, out traParam);
                    //设置目标参数
                    traParam.acc = Acc;
                    traParam.dec = Dec;
                    traParam.velStart = VelStart;
                    traParam.smoothTime = SmoothTime;
                    mc.GT_SetTrapPrm(Axis, ref traParam);
                    //设置目标位置及目标速度
                    mc.GT_SetVel(Axis, Vel);
                    mc.GT_SetPos(Axis, Taget);
                    mc.GT_Update(1 << Axis - 1);
                    break;
                case MoveType.Keep://
                    //选中选择的轴 位置清零
                    mc.GT_ZeroPos(Axis, 1);
                    mc.GT_PrfJog(Axis);
                    mc.GT_GetJogPrm(Axis, out jogParam);
                    jogParam.acc = Acc;
                    jogParam.dec = Dec;
                    mc.GT_SetJogPrm(Axis, ref jogParam);
                    mc.GT_SetVel(Axis, Vel);
                    mc.GT_Update(1 << (Axis - 1));
                    return false;//持续运动一直不停 所以为false

                case MoveType.HardStop:
                    mc.GT_Stop(1 << Axis - 1, 1 << Axis - 1);
                    return true;
                case MoveType.SmoothStop:
                    mc.GT_Stop(1 << Axis - 1, 0 << Axis - 1);
                    return true;
                default:
                    return false;
            }
            if (MoveType == MoveType.Relative || MoveType == MoveType.Absolute)
            {
                int pSts;
                do
                {
                    mc.GT_GetSts(Axis, out pSts, 1, out pClock);
                } while ((pSts & (1 << 10)) != 0);
            }
            return true;
        }
    }
}
