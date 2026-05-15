using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yoga.Tools;
//using Yoga.PLC;
using System.IO.Ports;
using System.Threading;
using Yoga.Common;
using Yoga.TCP;
using System.Runtime.InteropServices;




namespace Yoga.Frame
{
    public partial class FormPLC : Form
    {
        public string sendOut;

        public string sjsendOut;

        public string adres;

        public int receivedIn;
        public int nStartAddr = 1220;

        public int signNum;
        public int recvValue = 0;

        public event EventHandler<ModbusEventArgs> ModbusTcpEvent;
        public event EventHandler<ModbusEventArgs> ModbusTcpEvent3d;
        public event EventHandler<ModbusEventArgs> ModbusTcpEvent3d2;

        public event EventHandler<ModbusEventArgs> ModbusTcpEvent2d1;
        public event EventHandler<ModbusEventArgs> ModbusTcpEvent2d2;
        public event EventHandler<ModbusEventArgs> ModbusTcpEventplc;

        private readonly object plcLock = new object();

        private object portLockObj = new object();
        private bool bClsoe = false;
        Thread hReadDataThread3D1 = null;
        Thread hReadDataThread3D2 = null;

        Thread hReadDataThread2D1 = null;
        Thread hReadDataThread2D2 = null;
        Thread hReadDataThreadPLC = null;



        public ManualResetEvent hReceiveDataEvent = new ManualResetEvent(true);
        public ManualResetEvent hReceiveDataEvent2 = new ManualResetEvent(true);

        public ManualResetEvent hReceiveDataEvent2D = new ManualResetEvent(true);
        public ManualResetEvent hReceiveDataEvent2D2 = new ManualResetEvent(true);
        public ManualResetEvent hReceiveDataEventPLC = new ManualResetEvent(true);



        #region //标准库
        [DllImport("StandardModbusApi.dll", EntryPoint = "Init_ETH_String", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Init_ETH_String(string sIpAddr, int nNetId = 0, int IpPort = 502);

        [DllImport("StandardModbusApi.dll", EntryPoint = "Exit_ETH", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Exit_ETH(int nNetId = 0);

        // [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Write_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        //public static extern int H3u_Write_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        //  [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        //  public static extern int H3u_Read_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        //  [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem_Float", CallingConvention = CallingConvention.Cdecl)]
        //  public static extern int H3u_Read_Soft_Elem_Float(SoftElemType eType, int nStartAddr, int nCount, float[] pValue, int nNetId = 0);

        /******************************************************************************
         1.功能描述 : 写H3u软元件
         2.返 回 值 :1 成功  0 失败
         3.参    数 : nNetId:网络链接编号
                      eType：软元件类型  
                          REGI_H3U_Y    = 0x20,     //Y元件的定义	
                          REGI_H3U_X    = 0x21,		//X元件的定义							
                          REGI_H3U_S    = 0x22,		//S元件的定义				
                          REGI_H3U_M    = 0x23,		//M元件的定义							
                          REGI_H3U_TB   = 0x24,		//T位元件的定义				
                          REGI_H3U_TW   = 0x25,		//T字元件的定义				
                          REGI_H3U_CB   = 0x26,		//C位元件的定义				
                          REGI_H3U_CW   = 0x27,		//C字元件的定义				
                          REGI_H3U_DW   = 0x28,		//D字元件的定义				
                          REGI_H3U_CW2  = 0x29,	    //C双字元件的定义
                          REGI_H3U_SM   = 0x2a,		//SM
                          REGI_H3U_SD   = 0x2b,		//SD
                          REGI_H3U_R    = 0x2c		//SD
                      nStartAddr:软元件起始地址
                      nCount：软元件个数
                      pValue：数据缓存区
         4.注意事项 : 1.x和y元件地址需为8进制; 2. 当元件位C元件双字寄存器时，每个寄存器需占4个字节的数据
        ******************************************************************************/


        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Write_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Write_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Write_Soft_Elem_Int16", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Write_Soft_Elem_Int16(SoftElemType eType, int nStartAddr, int nCount, short[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Write_Soft_Elem_Int32", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Write_Soft_Elem_Int32(SoftElemType eType, int nStartAddr, int nCount, int[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Write_Soft_Elem_UInt16", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Write_Soft_Elem_UInt16(SoftElemType eType, int nStartAddr, int nCount, ushort[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Write_Soft_Elem_UInt32", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Write_Soft_Elem_UInt32(SoftElemType eType, int nStartAddr, int nCount, uint[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Write_Soft_Elem_Float", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Write_Soft_Elem_Float(SoftElemType eType, int nStartAddr, int nCount, float[] pValue, int nNetId = 0);

        /******************************************************************************
 1.功能描述 : 读H3u软元件
 2.返 回 值 :1 成功  0 失败
 3.参    数 : nNetId:网络链接编号
			  eType：软元件类型  
				  REGI_H3U_Y    = 0x20,     //Y元件的定义	
				  REGI_H3U_X    = 0x21,		//X元件的定义							
				  REGI_H3U_S    = 0x22,		//S元件的定义				
				  REGI_H3U_M    = 0x23,		//M元件的定义							
				  REGI_H3U_TB   = 0x24,		//T位元件的定义				
				  REGI_H3U_TW   = 0x25,		//T字元件的定义				
				  REGI_H3U_CB   = 0x26,		//C位元件的定义				
				  REGI_H3U_CW   = 0x27,		//C字元件的定义				
				  REGI_H3U_DW   = 0x28,		//D字元件的定义				
				  REGI_H3U_CW2  = 0x29,	    //C双字元件的定义
				  REGI_H3U_SM   = 0x2a,		//SM
				  REGI_H3U_SD   = 0x2b,		//SD
				  REGI_H3U_R    = 0x2c		//SD
			  nStartAddr:软元件起始地址
			  nCount：软元件个数
			  pValue：返回数据缓存区
 4.注意事项 : 1.x和y元件地址需为8进制; 
              2. 当元件位C元件双字寄存器时，每个寄存器需占4个字节的数据
			  3.如果是读位元件，每个位元件的值存储在一个字节中，pValue数据缓存区字节数必须是8的整数倍
******************************************************************************/



        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem_Int16", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem_Int16(SoftElemType eType, int nStartAddr, int nCount, short[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem_Int32", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem_Int32(SoftElemType eType, int nStartAddr, int nCount, int[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem_UInt16", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem_UInt16(SoftElemType eType, int nStartAddr, int nCount, ushort[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem_UInt32", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem_UInt32(SoftElemType eType, int nStartAddr, int nCount, uint[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem_Float", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem_Float(SoftElemType eType, int nStartAddr, int nCount, float[] pValue, int nNetId = 0);

        /******************************************************************************
         1.功能描述 : 写Am600软元件
         2.返 回 值 :1 成功  0 失败
         3.参    数 : nNetId:网络链接编号
			          eType：软元件类型    ELEM_QX = 0//QX元件  ELEM_MW = 1 //MW元件
			          nStartAddr:软元件起始地址（QX元件由于带小数点，地址需要乘以10去掉小数点，如QX10.1，请输入101，MW元件直接就是它的元件地址不用处理）
			          nCount：软元件个数
			          pValue：数据缓存区
        4.注意事项 :  1.x和y元件地址需为8进制; 
			          2. 当元件位C元件双字寄存器时，每个寄存器需占4个字节的数据
			          3.如果是写位元件，每个位元件的值存储在一个字节中
        ******************************************************************************/
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Write_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Write_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Write_Soft_Elem_Int16", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Write_Soft_Elem_Int16(SoftElemType eType, int nStartAddr, int nCount, short[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Write_Soft_Elem_Int32", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Write_Soft_Elem_Int32(SoftElemType eType, int nStartAddr, int nCount, long[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Write_Soft_Elem_UInt16", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Write_Soft_Elem_UInt16(SoftElemType eType, int nStartAddr, int nCount, ushort[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Write_Soft_Elem_UInt32", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Write_Soft_Elem_UInt32(SoftElemType eType, int nStartAddr, int nCount, ulong[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Write_Soft_Elem_Float", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Write_Soft_Elem_Float(SoftElemType eType, int nStartAddr, int nCount, float[] pValue, int nNetId = 0);



        /******************************************************************************
         1.功能描述 : 读Am600软元件
         2.返 回 值 :1 成功  0 失败
         3.参    数 : nNetId:网络链接编号
			          eType：软元件类型   ELEM_QX = 0//QX元件  ELEM_MW = 1 //MW元件
			          nStartAddr:软元件起始地址（QX元件由于带小数点，地址需要乘以10去掉小数点，如QX10.1，请输入101，其它元件不用处理）
			          nCount：软元件个数
			          pValue：返回数据缓存区
         4.注意事项 : 如果是读位元件，每个位元件的值存储在一个字节中，pValue数据缓存区字节数必须是8的整数倍
        ******************************************************************************/
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Read_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Read_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Read_Soft_Elem_Int16", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Read_Soft_Elem_Int16(SoftElemType eType, int nStartAddr, int nCount, short[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Read_Soft_Elem_Int32", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Read_Soft_Elem_Int32(SoftElemType eType, int nStartAddr, int nCount, long[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Read_Soft_Elem_UInt16", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Read_Soft_Elem_UInt16(SoftElemType eType, int nStartAddr, int nCount, ushort[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Read_Soft_Elem_UInt32", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Read_Soft_Elem_UInt32(SoftElemType eType, int nStartAddr, int nCount, ulong[] pValue, int nNetId = 0);
        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Read_Soft_Elem_Float", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Read_Soft_Elem_Float(SoftElemType eType, int nStartAddr, int nCount, float[] pValue, int nNetId = 0);


        #endregion






        public FormPLC()
        {
            InitializeComponent();

            //if (serialPort1.IsOpen) serialPort1.Close();

            //if (!serialPort1.IsOpen)
            {
               // //this.serialPort1.PortName = ToolsFactory.Rs232Param.ComName;
               // this.serialPort1.PortName = UserSetting.Instance.IoRs232Param.ComName;

               // this.serialPort1.BaudRate = UserSetting.Instance.IoRs232Param.BaudRate;
               //// this.serialPort1.BaudRate = int.Parse(ToolsFactory.Rs232Param.BaudRate);
               // //if (int.Parse(ToolsFactory.Rs232Param.DataBits) > 8 || int.Parse(ToolsFactory.Rs232Param.DataBits) < 5)
               // //    ToolsFactory.Rs232Param.DataBits = "8";
               // this.serialPort1.DataBits = UserSetting.Instance.IoRs232Param.DataBits;
               // //this.serialPort1.DataBits = int.Parse(ToolsFactory.Rs232Param.DataBits);
               // //if (int.Parse(ToolsFactory.Rs232Param.DataBits) > 1 )
               // //    ToolsFactory.Rs232Param.StopBits = "1";

               // this.serialPort1.StopBits = UserSetting.Instance.IoRs232Param.StopBits;
               // this.serialPort1.Parity = UserSetting.Instance.IoRs232Param.Parity;
               // //this.serialPort1.StopBits = (StopBits)Convert.ToInt32(ToolsFactory.Rs232Param.StopBits);
               // //this.serialPort1.Parity = (Parity)Convert.ToInt32(ToolsFactory.Rs232Param.Parity);
                try
                {
                    int nNetId = 0;
                    int nIpPort = 502;
                    bool result = Init_ETH_String("192.168.1.12", nNetId, nIpPort);


                    //this.serialPort1.Open();
                    if (result == true)
                    {
                        Util.Notify("PLC连接成功");
                        //Global.Log.Write("串口连接成功");

                    }
                    else
                    {
                        Util.Notify("PLC连接失败");
                        return;
                    }

                    if (null == hReadDataThread3D1)
                    {

                    }

                    hReadDataThread3D1 = new Thread(new ParameterizedThreadStart(ReceiveDataProc));
                    hReadDataThread3D1.IsBackground = true;
                    hReadDataThread3D1.Start();

                    //hReadDataThread3D2 = new Thread(new ParameterizedThreadStart(ReceiveDataProc2));
                    //hReadDataThread3D2.IsBackground = true;
                    //hReadDataThread3D2.Start();

                    if (null == hReadDataThread2D1)
                    {

                    }
                    hReadDataThread2D1 = new Thread(new ParameterizedThreadStart(ReceiveDataProc2D));
                    hReadDataThread2D1.IsBackground = true;
                    hReadDataThread2D1.Start();

                    hReadDataThread2D2 = new Thread(new ParameterizedThreadStart(ReceiveDataProc2D2));
                    hReadDataThread2D2.IsBackground = true;
                    hReadDataThread2D2.Start();

                    //hReadDataThreadPLC = new Thread(new ParameterizedThreadStart(ReceiveDataProcPLC));
                    //hReadDataThreadPLC.IsBackground = true;
                    //hReadDataThreadPLC.Start();


                }
                catch (Exception ex)
                {
                    //Global.Log.Write("串口打开失败," + ex.Message);

                    Util.Notify("串口打开失败," + ex.Message, true);
                    //throw new ApplicationException("串口打开失败," + ex.Message);
                }
            }
        }

        private void ReceiveDataProc2(object o)
        {
            while (true)
            //while (true)
            {
                if (bClsoe)
                {
                    Util.Notify("退出");
                    Util.writelogsss("3D-plcFrm退出!!!!");

                    break;
                }
                hReceiveDataEvent2.WaitOne(TimeSpan.FromSeconds(15));
                Thread.Sleep(100);
                //this.serialPort1.DiscardInBuffer();
                this.sjsendOut = "D0101001010";
                //this.signNum = 1010;
                string text2 = "";
                int receivedIn3D = -10;
                //this.recedstsj();
                try
                {
                    //string text = "%01#RD" + this.sjsendOut + "**\r";
                    //this.serialPort1.Write(text);//"%01#RDD0120201202**\r"
                    this.nStartAddr = 1211;


                    int nCount = 2;
                    short[] pValue = new short[1];//缓冲区
                    int nNetId = 0;
                    int nRet = 0;
                    lock (plcLock)
                    {
                        nRet = H3u_Read_Soft_Elem_Int16(SoftElemType.REGI_H3U_DW, nStartAddr, nCount, pValue, nNetId);
                    }

                    int fValue = pValue[0];

                    Thread.Sleep(100);           //"%01#RDD0120201202**\r"

                    if (nRet > -1)
                    {

                        receivedIn3D = fValue;
                        if (101 == receivedIn3D || 102 == receivedIn3D || 103 == receivedIn3D)
                        {
                            //int num = 0;
                            //this.sendOut = num.ToString();
                            //this.adres = "D0120001200";
                            //this.sendstsj("D0100001000", num.ToString());
                            Util.writelogsss("1211-----" + receivedIn3D.ToString());

                            if (null != ModbusTcpEvent3d2)
                            {
                                hReceiveDataEvent2.Reset();//停止监听
                                Util.writelogsss("hReceiveDataEvent2.Reset");

                                ModbusTcpEvent3d2(this, new ModbusEventArgs(receivedIn3D, 1211));
                            }
                            Util.Notify("收到PLC触发3D信号");
                        }


                    }

                }
                catch (Exception e)
                {
                    Util.Notify(text2 + e.Message, true);
                    Util.writelogsss("3D-plcFrm:"+ e.Message);

                    //Global.Log.Write(text2 + e.Message);
                }


            }
            //Util.Notify("Com連接失敗!!");

            //Global.Log.Write("Com連接失敗!!");
        }
        private void ReceiveDataProc(object o)
        {
            while (true)
            //while (true)
            {
                if (bClsoe)
                {
                    Util.Notify("退出");
                    Util.writelogsss("3D-plcFrm退出!!!!");

                    break;
                }
                hReceiveDataEvent.WaitOne(TimeSpan.FromSeconds(30));
                Thread.Sleep(100);
                //this.serialPort1.DiscardInBuffer();
                this.sjsendOut = "D0101001010";
                //this.signNum = 1010;
                string text2 = "";
                int receivedIn3D = -10;
                //this.recedstsj();
                try
                {
                    //string text = "%01#RD" + this.sjsendOut + "**\r";
                    //this.serialPort1.Write(text);//"%01#RDD0120201202**\r"
                    int nStartAddr11 = 4043;


                    int nCount = 2;
                    short[] pValue = new short[1];//缓冲区
                    int nNetId = 0;
                    int nRet = 0;
                    lock (plcLock)
                    {
                        nRet = H3u_Read_Soft_Elem_Int16(SoftElemType.REGI_H3U_DW, nStartAddr11, nCount, pValue, nNetId);
                    }

                    int fValue = pValue[0];

                    Thread.Sleep(100);           //"%01#RDD0120201202**\r"

                    if (nRet > -1)
                    {

                        receivedIn3D = fValue;
                        if (1 == receivedIn3D || 2 == receivedIn3D)
                        {
                            //int num = 0;
                            //this.sendOut = num.ToString();
                            //this.adres = "D0120001200";
                            //this.sendstsj("D0100001000", num.ToString());
                            Util.writelogsss("4043-----" + receivedIn3D.ToString());

                            if (null != ModbusTcpEvent3d)
                            {
                                hReceiveDataEvent.Reset();//停止监听
                                Util.writelogsss("hReceiveDataEvent.Reset");

                                ModbusTcpEvent3d(this, new ModbusEventArgs(receivedIn3D, 4043));
                            }
                            Util.Notify("收到PLC触发3D信号");
                        }


                    }

                }
                catch (Exception e)
                {
                    Util.Notify(text2 + e.Message, true);
                    Util.writelogsss("3D-plcFrm:" + e.Message);

                    //Global.Log.Write(text2 + e.Message);
                }


            }
            //Util.Notify("Com連接失敗!!");

            //Global.Log.Write("Com連接失敗!!");
        }

        private void ReceiveDataProc2D(object o)
        {
            while (true)
            //while (true)
            {
                if (bClsoe)
                {
                    Util.Notify("退出");
                    Util.writelogsss("2D-plcFrm退出!!!!");

                    break;
                }
                hReceiveDataEvent2D.WaitOne();
                Thread.Sleep(100);
                //this.serialPort1.DiscardInBuffer();
                this.sjsendOut = "D0101001010";
                //this.signNum = 1010;
                string text2 = "";

                //this.recedstsj();
                try
                {
                    //string text = "%01#RD" + this.sjsendOut + "**\r";
                    //this.serialPort1.Write(text);//"%01#RDD0120201202**\r"
                    int nStartAddr2d = 4040;

                    int receivedIn1 = -10;
                    int nCount = 2;
                    short[] pValue = new short[1];//缓冲区
                    int nNetId = 0;
                    int nRet = 0;
                    lock (plcLock)
                    {
                        nRet = H3u_Read_Soft_Elem_Int16(SoftElemType.REGI_H3U_DW, nStartAddr2d, nCount, pValue, nNetId);
                    }

                    int fValue = pValue[0];

                    Thread.Sleep(100);           //"%01#RDD0120201202**\r"

                    if (nRet > -1)
                    {
                        //Util.writelogsss("1215-----" + fValue.ToString());
                        //SetNotifyMessage(string.Format("图像处理异常"));

                        receivedIn1 = fValue;
                        if (receivedIn1>0)
                        {
                            //int num = 0;
                            //this.sendOut = num.ToString();
                            //this.adres = "D0120001200";
                            //this.sendstsj("D0100001000", num.ToString());
                            Util.writelogsss("4040-----" + receivedIn1.ToString());

                            if (null != ModbusTcpEvent)
                            {
                                hReceiveDataEvent2D.Reset();//停止监听
                                Util.writelogsss("hReceiveDataEvent2D.Reset");

                                ModbusTcpEvent(this, new ModbusEventArgs(receivedIn1, 4040));
                            }
                            Util.Notify("收到PLC触发信号");
                        }


                    }

                    //nStartAddr2d = 1217;
                    //int receivedIn2 = -10;

                    //lock (plcLock)
                    //{
                    //    nRet = H3u_Read_Soft_Elem_Int16(SoftElemType.REGI_H3U_DW, nStartAddr2d, nCount, pValue, nNetId);
                    //}

                    //fValue = pValue[0];

                    //Thread.Sleep(60);           //"%01#RDD0120201202**\r"

                    //if (nRet > -1)
                    //{
                    //    receivedIn2 = fValue;
                    //    if (121 == receivedIn2)
                    //    {
                    //        //int num = 0;
                    //        //this.sendOut = num.ToString();
                    //        //this.adres = "D0120001200";
                    //        //this.sendstsj("D0100001000", num.ToString());

                    //        if (null != ModbusTcpEvent2d2)
                    //        {
                    //            hReceiveDataEvent2D.Reset();//停止监听
                    //            Util.writelogsss("hReceiveDataEvent2D2.Reset");
                    //            ModbusTcpEvent2d2(this, new ModbusEventArgs(receivedIn2, 1217));
                    //        }
                    //        Util.Notify("收到PLC触发信号");
                    //    }
                    //    recvValue = fValue;
                    //    //if (5 == receivedIn)
                    //    //{
                    //    //    //int num = 0;
                    //    //    //this.sendOut = num.ToString();
                    //    //    //this.adres = "D0120001200";
                    //    //    //this.sendstsj("D0100001000", num.ToString());

                    //    //    if (null != ModbusTcpEvent2d2)
                    //    //    {
                    //    //        hReceiveDataEvent2D.Reset();//停止监听
                    //    //        ModbusTcpEvent2d2(this, new ModbusEventArgs(receivedIn, 1220));
                    //    //    }
                    //    //    Util.Notify("收到PLC触发信号");
                    //    //}
                    //}



                }
                catch (Exception e)
                {
                    Util.Notify(text2 + e.Message, true);
                    Util.writelogsss("2D-plcFrm:" + e.Message);

                    //Global.Log.Write(text2 + e.Message);
                }

                //if(!serialPort1.IsOpen)
                //{
                //    this.serialPort1.Open();

                //}
                //this.sjsendOut = "D0101201012";
                //this.signNum = 1012;
                //this.recedstsj2d();
            }
        }
        private void ReceiveDataProc2D2(object o)
        {
            while (true)
            //while (true)
            {
                if (bClsoe)
                {
                    Util.Notify("退出");
                    Util.writelogsss("2D-plcFrm退出!!!!");

                    break;
                }
                hReceiveDataEvent2D2.WaitOne();
                Thread.Sleep(100);
                //this.serialPort1.DiscardInBuffer();
                this.sjsendOut = "D0101001010";
                //this.signNum = 1010;
                string text2 = "";

                //this.recedstsj();
                try
                {
                    //string text = "%01#RD" + this.sjsendOut + "**\r";
                    //this.serialPort1.Write(text);//"%01#RDD0120201202**\r"
                    int nStartAddr2d = 4046;

                    int receivedIn1 = -10;
                    int nCount = 1;
                    short[] pValue = new short[1];//缓冲区
                    int nNetId = 0;
                    int nRet = 0;
                    lock (plcLock)
                    {
                        nRet = H3u_Read_Soft_Elem_Int16(SoftElemType.REGI_H3U_DW, nStartAddr2d, nCount, pValue, nNetId);
                    }

                    int fValue = pValue[0];

                    Thread.Sleep(100);           //"%01#RDD0120201202**\r"

                    if (nRet > -1)
                    {
                        //Util.writelogsss("1215-----" + fValue.ToString());
                        //SetNotifyMessage(string.Format("图像处理异常"));

                        receivedIn1 = fValue;
                        if (1 == receivedIn1)
                        {
                            //int num = 0;
                            //this.sendOut = num.ToString();
                            //this.adres = "D0120001200";
                            //this.sendstsj("D0100001000", num.ToString());
                            Util.writelogsss("4046-----" + receivedIn1.ToString());

                            if (null != ModbusTcpEvent)
                            {
                                hReceiveDataEvent2D2.Reset();//停止监听
                                Util.writelogsss("hReceiveDataEvent2D2.Reset");

                                ModbusTcpEvent2d2(this, new ModbusEventArgs(receivedIn1, 4046));
                            }
                            Util.Notify("收到PLC触发信号");
                        }


                    }



                }
                catch (Exception e)
                {
                    Util.Notify(text2 + e.Message, true);
                    Util.writelogsss("2D-plcFrm:" + e.Message);

                    //Global.Log.Write(text2 + e.Message);
                }

                //if(!serialPort1.IsOpen)
                //{
                //    this.serialPort1.Open();

                //}
                //this.sjsendOut = "D0101201012";
                //this.signNum = 1012;
                //this.recedstsj2d();
            }
        }
        private void ReceiveDataProcPLC(object o)
        {
            while (true)
            //while (true)
            {
                if (bClsoe)
                {
                    Util.Notify("退出");
                    Util.writelogsss("2D-plcFrm退出!!!!");

                    break;
                }
                hReceiveDataEventPLC.WaitOne();
                Thread.Sleep(100);
                //this.serialPort1.DiscardInBuffer();
                this.sjsendOut = "D0101001010";
                //this.signNum = 1010;
                string text2 = "";

                //this.recedstsj();
                try
                {
                    //string text = "%01#RD" + this.sjsendOut + "**\r";
                    //this.serialPort1.Write(text);//"%01#RDD0120201202**\r"
                    int nStartAddr2d = 1204;

                    int receivedIn1 = -10;
                    int nCount = 2;
                    short[] pValue = new short[1];//缓冲区
                    int nNetId = 0;
                    int nRet = 0;
                    lock (plcLock)
                    {
                        nRet = H3u_Read_Soft_Elem_Int16(SoftElemType.REGI_H3U_DW, nStartAddr2d, nCount, pValue, nNetId);
                    }

                    int fValue = pValue[0];

                    Thread.Sleep(100);           //"%01#RDD0120201202**\r"

                    if (nRet > -1)
                    {
                        //Util.writelogsss("1215-----" + fValue.ToString());
                        //SetNotifyMessage(string.Format("图像处理异常"));

                        receivedIn1 = fValue;
                        if (1 == receivedIn1)
                        {
                            //int num = 0;
                            //this.sendOut = num.ToString();
                            //this.adres = "D0120001200";
                            //this.sendstsj("D0100001000", num.ToString());
                            Util.writelogsss("1204-----" + receivedIn1.ToString());

                            if (null != ModbusTcpEventplc)
                            {
                                hReceiveDataEventPLC.Reset();//停止监听
                                Util.writelogsss("hReceiveDataEventPLC.Reset");

                                ModbusTcpEventplc(this, new ModbusEventArgs(receivedIn1, 1204));
                            }
                            Util.Notify("收到PLC触发信号");
                        }


                    }


                }
                catch (Exception e)
                {
                    Util.Notify(text2 + e.Message, true);
                    Util.writelogsss("plcFrm:" + e.Message);

                    //Global.Log.Write(text2 + e.Message);
                }

                //if(!serialPort1.IsOpen)
                //{
                //    this.serialPort1.Open();

                //}
                //this.sjsendOut = "D0101201012";
                //this.signNum = 1012;
                //this.recedstsj2d();
            }
        }
        public void sendSingle(int value)
        {
            //this.sendOut = value.ToString();
            //this.adres = "D0120201202";
            this.serialPort1.DiscardOutBuffer();
            Thread.Sleep(50);
            this.sendstsj("D0120201202", value.ToString());

            Thread.Sleep(120);
            this.sjsendOut = "D0120201202";
            this.signNum = 1202;
            serialPort1.DiscardInBuffer();
            //recedstsj();

            Util.Notify("PLC Write 1202：" + value.ToString());
        }
        public void sendstHCsj(int addr, int sendmsg)
        {

            //代码示例1：把1234567890写入D200中
            //int nStartAddr = 200;
            int nCount = 1;
            short[] pValue = new short[1];//缓冲区
            int nNetId = 0;


            int nValue = sendmsg;
            pValue[0] = (short)nValue;


            int nRet = 0;
            //调用api写数据
            lock (plcLock)
            {
                nRet = H3u_Write_Soft_Elem_Int16(SoftElemType.REGI_H3U_DW, addr, nCount, pValue, nNetId);

            }
            if (1 == nRet)
            {
                Util.writelogsss("PLC Write "+ addr.ToString()+ "：" + sendmsg.ToString());

                //Global.Log.Write("写寄存器成功");
            }
            else
            {
                Thread.Sleep(20);
                lock (plcLock)
                {
                    nRet = H3u_Write_Soft_Elem_Int16(SoftElemType.REGI_H3U_DW, addr, nCount, pValue, nNetId);
                }


                if (1 == nRet)
                {
                    Util.writelogsss("PLC Write -2-" + addr.ToString() + "：" + sendmsg.ToString());

                    //Global.Log.Write("写寄存器成功");
                }
                else
                {
                    //Thread.Sleep(20);
                    //nRet = H3u_Write_Soft_Elem_Int16(SoftElemType.REGI_H3U_DW, addr, nCount, pValue, nNetId);

                    Util.Notify("写寄存器失败");
                    Util.writelogsss("写寄存器失败---" + nRet.ToString() + "---" + addr.ToString() + "：" + sendmsg.ToString());

                    //Global.Log.Write("写寄存器失败");
                }
                //Util.Notify("写寄存器失败");
                //Util.writelogsss("写寄存器失败" + nRet .ToString() + "---"+addr.ToString() + "：" + sendmsg.ToString());

                //Global.Log.Write("写寄存器失败");
            }

        }

        public void sendstHCFloatsj(int addr, float[] thevalue)
        {

            //代码示例1：把1234567890写入D200中
            //int nStartAddr = 200;
            int nCount = 20;
            float[] pValue = new float[10];//缓冲区
            int nNetId = 0;

            pValue = thevalue;
            //int nValue = sendmsg;
            //pValue[0] = nValue;



            //调用api写数据
            int nRet = H3u_Write_Soft_Elem_Float(SoftElemType.REGI_H3U_DW, addr, nCount, pValue, nNetId);

            if (1 == nRet)
            {
                Util.Notify("PLC Write " + addr.ToString() + "：" + thevalue[0].ToString());

                //Global.Log.Write("写寄存器成功");
            }
            else
            {
                Util.Notify("写寄存器失败");

                //Global.Log.Write("写寄存器失败");
            }

        }
        public void sendstStringsj(int addr, string thevalue)
        {

            try
            {
                //代码示例1：把1234567890写入D200中
                //int nStartAddr = 200;
                //int nCount = 2;
                byte[] pValue = UTF8Encoding.ASCII.GetBytes(thevalue);
                int nCount = pValue.Length / 2 + 1;

                //byte[] pValue = new byte[1];//缓冲区
                int nNetId = 0;

                //pValue = thevalue;
                //int nValue = sendmsg;
                //pValue[0] = thevalue;
                //byte[] keyArray = UTF8Encoding.UTF8.GetBytes(key);

                //byte[] vals = { 0x01, 0xAA, 0xB1, 0xDC, 0x10, 0xDD };
                //string str = BitConverter.ToString(vals);

                //调用api写数据
                lock (plcLock)
                {
                    int nRet = H3u_Write_Soft_Elem(SoftElemType.REGI_H3U_DW, addr, nCount, pValue, nNetId);
                    if (1 == nRet)
                    {
                        Util.writelogsss("PLC Write " + addr.ToString() + ":" + thevalue);

                        //Util.writelogsss("写寄存器成功");
                    }
                    else
                    {
                        Util.Notify("写寄存器失败");

                        //Util.writelogsss("写寄存器失败");
                    }
                }


            }
            catch (Exception ex)
            {
                //Util.writelogsss("串口打开失败," + ex.Message);
                //return "##";

                Util.Notify("串口打开失败," + ex.Message, true);
                //throw new ApplicationException("串口打开失败," + ex.Message);
            }




        }

        public string readstStringsj(int addr, int nCount)
        {

            //代码示例1：把1234567890写入D200中
            //int nStartAddr = 200;
            //int nCount = 2;
            //byte[] pValue = UTF8Encoding.UTF8.GetBytes(thevalue);
            //int nCount = pValue.Length / 2 + 1;
            try
            {
                byte[] pValue = new byte[nCount * 2];//缓冲区
                int nNetId = 0;

                //pValue = thevalue;
                //int nValue = sendmsg;
                //pValue[0] = thevalue;
                //byte[] keyArray = UTF8Encoding.UTF8.GetBytes(key);

                //byte[] vals = { 0x01, 0xAA, 0xB1, 0xDC, 0x10, 0xDD };
                //string str = BitConverter.ToString(vals);
                lock (plcLock)
                {
                    //调用api写数据
                    int nRet = H3u_Read_Soft_Elem(SoftElemType.REGI_H3U_DW, addr, nCount, pValue, nNetId);
                    string tttt = "";
                    //for(int i=0;i< nCount * 2; i++)
                    //{
                    //    int theee = (int)pValue[i];
                    //    tttt += Convert.ToString(theee);
                    //}
                    System.Text.ASCIIEncoding theccc = new ASCIIEncoding();
                    //string str = BitConverter.ToString(pValue);
                    string str = theccc.GetString(pValue);

                    //string[] brr = str.Split('-');
                    ////string str = tttt;
                    //for (int i = 0; i < brr.Length; i++)
                    //{
                    //    int theee = int.Parse(brr[i]);
                    //    tttt += Convert.ToString(theee);
                    //}
                    //str = tttt;

                    if (1 == nRet)
                    {
                        Util.writelogsss("PLC read " + addr.ToString() + ":" + str);
                        return str;
                        //Util.writelogsss("写寄存器成功");
                    }
                    else
                    {
                        Util.Notify("PLC read失败");
                        return "##";

                        //Util.writelogsss("写寄存器失败");
                    }
                }

            }
            catch (Exception ex)
            {
                //Util.writelogsss("串口打开失败," + ex.Message);
                return "##";

                Util.Notify("PLC read失败," + ex.Message, true);
                //throw new ApplicationException("串口打开失败," + ex.Message);
            }


        }
        public void sendstFloatsj(int addr, float thevalue)
        {

            //代码示例1：把1234567890写入D200中
            //int nStartAddr = 200;
            int nCount = 2;
            float[] pValue = new float[1];//缓冲区
            int nNetId = 0;

            //pValue = thevalue;
            //int nValue = sendmsg;
            pValue[0] = thevalue;



            //调用api写数据
            int nRet = H3u_Write_Soft_Elem_Float(SoftElemType.REGI_H3U_DW, addr, nCount, pValue, nNetId);

            if (1 == nRet)
            {
                Util.Notify("PLC Write " + addr.ToString() + "：" + pValue[0].ToString());

                //Global.Log.Write("写寄存器成功");
            }
            else
            {
                Util.Notify("写寄存器失败");

                //Global.Log.Write("写寄存器失败");
            }

        }



        private void FormPLC_Load(object sender, EventArgs e)
        {
            //string[] portNames = SerialPort.GetPortNames();
            groupBox6.Enabled = true;
            string[] portNames2 = SerialPort.GetPortNames();
            for (int i = 0; i < portNames2.Length; i++)
            {
                string item = portNames2[i];
                if(!Portnamebox.Items.Contains(item))
                {
                    this.Portnamebox.Items.Add(item);

                }
            }
            if (Portnamebox.Items.Count >0)
            {
                Portnamebox.SelectedIndex = Portnamebox.Items.IndexOf(UserSetting.Instance.IoRs232Param.ComName);
            }

            if (serialPort1.IsOpen)
            {
                this.comzt.Text = "串口连接成功";

                drpBaudRate.Text = UserSetting.Instance.IoRs232Param.BaudRate.ToString();
                // int x= Convert.ToInt16(Tools.ToolsFactory.Rs232Param.Parity);
                drpParity.SelectedIndex = Convert.ToInt16(UserSetting.Instance.IoRs232Param.Parity);
                drpDataBits.Text = UserSetting.Instance.IoRs232Param.DataBits.ToString();
                drpStopBits.Text = UserSetting.Instance.IoRs232Param.StopBits.ToString();

                //this.zckBox.CheckState = CheckState.Checked;
                //this.zckBox.Text = "自 动";
                //this.zckBox.ForeColor = Color.Green;

                if (null == ToolsFactory.DevParam)
                {
                    ToolsFactory.DevParam = new tagDevParam();
                }
                zhuanpanarcbox.Text = ToolsFactory.DevParam.putPos.ToString();
                XJOGspeed.Text = ToolsFactory.DevParam.outPos.ToString();
                putdelay.Text = ToolsFactory.DevParam.putDelaytm.ToString();
                outdelay.Text = ToolsFactory.DevParam.outDelaytm.ToString();
                picount.Text = ToolsFactory.DevParam.shotCount.ToString();
                sdspeed.Text = ToolsFactory.DevParam.manualSpeed.ToString();
                zdspeed.Text = ToolsFactory.DevParam.autoSpeed.ToString();


                XRUNspeed.Text = ToolsFactory.DevParam.shotPos[0].ToString();
                UJOGspeed.Text = ToolsFactory.DevParam.shotPos[1].ToString();
                URUNspeed.Text = ToolsFactory.DevParam.shotPos[2].ToString();
                OJOGspeed.Text = ToolsFactory.DevParam.shotPos[3].ToString();
                ORUNspeed.Text = ToolsFactory.DevParam.shotPos[4].ToString();


                //if (null != hReadDataThread)
                //    hReceiveDataEvent.Reset();
            }

            //this.serialPort1.BaudRate = 115200;
            //this.serialPort1.DataBits = 8;
            //this.serialPort1.StopBits = StopBits.One;
            //this.serialPort1.Parity = Parity.Odd;


        }



        private void Btn_SaveCOM_Click(object sender, EventArgs e)
        {
            //DialogResult result = MessageBox.Show("确定保存参数？", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            //if (result != DialogResult.OK)
            //{
            //    return;
            //}
            ////串口通讯
            try
            {
                UserSetting.Instance.IoRs232Param.Use = true;

                UserSetting.Instance.IoRs232Param.ComName = Portnamebox.Text;
                UserSetting.Instance.IoRs232Param.BaudRate = int.Parse(drpBaudRate.Text);

                UserSetting.Instance.IoRs232Param.Parity = (System.IO.Ports.Parity)drpParity.SelectedIndex;
                UserSetting.Instance.IoRs232Param.DataBits = int.Parse(drpDataBits.Text);
                UserSetting.Instance.IoRs232Param.StopBits = (System.IO.Ports.StopBits)int.Parse(drpStopBits.Text);

                //ToolsFactory.Rs232Param.ComName = "COM4";
                //ToolsFactory.Rs232Param.BaudRate = 19200;

                //ToolsFactory.Rs232Param.Parity = "1";
                //ToolsFactory.Rs232Param.DataBits = "8";
                //ToolsFactory.Rs232Param.StopBits = "1";

                //ToolsFactory.SaveTools(UserSetting.Instance.ProjectPath);
                UserSetting.Instance.SaveSetting();
                //MessageBox.Show("保存成功", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Util.Notify("串口数据保存失败！"+ex.Message,true);
                //MessageBox.Show("保存失败 :" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //UpdateOnce.Enabled = true;
        }


        private void Portnamebox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void sendmvzt()
        {
            string text = "%01#WCS" + this.sendOut + "**\r";
            this.serialPort1.Write(text);
        }

        private void recedsj()
        {
            string text = "%01#RD" + this.sjsendOut + "**\r";
            this.serialPort1.Write(text);
            Thread.Sleep(25);
            if (this.serialPort1.BytesToRead > 0)
            {
                string text2 = this.serialPort1.ReadExisting();

                if ((null != text2) && (17 == text2.Length) )
                {
                    string str = text2.Substring(6, 2);
                    string str2 = text2.Substring(8, 2);
                    string str3 = text2.Substring(10, 2);
                    string str4 = text2.Substring(12, 2);
                    string value = str4 + str3 + str2 + str;
                    this.receivedIn = Convert.ToInt32(value, 16);
                    this.serialPort1.DiscardInBuffer();
                    this.dateVtion();
                }
                else
                {
                    Util.Notify("recedsj:" + text2.Length.ToString());
                }

            }
        }


        private void sendzt()
        {
            int num = Convert.ToInt32(this.sendOut.Substring(5, 1));
            string text = "%01#WCS" + this.sendOut + "**\r";
            this.serialPort1.Write(text);
            Thread.Sleep(120);
            if (this.serialPort1.BytesToRead > 0)
            {
                this.serialPort1.DiscardInBuffer();
            }
            if (num == 0 && this.signNum > 0)
            {
                this.recedsj();
            }
        }

        private void sendsj()
        {
            string text = this.sendOut;
            while (text.Length < 8)
            {
                text = "0" + text;
            }
            string str = text.Substring(0, 2);
            string str2 = text.Substring(2, 2);
            string str3 = text.Substring(4, 2);
            string str4 = text.Substring(6, 2);
            string str5 = str4 + str3 + str2 + str;
            string text2 = "%01#WD" + this.adres + str5 + "**\r";
            this.serialPort1.Write(text2);//"%01#WDD02400024016F000000**\r"
        }

        private void sendsj32(string addr, string sendmsg)
        {
            string text = sendmsg;
            while (text.Length < 8)
            {
                text = "0" + text;
            }
            string str = text.Substring(0, 2);
            string str2 = text.Substring(2, 2);
            string str3 = text.Substring(4, 2);
            string str4 = text.Substring(6, 2);
            string str5 = str4 + str3 + str2 + str;
            string text2 = "%01#WD" + addr + str5 + "**\r";
            this.serialPort1.Write(text2);//"%01#WDD02490024900100**\r"
                                          //if (addr == "D0120201202") Util.Notify(text2);
                                          //Global.Log.Write("结果已发送");
        }
        public void sendstsj(string addr, string sendmsg)
        {

            string text = sendmsg;
            while (text.Length < 4)
            {
                text = "0" + text;
            }
            string str = text.Substring(0, 2);
            string str2 = text.Substring(2, 2);
            string str3 = str2 + str;
            string text2 = "%01#WD" + addr + str3 + "**\r";
            this.serialPort1.Write(text2);//"%01#WDD02490024900100**\r"
                                          //if (addr == "D0120201202") Util.Notify(text2);
                                          //Global.Log.Write("结果已发送");

        }

        private void dateVtion()
        {
            switch (this.signNum)
            {
                case 11:
                    this.XJOGspeed.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 12:
                    this.XRUNspeed.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 13:
                    this.UJOGspeed.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 14:
                    this.URUNspeed.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 15:
                    this.OJOGspeed.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 16:
                    this.ORUNspeed.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 17:
                    this.XPOST1TXT.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 18:
                    this.XPOST2TXT.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 19:
                    this.XPOST3TXT.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 20:
                    this.XPOST4TXT.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 21:
                    this.zhuanpanarcbox.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 22:
                    this.pianarcbox111.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 1:
                    this.outdelay.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 2:
                    this.picount.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 3:
                    this.signNum = 0;
                    this.ztdateVtion();
                    break;
            }
        }

        private void ztdateVtion()
        {
            int num = this.receivedIn;
            switch (num)
            {
                case 1:
                    this.ztBox.Text = "急停按下！";
                    break;
                case 2:
                    this.ztBox.Text = "马达负极限报警！";
                    break;
                case 3:
                    this.ztBox.Text = "马达正极限报警！";
                    break;
                case 4:
                    this.ztBox.Text = "伺服驱动报警！";
                    break;
                default:
                    switch (num)
                    {
                        case 11:
                            this.ztBox.Text = "设备运行中！";
                            break;
                        case 12:
                            this.ztBox.Text = "设备待机中！";
                            break;
                    }
                    break;
            }
        }

        private void download()
        {
            for (int i = 1; i < 11; i++)
            {
                this.serialPort1.DiscardInBuffer();
                switch (i)
                {
                    case 1:
                        this.sjsendOut = "D0010000101";
                        this.signNum = 1;
                        break;
                    case 2:
                        this.sjsendOut = "D0240002401";
                        this.signNum = 2;
                        break;
                    case 3:
                        this.sjsendOut = "D0240202403";
                        this.signNum = 3;
                        break;
                    case 4:
                        this.sjsendOut = "D0240402405";
                        this.signNum = 4;
                        break;
                    case 5:
                        this.sjsendOut = "D0240602407";
                        this.signNum = 5;
                        break;
                    case 6:
                        this.sjsendOut = "D0240802409";
                        this.signNum = 6;
                        break;
                    case 7:
                        this.sjsendOut = "D0241002411";
                        this.signNum = 7;
                        break;
                    case 8:
                        this.sjsendOut = "D0241202413";
                        this.signNum = 8;
                        break;
                    case 9:
                        this.sjsendOut = "D0241402415";
                        this.signNum = 9;
                        break;
                    case 10:
                        this.sjsendOut = "D0241602417";
                        this.signNum = 10;
                        break;
                }
                this.recedsj();
            }
            this.downloadys();
        }

        private void downloadys()
        {
            for (int i = 1; i < 13; i++)
            {
                this.serialPort1.DiscardInBuffer();
                switch (i)
                {
                    case 1:
                        this.sjsendOut = "D3250232503";
                        this.signNum = 11;
                        break;
                    case 2:
                        this.sjsendOut = "D3250032501";
                        this.signNum = 12;
                        break;
                    case 3:
                        this.sjsendOut = "D3251232513";
                        this.signNum = 13;
                        break;
                    case 4:
                        this.sjsendOut = "D3251032511";
                        this.signNum = 14;
                        break;
                    case 5:
                        this.sjsendOut = "D3252232523";
                        this.signNum = 15;
                        break;
                    case 6:
                        this.sjsendOut = "D3252032521";
                        this.signNum = 16;
                        break;
                    case 7:
                        this.sjsendOut = "D3260032601";
                        this.signNum = 17;
                        break;
                    case 8:
                        this.sjsendOut = "D3260232603";
                        this.signNum = 18;
                        break;
                    case 9:
                        this.sjsendOut = "D3260432605";
                        this.signNum = 19;
                        break;
                    case 10:
                        this.sjsendOut = "D3260632607";
                        this.signNum = 20;
                        break;
                    case 11:
                        this.sjsendOut = "D3261232613";
                        this.signNum = 21;
                        break;
                    case 12:
                        this.sjsendOut = "D3261032611";
                        this.signNum = 22;
                        break;
                }
                this.recedsj();
            }
        }

        private void zckBox_CheckedChanged(object sender, EventArgs e)
        {
            //this.sjsendOut = "D0120201202";
            //this.signNum = 1202;
            //recedstsj();

            //sendSingle(2);
            //Thread.Sleep(100);
            //this.sjsendOut = "D0120201202";
            //this.signNum = 1202;
            //serialPort1.DiscardInBuffer();
            //recedstsj();

            //if (this.zckBox.Checked)
            //{
            //    this.timer1.Enabled = true;
            //    this.zckBox.Text = "自  动";
            //    this.zckBox.ForeColor = Color.Green;
            //    this.groupBox1.Enabled = false;
            //}
            //else
            //{
            //    this.timer1.Enabled = false;
            //    this.sendOut = "R00100";
            //    this.sendmvzt();
            //    this.zckBox.Text = "手  动";
            //    this.zckBox.ForeColor = Color.Blue;
            //    this.zckBox.BackColor = SystemColors.Control;
            //    this.groupBox1.Enabled = true;
            //}
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //this.download();
        }


        private void button_load_plc_Click(object sender, EventArgs e)
        {
            //this.download();
            //MessageBox.Show("加载完成!");
            downloadys();
        }

        private void uploadbtn_Click(object sender, EventArgs e)
        {
            
            //int num = Convert.ToInt32(this.putbox.Text);
            //int num2 = Convert.ToInt32(this.outbox.Text);
            //int num3 = Convert.ToInt32(this.picture1.Text);
            //int num4 = Convert.ToInt32(this.picture2.Text);
            //int num5 = Convert.ToInt32(this.picture3.Text);
            //int num6 = Convert.ToInt32(this.picture4.Text);
            //int num7 = Convert.ToInt32(this.picture5.Text);
            //int num8 = Convert.ToInt32(this.sdspeed.Text);
            //int num9 = Convert.ToInt32(this.zdspeed.Text);
            //int num10 = (int)Convert.ToInt16(this.putdelay.Text);
            //int num11 = (int)Convert.ToInt16(this.outdelay.Text);
            //int num12 = (int)Convert.ToInt16(this.picount.Text);

            try
            {
                ToolsFactory.DevParam.putPos = int.Parse(zhuanpanarcbox.Text);
                ToolsFactory.DevParam.outPos = int.Parse(XJOGspeed.Text);
                ToolsFactory.DevParam.shotPos[0] = int.Parse(XRUNspeed.Text);
                ToolsFactory.DevParam.shotPos[1] = int.Parse(UJOGspeed.Text);
                ToolsFactory.DevParam.shotPos[2] = int.Parse(URUNspeed.Text);
                ToolsFactory.DevParam.shotPos[3] = int.Parse(OJOGspeed.Text);
                ToolsFactory.DevParam.shotPos[4] = int.Parse(ORUNspeed.Text);
                ToolsFactory.DevParam.manualSpeed = int.Parse(sdspeed.Text);
                ToolsFactory.DevParam.autoSpeed = int.Parse(zdspeed.Text);

                ToolsFactory.DevParam.putDelaytm = int.Parse(putdelay.Text);
                ToolsFactory.DevParam.outDelaytm = int.Parse(outdelay.Text);
                ToolsFactory.DevParam.shotCount = int.Parse(picount.Text);

            }
            catch (Exception  ex)
            {
                MessageBox.Show("数据有误"+ex.Message);
                return;
            }


            //Dowload2PLC();


            //MessageBox.Show("下载完成!");
        }


        public void Dowload2PLC()
        {

            if(serialPort1.IsOpen)
            {
                for (int i = 1; i < 13; i++)
                {
                    Thread.Sleep(10);
                    switch (i)
                    {
                        case 1:
                            this.sendOut = ToolsFactory.DevParam.putPos.ToString();
                            this.adres = "D0240002401";
                            this.sendsj();
                            break;
                        case 2:
                            this.sendOut = ToolsFactory.DevParam.outPos.ToString();
                            this.adres = "D0240202403";
                            this.sendsj();
                            break;
                        case 3:
                            this.sendOut = ToolsFactory.DevParam.shotPos[0].ToString();
                            this.adres = "D0240402405";
                            this.sendsj();
                            break;
                        case 4:
                            this.sendOut = ToolsFactory.DevParam.shotPos[1].ToString();
                            this.adres = "D0240602407";
                            this.sendsj();
                            break;
                        case 5:
                            this.sendOut = ToolsFactory.DevParam.shotPos[2].ToString();
                            this.adres = "D0240802409";
                            this.sendsj();
                            break;
                        case 6:
                            this.sendOut = ToolsFactory.DevParam.shotPos[3].ToString();
                            this.adres = "D0241002411";
                            this.sendsj();
                            break;
                        case 7:
                            this.sendOut = ToolsFactory.DevParam.shotPos[4].ToString();
                            this.adres = "D0241202413";
                            this.sendsj();
                            break;
                        case 8:
                            this.sendOut = ToolsFactory.DevParam.manualSpeed.ToString();
                            this.adres = "D0241402415";
                            this.sendsj();
                            break;
                        case 9:
                            this.sendOut = ToolsFactory.DevParam.autoSpeed.ToString();
                            this.adres = "D0241602417";
                            this.sendsj();
                            break;
                        case 10:
                            this.sendOut = ToolsFactory.DevParam.putDelaytm.ToString();
                            this.adres = "D0249002490";
                            //this.sendstsj();
                            break;
                        case 11:
                            this.sendOut = ToolsFactory.DevParam.outDelaytm.ToString();
                            this.adres = "D0249102491";
                            //this.sendstsj();
                            break;
                        case 12:
                            this.sendOut = ToolsFactory.DevParam.shotCount.ToString();
                            this.adres = "D0249202492";
                            //this.sendstsj();
                            break;
                    }
                }
                Util.Notify("下载数据至PLC完成!");
            }

        }



        private void button1_Click(object sender, EventArgs e)
        {
            int num = 4;
            this.sendOut = num.ToString();
            this.adres = "D0120101201";
            //this.sendstsj();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //this.serialPort1.DiscardInBuffer();

            //this.sjsendOut = "D0120101201";
            //this.signNum = 11;
            //this.recedstsj();
        }


        private void leftbtn_MouseDown(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00501";
            this.leftbtn.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void leftbtn_MouseUp(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00500";
            this.leftbtn.BackColor = SystemColors.Control;
            //this.sjsendOut = "D0010000101";
            //this.signNum = 1;
            this.sendzt();
        }

        private void rightbtn_MouseDown(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00601";
            this.rightbtn.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void rightbtn_MouseUp(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00600";
            this.rightbtn.BackColor = SystemColors.Control;
            this.sjsendOut = "D0010000101";
            this.signNum = 1;
            this.sendzt();
        }
        private void UJOGADD_MouseDown(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00511";
            this.UJOGADD.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void UJOGADD_MouseUp(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00510";
            this.UJOGADD.BackColor = SystemColors.Control;
            //this.sjsendOut = "D0010000101";
            //this.signNum = 1;
            this.sendzt();
        }

        private void CHUIQI1_MouseDown(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00661";
            this.CHUIQI1.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void CHUIQI1_MouseUp(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00660";
            this.CHUIQI1.BackColor = SystemColors.Control;
            //this.sjsendOut = "D0010000101";
            //this.signNum = 1;
            this.sendzt();
        }

        private void CHUIQI2_MouseDown(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00671";
            this.CHUIQI2.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void CHUIQI2_MouseUp(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00670";
            this.CHUIQI2.BackColor = SystemColors.Control;
            //this.sjsendOut = "D0010000101";
            //this.signNum = 1;
            this.sendzt();
        }



        private void UJOGSUB_MouseDown(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00611";
            this.UJOGSUB.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void UJOGSUB_MouseUp(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00610";
            this.UJOGSUB.BackColor = SystemColors.Control;
            //this.sjsendOut = "D0010000101";
            //this.signNum = 1;
            this.sendzt();
        }

        private void CHUJOGADD_MouseDown(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00521";
            this.CHUJOGADD.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void CHUJOGADD_MouseUp(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00520";
            this.CHUJOGADD.BackColor = SystemColors.Control;
            //this.sjsendOut = "D0010000101";
            //this.signNum = 1;
            this.sendzt();
        }


        private void CHUJOGSUB_MouseDown(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00621";
            this.CHUJOGSUB.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void CHUJOGSUB_MouseUp(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00620";
            this.CHUJOGSUB.BackColor = SystemColors.Control;
            //this.sjsendOut = "D0010000101";
            //this.signNum = 1;
            this.sendzt();
        }
        private void putbtn_Click(object sender, EventArgs e)
        {
            int num = int.Parse(zhuanpanarcbox.Text);
            this.sendsj32("D3261232613", num.ToString());

            //this.sendOut = "D3261232612";
            //this.sendmvzt();
            //Thread.Sleep(50);
            //this.sendOut = "R00520";
            //this.sendmvzt();
        }


        private void outbtn_Click(object sender, EventArgs e)
        {
            int num = int.Parse(XJOGspeed.Text);
            this.sendsj32("D3250232503", num.ToString());
            //this.sendOut = "R00531";
            //this.sendmvzt();
            //Thread.Sleep(50);
            //this.sendOut = "R00530";
            //this.sendmvzt();
        }

        private void picbtn1_Click(object sender, EventArgs e)
        {
            int num = int.Parse(XRUNspeed.Text);
            this.sendsj32("D3250032501", num.ToString());
            //this.sendOut = "R00541";
            //this.sendmvzt();
            //Thread.Sleep(50);
            //this.sendOut = "R00540";
            //this.sendmvzt();
        }

        private void picbtn2_Click(object sender, EventArgs e)
        {
            int num = int.Parse(UJOGspeed.Text);
            this.sendsj32("D3251232513", num.ToString());
            //this.sendOut = "R00551";
            //this.sendmvzt();
            //Thread.Sleep(50);
            //this.sendOut = "R00550";
            //this.sendmvzt();
        }

        private void picbtn3_Click(object sender, EventArgs e)
        {
            int num = int.Parse(URUNspeed.Text);
            this.sendsj32("D3251032511", num.ToString());
            //this.sendOut = "R00561";
            //this.sendmvzt();
            //Thread.Sleep(50);
            //this.sendOut = "R00560";
            //this.sendmvzt();
        }

        private void picbtn4_Click(object sender, EventArgs e)
        {
            int num = int.Parse(ORUNspeed.Text);
            this.sendsj32("D3252032521", num.ToString());
            //this.sendOut = "R00571";
            //this.sendmvzt();
            //Thread.Sleep(50);
            //this.sendOut = "R00570";
            //this.sendmvzt();
        }

        private void picbtn5_Click(object sender, EventArgs e)
        {
            int num = int.Parse(OJOGspeed.Text);
            this.sendsj32("D3252232523", num.ToString());
            //this.sendOut = "R00581";
            //this.sendmvzt();
            //Thread.Sleep(50);
            //this.sendOut = "R00580";
            //this.sendmvzt();
        }
        private void OnClose(object sender, FormClosingEventArgs e)
        {
            bClsoe = true;

            if (serialPort1.IsOpen)
                serialPort1.Close();
            Thread.Sleep(50);


        }

        private void FormPLC_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void FormPLC_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            timer1.Enabled = false;
            Btn_SaveCOM_Click(sender, e);
            //try
            //{
            //    ToolsFactory.DevParam.putPos = int.Parse(putbox.Text);
            //    ToolsFactory.DevParam.outPos = int.Parse(outbox.Text);
            //    ToolsFactory.DevParam.putDelaytm = int.Parse(putdelay.Text);
            //    ToolsFactory.DevParam.outDelaytm = int.Parse(outdelay.Text);
            //    ToolsFactory.DevParam.shotCount = int.Parse(picount.Text);
            //    ToolsFactory.DevParam.manualSpeed = int.Parse(sdspeed.Text);
            //    ToolsFactory.DevParam.autoSpeed = int.Parse(zdspeed.Text);
            //    ToolsFactory.DevParam.shotPos[0] = int.Parse(picture1.Text);
            //    ToolsFactory.DevParam.shotPos[1] = int.Parse(picture2.Text);
            //    ToolsFactory.DevParam.shotPos[2] = int.Parse(picture3.Text);
            //    ToolsFactory.DevParam.shotPos[3] = int.Parse(picture4.Text);
            //    ToolsFactory.DevParam.shotPos[4] = int.Parse(picture5.Text);
            //}
            //catch (Exception ex)
            //{
            //    Common.Util.Notify("PLC Save Data error" + ex.Message,true);
            //}


        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            int num = 3;
            this.sendstsj("D0100101001", num.ToString());
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            int num = 4;
            this.sendstsj("D0100201002", num.ToString());
        }

        private void CHUIQI1_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00661";
            //this.leftbtn.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void CHUIQI2_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00671";
            //this.leftbtn.BackColor = Color.CadetBlue;
            this.sendzt();
        }



        private void XPOST1_Click(object sender, EventArgs e)
        {
            int num = int.Parse(XPOST1TXT.Text);
            this.sendsj32("D3260032601", num.ToString());
        }

        private void XPOST2_Click(object sender, EventArgs e)
        {
            int num = int.Parse(XPOST2TXT.Text);
            this.sendsj32("D3260232603", num.ToString());
        }

        private void XPOST3_Click(object sender, EventArgs e)
        {
            int num = int.Parse(XPOST3TXT.Text);
            this.sendsj32("D3260432605", num.ToString());
        }

        private void XPOST4_Click(object sender, EventArgs e)
        {
            int num = int.Parse(XPOST4TXT.Text);
            this.sendsj32("D3260632607", num.ToString());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int num = int.Parse(pianarcbox111.Text);
            this.sendsj32("D3261032611", num.ToString());
        }

        private void AUTOBTN_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00800";
            //this.leftbtn.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void MENOBTN_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00801";
            //this.leftbtn.BackColor = Color.CadetBlue;
            this.sendzt();
        }


    }
}
