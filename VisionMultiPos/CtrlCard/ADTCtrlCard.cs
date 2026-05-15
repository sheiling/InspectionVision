using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Yoga;
using Yoga.Camera;
using Yoga.Common;
using Yoga.Tools;

namespace GlassDemo
{
    public class ADTCtrlCard
    {
        Int32 Result = -1;
        const Int32 MAXAXIS = 4;
        public Int32 m_cardno = 0;

        public int CardNo
        {
           private  get
            {
            return m_cardno;
            }
            set
            {
                m_cardno = value;
            }
        }

        /*******************初始化函数************************

            该函数中包含了控制卡初始化常用的库函数，这是调用
    
            其他函数的基础，所以必须在示例程序中最先调用
    
            返回值<=0表示初始化失败，返回值>0表示初始化成功

        *****************************************************/
        public Int32 Init_Board()
        {

            Result = adt8940a1.adt8940a1_initial();         //卡初始化函数    

            if (Result <= 0) return Result;

            return Result;

        }


        /**********************设置速度模块***********************

            依据参数的值，判断是匀速还是加减速
	
            设置轴的初始速度、驱动速度和加速度

            参数：axis   -轴号

                  startv -初始速度

                  speed  -驱动速度

                  add    -加速度
		  
                 tacc   -加速时间
    
            返回值=0正确，返回值=1错误

        *********************************************************/
        public Int32 Setup_Speed(Int32 axis, Int32 startv, Int32 speed, Int32 add)
        {
            if (startv - speed >= 0) //匀速运动
            {
                Result = adt8940a1.adt8940a1_set_startv(m_cardno, axis, startv);

                adt8940a1.adt8940a1_set_speed(m_cardno, axis, startv);

            }
            else                    //加减速运动
            {
                Result = adt8940a1.adt8940a1_set_startv(m_cardno, axis, startv);

                adt8940a1.adt8940a1_set_speed(m_cardno, axis, speed);

                adt8940a1.adt8940a1_set_acc(m_cardno, axis, add / 125);

            }

            return Result;

        }
        /*********************单轴驱动函数**********************

            该函数用于驱动单个运动轴运动

            参数： axis-轴号，value-输出脉冲数
    
            返回值=0正确，返回值=1错误

        *******************************************************/
        public Int32 Axis_Pmove(Int32 axis, Int32 value)
        {
            Result = adt8940a1.adt8940a1_pmove(m_cardno, axis, value);

            return Result;

        }

        /*******************任意两轴插补函数********************

            该函数用于驱动任意两轴进行插补运动

            参数：axis1,axis2-轴号、value1,value2-脉冲数
    
            返回值=0正确，返回值=1错误

        *******************************************************/
        public Int32 Int32erp_Move2(Int32 axis1, Int32 axis2, Int32 value1, Int32 value2)
        {
            Result = adt8940a1.adt8940a1_inp_move2(m_cardno, axis1, axis2, value1, value2);

            return Result;

        }
        /*******************任意三轴插补函数********************

            该函数用于驱动任意三轴进行插补运动

            参数：axis1,axis2,axis3-轴号、value1,value2,value3-脉冲数
    
            返回值=0正确，返回值=1错误

        *******************************************************/
        public Int32 Int32erp_Move3(Int32 axis1, Int32 axis2, Int32 axis3, Int32 value1, Int32 value2, Int32 value3)
        {
            Result = adt8940a1.adt8940a1_inp_move3(m_cardno, axis1, axis2, axis3, value1, value2, value3);

            return Result;

        }

        /*******************四轴插补函数****************************

            该函数用于驱动XYZW四轴进行插补运动
    
            参数：value1,value2,value3,value4-输出脉冲数

            返回值=0正确，返回值=1错误

        ***********************************************************/
        public Int32 Int32erp_Move4(Int32 value1, Int32 value2, Int32 value3, Int32 value4)
        {
            Result = adt8940a1.adt8940a1_inp_move4(m_cardno, value1, value2, value3, value4);

            return Result;

        }

        /************************停止轴驱动***********************

            该函数用于立即或减速停止轴的驱动

            参数：axis-轴号、mode-减速方式(0－立即停止, 1－减速停止)
    
            返回值=0正确，返回值=1错误

        ************************************************************/
        public Int32 StopRun(Int32 axis, Int32 mode)
        {
            if (mode == 0)        //立即停止

                Result = adt8940a1.adt8940a1_sudden_stop(m_cardno, axis);

            else                 //减速停止

                Result = adt8940a1.adt8940a1_dec_stop(m_cardno, axis);

            return Result;

        }
        /*****************获取轴的驱动状态**************************

            该函数用于获取单轴的驱动状态或插补驱动状态

            参数：axis-轴号，value-状态指针(0-驱动结束，非0－正在驱动)
	  
                  mode(0-获取单轴驱动状态，1－获取插补驱动状态)
    
            返回值=0正确，返回值=1错误

        ************************************************************/
        public Int32 Get_Status(int cardNo, Int32 axis, out Int32 value, Int32 mode)
        {
            if (mode == 0)          //获取单轴驱动状态

                Result = adt8940a1.adt8940a1_get_status(cardNo, axis, out value);

            else                  //获取插补驱动状态

                Result = adt8940a1.adt8940a1_get_inp_status(cardNo, out value);

            return Result;

        }

        /*****************获取运动信息******************************

            该函数用于反馈轴当前的逻辑位置，实际位置和运行速度

            参数：axis-轴号,LogPos-逻辑位置,ActPos-实际位置,Speed-运行速度
    
            返回值=0正确，返回值=1错误

        ************************************************************/
        public Int32 Get_CurrentInf(Int32 axis, out Int32 LogPos, out Int32 ActPos, out Int32 Speed)
        {
            Result = adt8940a1.adt8940a1_get_command_pos(m_cardno, axis, out LogPos);

            adt8940a1.adt8940a1_get_actual_pos(m_cardno, axis, out ActPos);

            adt8940a1.adt8940a1_get_speed(m_cardno, axis, out Speed);

            return Result;

        }

        /***********************读取输入点*******************************

             该函数用于读取单个输入点

             参数：number-输入点(0 ~ 39)

             返回值：0 － 低电平，1 － 高电平，-1 － 错误

        ****************************************************************/
        public Int32 Read_Input(int cardNo, Int32 number)
        {
            Result = adt8940a1.adt8940a1_read_bit(cardNo, number);

            return Result;
        }

        /*********************输出单点函数******************************

            该函数用于输出单点信号

            参数： number-输出点(0 ~ 15),value 0-低电平、1－高电平

            返回值=0正确，返回值=1错误
        ****************************************************************/

        public Int32 Write_Output(int cardNo, Int32 number, Int32 value)
        {
            Result = adt8940a1.adt8940a1_write_bit(cardNo, number, value);

            return Result;

        }
        /*******************设置位置计数器*******************************

             该函数用于设置逻辑位置和实际位置

             参数：axis-轴号,pos-设置的位置值
                   mode 0－设置逻辑位置,非0－设置实际位置

             返回值=0正确，返回值=1错误
        ****************************************************************/

        public Int32 Setup_Pos(Int32 axis, Int32 pos, Int32 mode)
        {
            if (mode == 0)
            {
                Result = adt8940a1.adt8940a1_set_command_pos(m_cardno, axis, pos);
            }
            else
            {
                Result = adt8940a1.adt8940a1_set_actual_pos(m_cardno, axis, pos);
            }

            return Result;

        }

        /********************获取版本信息************************
      
            该函数用于获取硬件版本和函数库版本

            参数：LibVer－库版本号,HardwareVer - 硬件版本号

        *********************************************************/
        public void Get_Version(out float LibVer, out float HardwareVer)
        {
            Int32 Ver;
            Ver = adt8940a1.adt8940a1_get_lib_version(m_cardno);
            LibVer = Convert.ToSingle(Ver);
            HardwareVer = adt8940a1.adt8940a1_get_hardware_ver(m_cardno);
        }

        /********************设置脉冲输出方式**********************
      
            该函数用于设置脉冲的工作方式

            参数：axis-轴号， value-脉冲方式 0－脉冲＋脉冲方式 1－脉冲＋方向方式

            返回值=0正确，返回值=1错误

            默认脉冲方式为脉冲＋方向方式

            本程序采用默认的正逻辑脉冲和方向输出信号正逻辑

        *********************************************************/
        public Int32 Setup_PulseMode(Int32 axis, Int32 value)
        {
            Result = adt8940a1.adt8940a1_set_pulse_mode(m_cardno, axis, value, 0, 0);

            return Result;

        }
        /********************设置限位信号方式**********************

           该函数用于设定正/负方向限位输入nLMT信号的模式

           参数： axis－轴号
                  value1   0－正限位有效  1－正限位无效
                  value2   0－负限位有效  1－负限位无效
                  logic    0－低电平有效  1－高电平有效
           默认模式为：正限位有效、负限位有效、低电平有效

           返回值=0正确，返回值=1错误
          *********************************************************/
        public Int32 Setup_LimitMode(Int32 axis, Int32 value1, Int32 value2, Int32 logic)
        {
            Result = adt8940a1.adt8940a1_set_limit_mode(m_cardno, axis, value1, value2, logic);

            return Result;

        }
        /********************设置stop0信号方式**********************

           该函数用于设定stop0信号的模式

           参数： axis－轴号
                  value   0－无效  1－有效
                  logic   0－低电平有效  1－高电平有效
           默认模式为：无效

           返回值=0正确，返回值=1错误
          *********************************************************/
        public Int32 Setup_Stop0Mode(Int32 axis, Int32 value, Int32 logic)
        {
            Result = adt8940a1.adt8940a1_set_stop0_mode(m_cardno, axis, value, logic);

            return Result;

        }
        /********************设置stop1信号方式**********************

           该函数用于设定stop1信号的模式

           参数： axis－轴号
                  value   0－无效  1－有效
                  logic   0－低电平有效  1－高电平有效
           默认模式为：无效

           返回值=0正确，返回值=1错误
          *********************************************************/
        public Int32 Setup_Stop1Mode(Int32 axis, Int32 value, Int32 logic)
        {
            Result = adt8940a1.adt8940a1_set_stop1_mode(m_cardno, axis, value, logic);

            return Result;

        }

        /********************设置硬件停止模式**********************

           该函数用于设定硬件停止信号的模式

           参数： value   0－无效		 1－有效
                  logic   0－低电平有效  1－高电平有效
           默认模式为：无效

           返回值=0正确，返回值=1错误

           硬件停止信号固定使用P3端子板34引脚(IN31)
          *********************************************************/
        public Int32 Setup_HardStop(Int32 value, Int32 logic)
        {
            Result = adt8940a1.adt8940a1_set_suddenstop_mode(m_cardno, value, logic);

            return Result;

        }
        /********************设置延时**********************

           该函数用于设定延时

           参数： time - 延时时间(单位为us)

           返回值=0正确，返回值=1错误

          *********************************************************/
        public Int32 Setup_Delay(Int32 time)
        {
            Result = adt8940a1.adt8940a1_set_delay_time(m_cardno, time * 8);

            return Result;

        }
        /********************获取延时状态**********************

           该函数获取延时状态

           返回值   0－延时结束    1－延时进行中

          *********************************************************/
        public Int32 Get_DelayStatus()
        {
            Result = adt8940a1.adt8940a1_get_delay_status(m_cardno);

            return Result;
        }


        /*****************************单轴相对运动*********************
        *功能:参照当前位置,以加减速进行定量移动
        *参数:
              cardno-卡号
              axis---轴号
              pulse--脉冲
              lspd---低速
              hspd---高速
              tacc---加速时间(单位:秒)	  
        返回值         0：正确          1：错误
        *******************************************************************/
        public Int32 Sym_RelativeMove(Int32 axis, Int32 pulse, Int32 lspd, Int32 hspd, double tacc)
        {
            Result = adt8940a1.adt8940a1_symmetry_relative_move(m_cardno, axis, pulse, lspd, hspd, tacc);

            return Result;
        }

        /***************************单轴绝对移动************************
        *功能:参照零点位置,以加减速进行定量移动
        *参数:
              cardno-卡号
              axis---轴号
              pulse--脉冲
              lspd---低速
              hspd---高速
              tacc---加速时间(单位:秒)  
        返回值         0：正确          1：错误
        ********************************************************************/
        public Int32 Sym_AbsoluteMove(Int32 axis, Int32 pulse, Int32 lspd, Int32 hspd, double tacc)
        {
            Result = adt8940a1.adt8940a1_symmetry_absolute_move(m_cardno, axis, pulse, lspd, hspd, tacc);

            return Result;
        }
        /**********************两轴直线插补相对移动********************
        *功能:参照当前位置,以加减速进行直线插补
        *参数:
              cardno-卡号
              axis1---轴号1
              axis2---轴号2	
              pulse1--脉冲1
              pulse2--脉冲2
              lspd---低速
              hspd---高速
              tacc---加速时间(单位:秒)	  
        返回值         0：正确          1：错误
        ******************************************************************/
        public Int32 Sym_RelativeLine2(Int32 axis1, Int32 axis2, Int32 pulse1, Int32 pulse2, Int32 lspd, Int32 hspd, double tacc)
        {
            Result = adt8940a1.adt8940a1_symmetry_relative_line2(m_cardno, axis1, axis2, pulse1, pulse2, lspd, hspd, tacc);

            return Result;
        }

        /********************两轴直线插补绝对移动**********************
        *功能:参照零点位置,以加减速进行直线插补
        *参数:
              cardno-卡号
              axis1---轴号1
              axis2---轴号2	
              pulse1--脉冲1
              pulse2--脉冲2
              lspd---低速
              hspd---高速
              tacc---加速时间(单位:秒)	  
        返回值         0：正确          1：错误
        ******************************************************************/
        public Int32 Sym_AbsoluteLine2(Int32 axis1, Int32 axis2, Int32 pulse1, Int32 pulse2, Int32 lspd, Int32 hspd, double tacc)
        {
            Result = adt8940a1.adt8940a1_symmetry_absolute_line2(m_cardno, axis1, axis2, pulse1, pulse2, lspd, hspd, tacc);

            return Result;
        }

        /**********************三轴直线插补相对运动********************
        *功能:参照当前位置,以加减速进行直线插补
        *参数:
              cardno-卡号
              axis1---轴号1
              axis2---轴号2	
              axis3---轴号3	
              pulse1--脉冲1
              pulse2--脉冲2
              pulse3--脉冲3
              lspd---低速
              hspd---高速
              tacc---加速时间(单位:秒) 
	  
        返回值         0：正确          1：错误
        ******************************************************************/
        public Int32 Sym_RelativeLine3(Int32 axis1, Int32 axis2, Int32 axis3, Int32 pulse1, Int32 pulse2, Int32 pulse3, Int32 lspd, Int32 hspd, double tacc)
        {
            Result = adt8940a1.adt8940a1_symmetry_relative_line3(m_cardno, axis1, axis2, axis3, pulse1, pulse2, pulse3, lspd, hspd, tacc);

            return Result;
        }


        /*********************三轴直线插补绝对运动*********************
        功能:参照零点位置,以加减速进行直线插补
        参数:
              cardno-卡号
              axis1---轴号1
              axis2---轴号2	
              axis3---轴号3
              pulse1--脉冲1
              pulse2--脉冲2
              pulse3--脉冲3
              lspd---低速
              hspd---高速
              tacc---加速时间(单位:秒)	  
	  
        返回值         0：正确          1：错误
        ******************************************************************/
        public Int32 Sym_AbsoluteLine3(Int32 axis1, Int32 axis2, Int32 axis3, Int32 pulse1, Int32 pulse2, Int32 pulse3, Int32 lspd, Int32 hspd, double tacc)
        {
            Result = adt8940a1.adt8940a1_symmetry_absolute_line3(m_cardno, axis1, axis2, axis3, pulse1, pulse2, pulse3, lspd, hspd, tacc);

            return Result;
        }

        /*****************四轴直线插补相对运动****************
        *功能:参照当前位置,以加减速进行直线插补
        *参数:
              cardno-卡号	  
              pulse1--脉冲1
              pulse2--脉冲2
              pulse3--脉冲3
              pulse4--脉冲4
              lspd---低速
              hspd---高速
              tacc---加速时间(单位:秒)
        ******************************************************/
        public Int32 Sym_RelativeLine4(Int32 pulse1, Int32 pulse2, Int32 pulse3, Int32 pulse4, Int32 lspd, Int32 hspd, double tacc)
        {
            Result = adt8940a1.adt8940a1_symmetry_relative_line4(m_cardno, pulse1, pulse2, pulse3, pulse4, lspd, hspd, tacc);

            return Result;
        }

        /*****************四轴对称直线插补绝对运动****************
        *功能:参照零点位置,以对称加减速进行直线插补
        *参数:
              cardno-卡号	 
              pulse1--脉冲1
              pulse2--脉冲2
              pulse3--脉冲3
              pulse4--脉冲4
              lspd---低速
              hspd---高速
              tacc---加速时间(单位:秒)
        ******************************************************/
        public Int32 Sym_AbsoluteLine4(Int32 pulse1, Int32 pulse2, Int32 pulse3, Int32 pulse4, Int32 lspd, Int32 hspd, double tacc)
        {
            Result = adt8940a1.adt8940a1_symmetry_absolute_line4(m_cardno, pulse1, pulse2, pulse3, pulse4, lspd, hspd, tacc);

            return Result;
        }

        /*****************获取输出点************************************
        功能：获取输出点
        参数：
            cardno	    卡号
            number		输出点
        返回值			返回值:指定端口的当前状态,-1表示参数错误  
        *****************************************************/
        public Int32 Get_OutNum(int cardNo, Int32 number)
        {
            Result = adt8940a1.adt8940a1_get_out(cardNo, number);

            return Result;
        }

        /************************手动定量驱动***********************
        功能:启用手动定量驱动功能
        参数:
            axis         轴号
            pulse        脉冲
        返回值         0：正确          1：错误
        ***********************************************************/
        public Int32 Manu_Pmove(Int32 axis, Int32 pulse)
        {
            Result = adt8940a1.adt8940a1_manual_pmove(m_cardno, axis, pulse);

            return Result;
        }

        /************************手动连续驱动***********************
        功能:启用手动连续驱动功能
        参数:
            axis         轴号
        返回值         0：正确          1：错误
        ***********************************************************/
        public Int32 Manu_Continue(Int32 axis)
        {
            Result = adt8940a1.adt8940a1_manual_continue(m_cardno, axis);

            return Result;
        }

        /************************关闭手动驱动***********************
        功能:关闭外部信号驱动
        参数:
            axis         轴号
        返回值         0：正确          1：错误
        ***********************************************************/
        public Int32 Manu_Disable(Int32 axis)
        {
            Result = adt8940a1.adt8940a1_manual_disable(m_cardno, axis);

            return Result;
        }

        /****************************位置锁存设置函数**********************
        功能:设置到位信号功能,锁定所有轴的逻辑位置和实际位置
        参数:
            axis—参照轴
            mode--锁存模式    |0:无效
                              |1:有效 
            regi—计数器模式  |0:逻辑位置
                              |1:实际位置 
            logical—电平信号 |0:上升沿 
                              |1:下降沿
        返回值         0：正确          1：错误
            说明:使用指定轴axis的IN信号作为触发信号						  
        *******************************************************************/
        public Int32 Setup_LockPosition(Int32 axis, Int32 mode, Int32 regi, Int32 logical)
        {
            Result = adt8940a1.adt8940a1_set_lock_position(m_cardno, axis, mode, regi, logical);

            return Result;
        }

        /*************************获取锁存状态***********************
        功能:获取同步操作的状态
        参数:
            axis         轴号
            v           0|未执行同步操作
                        1|执行过同步操作
        返回值         0：正确          1：错误
            说明:利用该函数可以捕捉位置锁存是否执行		
        ******************************************************************/
        public Int32 Get_LockStatus(Int32 axis, out Int32 v)
        {
            Result = adt8940a1.adt8940a1_get_lock_status(m_cardno, axis, out v);

            return Result;
        }

        /**************************获取锁定的位置**************************
        功能:获取锁定的位置
        参数:
            axis         轴号
            pos         锁存的位置
        返回值         0：正确          1：错误
        ******************************************************************/
        public Int32 Get_LockPosition(Int32 axis, out Int32 pos)
        {
            Result = adt8940a1.adt8940a1_get_lock_position(m_cardno, axis, out pos);

            return Result;
        }

        /**************************清除锁存状态**************************
        功能:清除锁存状态
        参数:
            axis         轴号(1-4)
        返回值         0：正确          1：错误
        ******************************************************************/
        public Int32 Clr_LockPosition(Int32 axis)
        {
            Result = adt8940a1.adt8940a1_clr_lock_status(m_cardno, axis);

            return Result;
        }
    }


    public   class ADTSingleCtrlCard :CtrlCardBase
    {
        public static ADTSingleCtrlCard Instance = new ADTSingleCtrlCard();

        private static ADTCtrlCard adt = new ADTCtrlCard();

        public override CtrlCardBase GetInstance()
        {
            return Instance;
        }
        public override int InitCard(string filename)
        {
           
            int ret = adt.Init_Board();
            if (ret==2)
            {
                bool b1 = GetOutput(0, (int)Output.使能X轴);
                WriteOutput(0,  (int)Output.使能X轴, 1);
                 b1 = GetOutput(0, (int)Output.使能X轴);

                WriteOutput(0,  (int)Output.使能Y轴, 1);
                WriteOutput(0,  (int)Output.使能Z轴, 1);
                WriteOutput(0,  (int)Output.使能R轴, 1);
                WriteOutput(0,  (int)Output.Z轴刹车, 1);
                WriteOutput(0, (int)Output.绿灯, 1);
                WriteOutput(2,  (int)Output2.左压料真空, 1);
                WriteOutput(2, (int)Output2.右压料真空, 1);
                                                                   
                WriteOutput(2,  (int)Output2.左压紧气缸, 1);
                WriteOutput(2,  (int)Output2.右压紧气缸, 1);

                b1 = GetOutput(2, (int)Output2.夹具气缸);      
                WriteOutput(2, (int)Output2.夹具气缸, 1);
                b1 = GetOutput(2, (int)Output2.夹具气缸);

                for (int i = 1; i <= 4; i++)
                {
                    adt.CardNo = 0;
                    adt.Setup_PulseMode(i, 0);//设置脉冲+脉冲             
                }

                adt.CardNo = 2;
                adt.Setup_LimitMode(1, 0, 0, 1);//设置限位模式
                adt.Setup_LimitMode(3, 0, 0, 1);//

                adt.CardNo = 0;
                adt.Setup_HardStop(1, 1);//设置硬件急停

                adt.CardNo =2;
                adt.Setup_HardStop(1, 1);//设置硬件急停

                ret = 0;
                InitEvent();
            }
            else ret = -1;


            return ret;
        }

        public override void CloseCard()
        {
            for (int i = 1; i <= 4; i++)
            {
                OnStop(0, (Axis)i);
                OnStop(2, (Axis)i);
            }

            for (int i = 0; i < 16; i++)
            {
                adt.Write_Output(0,i, 0);
                adt.Write_Output(2, i, 0);
            }
        }

        //public override bool[] ReadInput(int cardNo, int num, int mode)
        //{
        //    adt.CardNo = cardNo;
        //    int ret = adt.Read_Input(num);
        //    bool[] state = new bool[1];

        //    if (ret == mode)
        //    {
        //        Thread.Sleep(5);
        //        ret = adt.Read_Input(num);
        //        state[0] = ret.Equals(mode);
        //    }

        //    return state;
        //}

        public override bool ReadInput(int cardNo, Input num, int mode)
       {
           int ret = adt.Read_Input(cardNo,(int)num);
           if (ret == mode)
           {
               Thread.Sleep(5);
               ret = adt.Read_Input(cardNo, (int)num);
               return ret == mode;
           }

           return false;
       }

        public override bool ReadInput(int cardNo, Input2 num, int mode)
        {
          return  ReadInput(cardNo, (Input)num, mode);
        }

        public override bool ReadInput(int cardNo, int num, int mode)
        {
            int ret = adt.Read_Input(cardNo,num);
            if (ret == mode)
            {
                Thread.Sleep(2);
                ret = adt.Read_Input(cardNo, num);
                return ret == mode;
            }

            return false;
        }

        public override bool WriteOutput(int cardNo, int num, int val)
        {
            adt.Write_Output(cardNo,(int)num, val);
            return true;
        }

        public override bool GetOutput(int cardNo, int num)
        {
            return (1==adt.Get_OutNum(cardNo,num));
        }

        public override int GetCurrentInf(Int32 cardNo, Axis axis, out Int32 LogPos, out Int32 ActPos, out Int32 Speed)
        {
            adt.CardNo = cardNo;
            return adt.Get_CurrentInf((int)axis, out LogPos, out ActPos, out Speed);
        }


        public override int GetStatus(int cardNo, Axis axis, int mode)
        {
            int ret, val;
            ret = adt.Get_Status(cardNo,(int)axis, out val, mode);
            if (0 == ret)
            {
                if (0 == val) return 0;//驱动结束
                else return 1;//正在驱动
            }
            else return -1;//错误
        }

        public override void OnStop(int cardNo, Axis axis)
        {
            adt.CardNo = cardNo;
            adt.StopRun((int)axis, 0);
        }


        public override void OnMove(int cardNo, Axis axis, double startV, double speed, int add, int pulse, RUNMODE runmode, double tacc = 0.1, double decc = 0.1, double vacc = 0.1)
        {
            adt.CardNo = cardNo;

            switch (runmode)
            {
                case RUNMODE.LinkAge:
                    adt.Setup_Speed((int)axis, (int)startV, (int)speed, add);
                    adt.Axis_Pmove((int)axis, pulse);
                    break;
                case RUNMODE.Sym_Absolute:
                    adt.Sym_AbsoluteMove((int)axis, pulse, (int)startV, (int)speed, tacc);
                    break;
                case RUNMODE.Sym_Relative:
                    adt.Sym_RelativeMove((int)axis, pulse, (int)startV, (int)speed, tacc);
                    break;
                case RUNMODE.Sym_InpMove:
                    break;
            }
        }

        public override void OnInpMove2(int cardNo, Axis axis1, Axis axis2, int pluse1, int pluse2, int lspd, int hspd, RUNMODE runmode = RUNMODE.Sym_Absolute, double tacc = 0.1)
        {
            if(runmode == RUNMODE.Sym_Absolute)
            {
                adt.Sym_AbsoluteLine2((int)axis1, (int)axis2, pluse1, pluse2, lspd, hspd, tacc);
            }
            else if(runmode == RUNMODE.Sym_Relative)
            {
                adt.Sym_RelativeLine2((int)axis1, (int)axis2, pluse1, pluse2, lspd, hspd, tacc);
            }
        }

        public override void OnInpMove3(int cardNo, Axis axis1, Axis axis2, Axis axis3, int pluse1, int pluse2, int pluse3, int lspd, int hspd, RUNMODE runmode = RUNMODE.Sym_Absolute, double tacc = 0.1)
        {
            adt.CardNo = cardNo;
            if (runmode == RUNMODE.Sym_Absolute)
            {
                adt.Sym_AbsoluteLine3((int)axis1, (int)axis2, (int)axis3, pluse1, pluse2, pluse3, lspd, hspd, tacc);
            }
            else if (runmode == RUNMODE.Sym_Relative)
            {
                adt.Sym_RelativeLine3((int)axis1, (int)axis2, (int)axis3, pluse1, pluse2, pluse3, lspd, hspd, tacc);
            }
        }



        public override void OnWaitInpStoping(int cardNo,int axis)
        {
            int ret, val;
            while (true)
            {
                Thread.Sleep(1);
                ret = adt.Get_Status(cardNo,(int)axis, out val,1);
                if ((0 == ret) && (0 == val))
                {
                    break;
                }
            }
        }

        public override void OnWaitAxisStoping(int cardNo, Axis axis1, Axis axis2 = 0, Axis axis3 = 0, Axis axis4 = 0, Axis axis5 = 0, Axis axis6 = 0)
        {
            if (axis1 > 0) OnWaitOneAxisStoping(cardNo,axis1);
            if (axis2 > 0) OnWaitOneAxisStoping(cardNo, axis2);
            if (axis3 > 0) OnWaitOneAxisStoping(cardNo, axis3);
            if (axis4 > 0) OnWaitOneAxisStoping(cardNo, axis4);
            if (axis5 > 0) OnWaitOneAxisStoping(cardNo, axis5);
            if (axis6 > 0) OnWaitOneAxisStoping(cardNo, axis6);
        }


        //public override void OnSetPos(int ccdIndex, tagPos2 pos)
        //{
        //    //tagPos2 pos = new tagPos2(offsetX, offsetY, 0.0, offsetR);
        //    //listSetpos.Add(pos);
        //}

        public override void OnCCDFinish(int ccdIndex)//
        {
            if (null != eventCCDFinish[ccdIndex - 1])
            {
                Util.Notify("CCDFinish--" + ccdIndex.ToString());
                eventCCDFinish[ccdIndex - 1].Set();

            }
        } 



        private static void OnWaitOneAxisStoping(int cardNo,Axis axis)
        {
            int ret, val;
            while (true)
            {
                Thread.Sleep(1);
                ret = adt.Get_Status(cardNo,(int)axis, out val, 0);
                if ((0 == ret) && (0 == val))
                {
                    break;
                }
            }
        }


        private void OnWaitAxisStopWithInductor(int cardNo, Axis axis, int num)
        {
            while (true)
            {
                Thread.Sleep(1);
                if ( ReadInput(0, num, 0))
                {
                    OnStop(cardNo, axis);
                    break;
                }
            }
        }

        public override void CalibEvent(object sender, CalibEventArgs e)
        {
//           OnInpMove2(0,Axis.X,Axis.Y,)
        }

        /// <summary>
        /// //////////////////////贴辅料机运动控制程序 add by willion 201080826////////////////////////////////
        /// </summary>

        private bool isGohome = false;
        public event EventHandler<CardEventArgs> StripPartEvent;

        private Thread hDetachPartThd;//

        private ManualResetEvent[] eventCCDFinish = new ManualResetEvent[2];//CCD1完成事件
        private ManualResetEvent eventCatchAndDetachPart = new ManualResetEvent(false);//主动作事件

        private ManualResetEvent  []eventStripPart = new ManualResetEvent[2];//剥料事件

        private ManualResetEvent eventDetechPartCCD = new ManualResetEvent(false);//贴料CCD事件


//         double dec = 0.01;
//         double smoothtm = 1;
//         int XmmPerPluse = 1000;

        int  lspd = 5*1000;
        int  hspd = 200*1000;
        double tacc = 0.1;

        int part1No = 0;//
        int part2No = 0;
//         int maxCatchPartFailCount=10;//取料失败最大次数
        const int limitX = 0;
        const int limitY = 7;
        const int limitZ = 13;
        const int limitR = 21;
        const int limitA = 1;
        const int limitB = 8;
        const int limitC = 13;
        const int limitD = 20;

        private void InitEvent()
        {
            eventStripPart[0] = new ManualResetEvent(false);
            eventStripPart[1] = new ManualResetEvent(false);

            eventCCDFinish[0] = new ManualResetEvent(false);
            eventCCDFinish[1] = new ManualResetEvent(false);

            this.StripPartEvent += OnStripPartOnce;
        }


        public override bool Go_Home()
        {
            //throw new NotImplementedException();
            Util.Notify("开始回零");

            OnMove(0, Axis.Z, 1000, 10000, 80000, 9999999, RUNMODE.LinkAge);
            OnWaitAxisStoping(0,  Axis.Z);

            OnMove(0, Axis.X, 3000, 30000, 100000, -9999999, RUNMODE.LinkAge);
            OnMove(0, Axis.Y, 3000, 30000, 100000, 9999999, RUNMODE.LinkAge);
            OnMove(2, Axis.A, 1000, 3000, 10000, -9999999, RUNMODE.LinkAge);
            OnMove(2, Axis.C, 1000, 3000, 10000, -9999999, RUNMODE.LinkAge);

            OnWaitAxisStoping(0, Axis.X, Axis.Y);
            OnWaitAxisStoping(2, Axis.A, Axis.C);

            OnMove(0, Axis.X, 1000, 10000, 30000, 2500, RUNMODE.LinkAge);
            OnMove(0, Axis.Y, 1000, 10000, 30000, -2500, RUNMODE.LinkAge);
            OnMove(0, Axis.Z, 1000, 3000, 10000, -2000, RUNMODE.LinkAge);
            OnMove(2, Axis.A, 1000, 3000, 10000, 2000, RUNMODE.LinkAge);
            OnMove(2, Axis.C, 1000, 3000, 10000, 2000, RUNMODE.LinkAge);

            OnWaitAxisStoping(0, Axis.X, Axis.Y, Axis.Z);
            OnWaitAxisStoping(2, Axis.A, Axis.C);


            OnMove(0, Axis.X, 100, 1000, 1000, -2700, RUNMODE.LinkAge);
            OnMove(0, Axis.Y, 100, 1000, 1000, 2700, RUNMODE.LinkAge);
            OnMove(0, Axis.Z, 100, 500, 1000, 2700, RUNMODE.LinkAge);
            OnMove(2, Axis.A, 100, 1000, 1000, -2100, RUNMODE.LinkAge);
            OnMove(2, Axis.C, 100, 1000, 1000, -2100, RUNMODE.LinkAge);

            OnWaitAxisStoping(0, Axis.X, Axis.Y, Axis.Z);
            OnWaitAxisStoping(2, Axis.A, Axis.C);

            Thread.Sleep(100);
            bool b1 = ReadInput(0, limitX, 0);
            bool b2 = ReadInput(0, limitY, 0);
            bool b3 = ReadInput(0, limitZ, 0);
            bool b5 = ReadInput(2, limitA, 0);
            bool b7 = ReadInput(2, limitC, 0);
            if (b1&& b2 && b3 && b5 && b7)
            {
                Thread.Sleep(100);

                for (int i = 1; i <= 3; i++)
                {
                    adt.CardNo = 0;
                    adt.Setup_Pos(i, 0, 0);
                    adt.Setup_Pos(i, 0, 1);             
                }

                adt.CardNo = 2;
                adt.Setup_Pos(1, 0, 0);
                adt.Setup_Pos(3, 0, 0);

                OnMove(0, Axis.R, 100, 1000, 2000, -27000, RUNMODE.LinkAge);
                OnWaitAxisStopWithInductor(0, Axis.R, limitR);

                OnMove(0, Axis.R, 100, 1000, 2000, 800, RUNMODE.LinkAge);

                OnWaitAxisStoping(0, Axis.R);

                OnMove(0, Axis.R, 0, 150, 2000, -900, RUNMODE.LinkAge);
                OnWaitAxisStopWithInductor(0, Axis.R, limitR);


                adt.Setup_Pos((int)Axis.R, 0, 0);
                adt.Setup_Pos((int)Axis.R, 0, 1);
                isGohome = true;
                Util.Notify("回零成功");

            }
            else
            {
                if(!b1)
                    Util.Notify("X轴回零失败，X轴正限位感应失败");
            }
            return true;
        }


        public override bool OnDetachPartOnce( Station station)
        {

            //bool bResult = false;
            //bool bret = false;
            //tagCardParam Param = (Station.左工位 == station) ? ToolsFactory.Gt_Pos.cardParam1 : ToolsFactory.Gt_Pos.cardParam2;
            //Axis axis = (Station.左工位 == station) ? Axis.B : Axis.D;
            //int outNum = (Station.左工位 == station) ? (int)Output2.左压料真空 : (int)Output2.右压料真空;
            //int outNum1 = (Station.左工位 == station) ? (int)Output2.左压紧气缸 : (int)Output2.右压紧气缸;
            //Axis axixDecpart = (Station.左工位 == station) ? Axis.A : Axis.C;
            //int inNum = (Station.左工位 == station) ? (int)Input2.左收放料光纤 : (int)Input2.右收放料光纤;

            //OnWaitAxisStoping(2, axixDecpart);//剥料板必须停止
            //bret = ReadInput(2, inNum, 0);
            //Util.Notify(station.ToString() + "剥料初始信号" + bret.ToString());

            //WriteOutput(2, outNum, 1);//
            //WriteOutput(2, outNum1, 0);//

            //Thread.Sleep(100);
            //OnMove(2, axis, Param.startV, Param.speed, 0, Param.pluse, RUNMODE.Sym_Relative, Param.acc, Param.dec);
            //Thread.Sleep(10);
            //while (true)
            //{
            //    Thread.Sleep(1);
            //    int nret = GetStatus(2, axis, 0);
            //    if (0 == nret)
            //    {
            //        StopRunFlag = true;
            //        eventStripPart[(int)station - 1].Set();
            //        Util.Notify(station.ToString() + "剥料失败行程已走完，仍未感应到料");
            //        WriteOutput(0, (int)Output.红灯, 1);
            //        break;
            //    }

            //    //Debug.WriteLine("");
            //    bret = ReadInput(2, inNum, 0);
            //    //Util.Notify("剥料ReadInput"+  bret.ToString());
            //    if (!bret)
            //    {
            //        while (true)
            //        {
            //            bret = ReadInput(2, inNum, 0);
            //            //Util.Notify("剥料ReadInput11" + bret.ToString());
            //            if (bret)
            //            {
            //                OnStop(2, axis);
            //                bResult = true;
            //                eventStripPart[(int)station - 1].Set();
            //                Util.Notify(station.ToString()+"剥料成功,发送事件指令" );

            //                break;
            //            }

            //            nret = GetStatus(2, axis, 0);
            //            if (0 == nret)
            //            {
            //                StopRunFlag = true;
            //                eventStripPart[(int)station - 1].Set();
            //                Util.Notify(station.ToString() + "剥料失败行程已走完，仍未感应到料1111");
            //                WriteOutput(0, (int)Output.红灯, 1);

            //                break;
            //            }
            //            Thread.Sleep(1);
            //        }
            //        break;
            //    }
            //}

            //WriteOutput(2, outNum1, 1);//打开压紧气缸

            return true;
        }


        public async void OnStripPartOnce(object sender, CardEventArgs e)
        {
            await Task.Run(() =>
            {
                OnDetachPartOnce(e.station);
            });
        }


        private bool RunXYZR(tagPos pos, bool bflag = false)
        {
            //OnMove(0, Axis.X, lspd, hspd, 0, pos.X, RUNMODE.Sym_Absolute, tacc, dec, 0);
            //OnMove(0, Axis.Y, lspd, hspd, 0, pos.Y, RUNMODE.Sym_Absolute, tacc, dec, 0);
            //OnMove(0, Axis.Z, lspd / 2, hspd / 2, 0, pos.Z, RUNMODE.Sym_Absolute, tacc, dec, smoothtm);
            //OnMove(0, Axis.R, lspd / 10, hspd / 10, 0, pos.R, RUNMODE.Sym_Absolute, tacc, dec, smoothtm);
            OnInpMove3(0, Axis.X, Axis.Y, Axis.Z, pos.X, pos.Y, pos.Z, lspd, hspd, RUNMODE.Sym_Absolute, tacc);
            OnMove(0, Axis.R, 500, 5000, 0, pos.R, RUNMODE.Sym_Absolute);
            if (StopRunFlag)
            {
                OnStop(0, Axis.X);
                OnStop(0, Axis.Y);
                OnStop(0, Axis.Z);
                OnStop(0, Axis.R);

                Util.Notify("停止运行!!!");
                return false;
            }


            OnWaitInpStoping(0, (int)Axis.X);
            OnWaitAxisStoping(0, Axis.R);
            //OnWaitAxisStoping(0, Axis.X, Axis.Y, Axis.Z,Axis.R);
            return true;
        }

        private bool checkPartListData(int ccdIdx)
        {
            //foreach (var item in listCcData)
            //{
            //    if (ccdIdx == item.cameraIndex)
            //    {
            //        return true;
            //    }
            //}
            return false;
        }

        //int anglePluse = 0;
        private bool RunDetachPart(Station stationNo, int dataIndex)
        {
            //GT_POS gtPos = ToolsFactory.Gt_Pos;
            //tagPos pos = (Station.左工位 == stationNo) ? gtPos.p4 : gtPos.p5;
            //tagPos2 posCompensate = (Station.左工位 == stationNo) ? gtPos.compensateVal1 : gtPos.compensateVal2;
            //int Z_Down = (Station.左工位 == stationNo) ? (int)Output2.左吸嘴气缸 : (int)Output2.右吸嘴气缸;
            //int Zhengkong = (Station.左工位 == stationNo) ? (int)Output2.左吸嘴真空 : (int)Output2.右吸嘴真空;
            //int ChuiQi = (Station.左工位 == stationNo) ? (int)Output2.左吸嘴吹气 : (int)Output2.右吸嘴吹气;


            ////int ccd1Index = (Station.左工位 == stationNo) ? 0 : 1;//默认左工位对应第一条数据，右工位对第二条数据
            ////int ccd2Index = (Station.左工位 == stationNo) ? 0 : 1;//
            //if (CameraManger.CameraDic.Count >= IniStatus.Instance.CamearCount)
            //{
            //    eventCCDFinish[0].WaitOne();//
            //    eventCCDFinish[1].WaitOne();//
            //}

            //if (StopRunFlag) return false;
            //Util.Notify(stationNo.ToString() + "收到CCD完成事件,开始贴料");

            //tagPos2 posCcd1Offset = new tagPos2();
            //tagPos2 posCcd2Offset = new tagPos2();

            ////if (dicCcData.Count >= CameraManger.CameraDic.Count)
            //if (dicCcData.Count >0)
            //{
            //    posCcd1Offset = dicCcData[1][dataIndex];
            //    if (Math.Abs(posCcd1Offset.X)  > 5000)
            //    {
            //        Util.Notify("X偏移超过2000");
            //        return false;
            //    }
            //    if (Math.Abs(posCcd1Offset.Y) > 5000)
            //    {
            //        Util.Notify("Y偏移超过2000");

            //        return false;
            //    }
            //    if (Math.Abs(posCcd1Offset.R) > 45)
            //    {
            //        Util.Notify("R偏移超过45度");

            //        return false;
            //    }
            //    Util.Notify("位置修正" + posCcd1Offset.X.ToString("f2") + " " + posCcd1Offset.Y.ToString("f2") + " " + posCcd1Offset.R.ToString("f2"));
            //    //Util.Notify("壳偏移" + posCcd2Offset.X.ToString("f2") + " " + posCcd2Offset.Y.ToString("f2") + " " + posCcd2Offset.R.ToString("f2"));
            //    //posCcd2Offset = dicCcData[2][dataIndex];
            //    realpos.X = pos.X - (int)posCcd1Offset.X + (int)posCcd2Offset.X /*+ (int)posCompensate.X*/;
            //    realpos.Y = pos.Y - (int)posCcd1Offset.Y + (int)posCcd2Offset.Y /*+ (int)posCompensate.Y*/;
            //    realpos.Z = pos.Z /*+ (int)posCompensate.Z*/;

            //    anglePluse = (int)(100*(posCcd1Offset.R + posCcd2Offset.R /*+ (int)posCompensate.R*/));//1度=100pluse

            //    realpos.R = pos.R - anglePluse;
            //}
            //else
            //{
            //    realpos.X = pos.X ;
            //    realpos.Y = pos.Y ;
            //    realpos.Z = pos.Z;
            //}
            //isCCDDetachPartUsed = false;//

            ////对位纠偏补偿

            ///////////到达贴料位////////////////////////
            //if (!RunXYZR(realpos)) return false;
            //if (StopRunFlag) return false;
            //WriteOutput(2, Z_Down, 1);
            //Thread.Sleep(100);
            //WriteOutput(2, Zhengkong, 0);
            //WriteOutput(2, ChuiQi, 1);
            //Thread.Sleep(200);
            //WriteOutput(2, ChuiQi, 0);
            //WriteOutput(2, Z_Down, 0);
            //Thread.Sleep(100);
            return true;
        }

        tagPos realpos = new tagPos();
        private bool RunCatchPart(Station stationNo, ref int partNo, int ccdIdx)
        {
            //tagPos pos = (Station.左工位== stationNo) ? ToolsFactory.Gt_Pos.p1 : ToolsFactory.Gt_Pos.p2;
            //tagCardParam p = (Station.左工位 == stationNo) ? ToolsFactory.Gt_Pos.cardParam1 : ToolsFactory.Gt_Pos.cardParam2;
            //int Z_Down = (Station.左工位 == stationNo)? (int)Output2.左吸嘴气缸: (int)Output2.右吸嘴气缸;
            //Axis axisDecPart = (Station.左工位 == stationNo) ? Axis.A : Axis.C;
            //int getPartZhengkong = (Station.左工位 == stationNo) ? (int)Output2.左吸嘴真空 : (int)Output2.右吸嘴真空;
            //int num = (Station.左工位 == stationNo) ? (int)Input.左吸嘴真空 : (int)Input.右吸嘴真空;
            //bool bRet = false;

            //int posX = pos.X;
            //int templuse = (int)(XmmPerPluse * p.partSpace * partNo);
            //realpos.X = pos.X + templuse;
            //realpos.Y = pos.Y;
            //realpos.Z = pos.Z;
            //realpos.R = pos.R;

            ///////////RUN取料位////////////////////////
            ////Util.Notify(stationNo.ToString() + realpos.X.ToString());
            //if (!RunXYZR(realpos, true)) return false;//
            //if (StopRunFlag) return false;

            //CCDDetachPart();//通知贴料CCD拍照

            //eventStripPart[(int)stationNo - 1].WaitOne();

            //if (StopRunFlag)
            //{
            //    Util.Notify("收到停止运行信号");
            //    return false;
            //}
            ////Debug.WriteLine("ssss");
            //do
            //{
            //    if (StopRunFlag)
            //    {
            //        Util.Notify("取料停止运行!!!");
            //        return false;
            //    }
            //    WriteOutput(2, Z_Down, 1);//气缸下降
            //    WriteOutput(2, getPartZhengkong, 1);//打开真空
            //    Thread.Sleep(150);
            //    OnMove(2, axisDecPart, p.decStartV, p.decSpeed, 0, p.plusedec, RUNMODE.Sym_Absolute, p.decAcc);//剥料板后退
            //    OnWaitAxisStoping(2, axisDecPart);//

            //    bool bret = ReadInput(0, num, 0);//读真空 判断料状态
            //    //Util.Notify(stationNo.ToString() + "第" + (partNo + 1).ToString() + "个" + bret.ToString() );
            //    //bret = true;
            //    if (bret)//吸嘴读partNum次,轴移动partNum-1次
            //    {
            //        bRet = true;
            //        if (partNo+1 <= p.partNum)
            //             partNo++;
            //        break;
            //    }
            //    else//////////////吸嘴读partNum次,轴移动partNum-1次
            //    {
            //        if (partNo+1 >= p.partNum)//
            //        {
            //            partNo++;
            //            break;
            //        }

            //        WriteOutput(2, Z_Down, 0);//气缸上升
            //        Thread.Sleep(100);
            //        OnMove(2, axisDecPart, p.decStartV, p.decSpeed, 0, 0, RUNMODE.Sym_Absolute, p.decAcc);//剥料板回位
            //        partNo++;
            //        int pluse = posX + (int)(XmmPerPluse * p.partSpace * partNo);
            //        //Util.Notify(stationNo.ToString()+"X:"+pluse.ToString()+"-"+posX.ToString());
            //        OnMove(0, Axis.X, 8000, 80000, 0,pluse , RUNMODE.Sym_Absolute, 0.1);//走到下一个料
            //        OnWaitOneAxisStoping(0, Axis.X);//
            //        OnWaitOneAxisStoping(2, axisDecPart);//

            //    }

            //} while (partNo < p.partNum);

            //if (StopRunFlag) return false;

            //WriteOutput(2, Z_Down, 0);
            //Thread.Sleep(50);
            //OnMove(2, axisDecPart, p.decStartV, p.decSpeed, 0, 0, RUNMODE.Sym_Absolute, p.decAcc);

            ////Util.Notify(stationNo.ToString() + "partNo" + part1No.ToString());
            //if (partNo == p.partNum)
            //{
            //    partNo = 0;
            //    eventStripPart[(int)stationNo - 1].Reset();
            //    StripPartEvent(this, new CardEventArgs(stationNo, 0));//
            //}
            return true;
        }


        private void CCDFitPart()//
        {

            //if (!RunXYZR(ToolsFactory.Gt_Pos.p3, true)) return;
            //if (StopRunFlag) return;
            //Thread.Sleep(300);//机械手到拍照位防抖时间
            //if (CameraManger.CameraDic.Count >= IniStatus.Instance.CamearCount)
            //{
            //    Util.Notify("CCDFitPart OneShot");
            //    CameraManger.CameraDic[1].OneShot(Command.Test);
            //}
        }

        private bool isCCDDetachPartUsed = false;
        private void CCDDetachPart()
        {

            Task.Run(() =>
            {
                if (!isCCDDetachPartUsed)
                {
                    Thread.Sleep(200);//等待抓取机构走开时间(不走开挡住CCD拍照)
                    if (CameraManger.CameraDic.Count >= IniStatus.Instance.CamearCount)
                    {
                        CameraManger.CameraDic[2].OneShot(Command.Test);
                        isCCDDetachPartUsed = true;
                    }
                }
            });


        }


        private void ThreadMainRunProc()
        {
            try
            {
                while (true)
                {
                    if (StopRunFlag)
                    {
                        StopRunFlag = false;
                        Util.Notify("停止运行!!!");
                        break;
                    }


                    Stopwatch watch = new Stopwatch();
                    watch.Start();
                    /////////////////取料////////////////////////////////////////
                    //if (ToolsFactory.ListbStationEnable[0])//左工位Enable
                    {
                        while (true)
                        {
                            if (StopRunFlag)
                            {
                                StopRunFlag = false;
                                Util.Notify("停止运行!!!");
                                break;
                            }
                            if (RunCatchPart(Station.左工位, ref part1No, 1))//左工位取料
                            {
                                break;
                            }
                        }
                    }

                    if (StopRunFlag)
                    {
                        StopRunFlag = false;
                        Util.Notify("停止运行!!!");
                        break;
                    }

                    //if (ToolsFactory.ListbStationEnable[1])//右工位取料
                    {
                        while (true)
                        {
                            if (StopRunFlag)
                            {
                                StopRunFlag = false;
                                Util.Notify("停止运行!!!");
                                break;
                            }
                            if (RunCatchPart(Station.右工位, ref part2No, 1))//右工位取料
                            {
                                break;
                            }
                        }
                    }

                    if (StopRunFlag)
                    {
                        StopRunFlag = false;
                        Util.Notify("停止运行!!!");
                        break;
                    }
                    CCDFitPart();//CCD对位纠偏
                    if (StopRunFlag)
                    {
                        StopRunFlag = false;
                        Util.Notify("停止运行!!!");
                        break;
                    }
                    /////////////////贴料////////////////////////////////////////////
                    int index = 0;//CCD偏移量索引位置
                    //if (ToolsFactory.ListbStationEnable[0])
                    {
                        RunDetachPart(Station.左工位, index++);//
                    }

                    if (StopRunFlag)
                    {
                        StopRunFlag = false;
                        Util.Notify("停止运行!!!");
                        break;
                    }

                    //if (ToolsFactory.ListbStationEnable[1])
                    {
                        RunDetachPart(Station.右工位, index++);//
                    }



                    dicCcData.Clear();
                    eventCCDFinish[0].Reset();
                    eventCCDFinish[1].Reset();

                    watch.Stop();
                    TimeSpan tm = watch.Elapsed;

                    Util.Notify("总耗时:" + tm.TotalMilliseconds.ToString() + "ms", true);
                   
                }

            }
            catch (ThreadAbortException e)
            {
                Util.Notify("线程异常中止" + e.Message);
            }
        }



        public override void Run()
        {
            if (!isGohome)
            {
                Util.Notify("设备不在原点位,请先回零", true);
                return;
            }

            isCCDDetachPartUsed = false;//

            //if (ToolsFactory.ListbStationEnable[0] || ToolsFactory.ListbStationEnable[1])
            {
                if (null != StripPartEvent)//执行一次剥料
                {
                    StopRunFlag = false;
                    part1No = part2No = 0;
                    StripPartEvent(this, new CardEventArgs(Station.左工位, 0));//启动就先剥一把料
                    //StripPartEvent(this, new CardEventArgs(Station.右工位, 0));
                    eventStripPart[0].Set();
                    eventStripPart[1].Set();

                    eventCCDFinish[0].Reset();
                    eventCCDFinish[1].Reset();

                    Thread.Sleep(100);

                    hDetachPartThd = new Thread(ThreadMainRunProc);//开启主运动线程
                    hDetachPartThd.IsBackground = true;
                    hDetachPartThd.Start();
                    //hDetachPartCCDThd = new Thread(CCDDetachPart);
                    //hDetachPartCCDThd.IsBackground = true;
                    //hDetachPartCCDThd.Start();

                }
            }
        }

        public override void RunCatchPartToCamPos(int lspd, int hspd)
        {
            part1No = part1No = 0;
            if (RunCatchPart(Station.左工位, ref part1No, 1))//左工位取料
            {

            }

            if (RunCatchPart(Station.右工位, ref part2No, 1))//右工位取料
            {

            }

            //RunXYZR(ToolsFactory.Gt_Pos.p3, true);

        }

        public void OnStopFun()
        { 

        }

        public override void StopRun()
        {
            StopRunFlag = true;

            Util.Notify("收到停止指令", true);
            Thread.Sleep(300);

            if (null != hDetachPartThd)
            {
                hDetachPartThd.Abort();
                while( System.Threading.ThreadState.Aborted != hDetachPartThd.ThreadState )
                {
                    Util.Notify("线程未结束");
                    Thread.Sleep(10);
                }
            }
        }
    }
}

