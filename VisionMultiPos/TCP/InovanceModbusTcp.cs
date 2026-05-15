using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Yoga.Common;

public enum SoftElemType
{
    //AM600
    ELEM_QX = 0,     //QX元件
    ELEM_MW = 1,     //MW元件
    ELEM_X = 2,      //X元件(对应QX200~QX300)
    ELEM_Y = 3,      //Y元件(对应QX300~QX400)

    //H3U
    REGI_H3U_Y = 0x20,       //Y元件的定义	
    REGI_H3U_X = 0x21,      //X元件的定义							
    REGI_H3U_S = 0x22,      //S元件的定义				
    REGI_H3U_M = 0x23,      //M元件的定义							
    REGI_H3U_TB = 0x24,     //T位元件的定义				
    REGI_H3U_TW = 0x25,     //T字元件的定义				
    REGI_H3U_CB = 0x26,     //C位元件的定义				
    REGI_H3U_CW = 0x27,     //C字元件的定义				
    REGI_H3U_DW = 0x28,     //D字元件的定义				
    REGI_H3U_CW2 = 0x29,        //C双字元件的定义
    REGI_H3U_SM = 0x2a,     //SM
    REGI_H3U_SD = 0x2b,     //
    REGI_H3U_R = 0x2c       //

}

namespace Yoga.TCP
{
    public class ModbusEventArgs : EventArgs
    {
        public readonly int modcmd;//指令号
        public readonly int nStartAddr;//地址

        public ModbusEventArgs(int cmd, int addr)
        {
            modcmd = cmd;
            nStartAddr = addr;
        }
    }

    public class InovanceModbusTcp
    {
        #region //标准库
        [DllImport("StandardModbusApi.dll", EntryPoint = "Init_ETH_String", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Init_ETH_String(string sIpAddr, int nNetId = 0, int IpPort = 502);

        [DllImport("StandardModbusApi.dll", EntryPoint = "Exit_ETH", CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Exit_ETH(int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Write_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Write_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "H3u_Read_Soft_Elem_Float", CallingConvention = CallingConvention.Cdecl)]
        public static extern int H3u_Read_Soft_Elem_Float(SoftElemType eType, int nStartAddr, int nCount, float[] pValue, int nNetId = 0);


        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Write_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Write_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        [DllImport("StandardModbusApi.dll", EntryPoint = "Am600_Read_Soft_Elem", CallingConvention = CallingConvention.Cdecl)]
        public static extern int Am600_Read_Soft_Elem(SoftElemType eType, int nStartAddr, int nCount, byte[] pValue, int nNetId = 0);

        #endregion


        Thread hReadDataThread =null;
        bool bClsoe = false;
        public event  EventHandler<ModbusEventArgs>  ModbusTcpEvent;
        public ManualResetEvent hReceiveDataEvent = new ManualResetEvent(false);
        int nStartAddr = 0;
        bool bCalibflag = false;
        public bool bRun = false;
        private int invoanceIdx = 0;
        private string plcName;
        private string ip_address;
        private int nPort;
        private int nNetId;
        private bool isConnet = false;
        public InovanceModbusTcp(string ip, int port, int netId, int idx,int addr = 1200)
        {
            nStartAddr = addr;
            ip_address = ip;
            nPort = port;
            nNetId = netId;
            invoanceIdx = idx;
            plcName = "[PLC" + invoanceIdx.ToString() + "]";

        }

        public bool Connect()
        {
            isConnet = Init_ETH_String(ip_address, nNetId, nPort);
            if (isConnet)
            {
                Util.Notify(plcName + "连接成功!");
                if(null == hReadDataThread)
                {
                    hReadDataThread = new Thread(new ParameterizedThreadStart(ReceiveDataProc));
                    hReadDataThread.IsBackground = true;
                    hReadDataThread.Start(nStartAddr);
                }
            }
            else
            {
                Util.Notify(plcName + "连接失败!",true);
            }

            return isConnet;
        }

        public bool GetXY(ref int X, ref int Y)
        {
            int nval = 0;
            if (Read(130, ref nval))
            {
                X = nval;
            }
            else return false;
            if (Read(132, ref nval))
            {
                Y = nval;
            }
            else return false;
            return true;
        }

        public void EnableReceiveDataEvent(bool bEnable=true)
        {
            bRun = bEnable;
            if(bRun) Util.Notify(plcName+"等待指令...");
            else Util.Notify(plcName+"停止等待指令...");
        }


        public void  DoRun(bool  bflag)
        {
            bRun = bflag;
            bCalibflag = bflag;
        }

        public bool Close()
        {
            bClsoe = true;

            EnableReceiveDataEvent(false);
            Thread.Sleep(100);

            Exit_ETH(nNetId);
            if (null != hReadDataThread)
            {
                if (System.Threading.ThreadState.Unstarted != hReadDataThread.ThreadState)
                {
                    hReadDataThread.Abort();
                    while (System.Threading.ThreadState.Aborted != hReadDataThread.ThreadState)
                    {
                        //Debug.WriteLine("线程未结束");
                        Thread.Sleep(5);
                    }
                }
            }
            return true;
        }

        //写入OK  NG  其他
        public bool Write( int val, int nStartAddr = 131, int nCount = 2) 
        {
            byte[] pValue;
            if (2== nCount)
            {
                short s = (short)val;
                pValue = BitConverter.GetBytes(s);
            }
            else
            {
               pValue = BitConverter.GetBytes(val);
            }

            int nRet = H3u_Write_Soft_Elem(SoftElemType.REGI_H3U_DW, nStartAddr, nCount/2, pValue, nNetId);
            if (1 != nRet) Util.Notify(plcName + "write:" + nStartAddr.ToString() + "val:" + val.ToString()+"fail",true);
            else Util.Notify(plcName + "write:"+nStartAddr.ToString() + "val:" + val.ToString() + "成功");
            return 1 == nRet;
        }

        public bool Write(double val, int nStartAddr = 131)
        {
            int nCount = 4;
            byte[] pValue = BitConverter.GetBytes(val);
            
            int nRet = H3u_Write_Soft_Elem(SoftElemType.REGI_H3U_DW, nStartAddr, nCount, pValue, nNetId);
            if (1 != nRet) Util.Notify(plcName + "write:" + nStartAddr.ToString() + "val:" + val.ToString() + "失败",true);
            else Util.Notify(plcName + "write:" + nStartAddr.ToString()+"val:" +val.ToString() + "成功");
            return 1 == nRet;
        }
        public bool Write(int val, int nStartAddr = 131)
        {
            int nCount = 2;
            byte[] pValue = BitConverter.GetBytes(val);

            int nRet = H3u_Write_Soft_Elem(SoftElemType.REGI_H3U_DW, nStartAddr, nCount, pValue, nNetId);
            if (1 != nRet) Util.Notify(plcName + "write:" + nStartAddr.ToString() + "val:" + val.ToString() + "失败", true);
            else Util.Notify(plcName + "write:" + nStartAddr.ToString() + "val:" + val.ToString() + "成功");
            return 1 == nRet;
        }


        public bool Write(int x1, int x2, int y1,int nStartAddr)
        {
            int nRet;
            //double a = 1237.0231;
            //ushort nValue = 65534;
            //byte[] pValue1 = new byte[2];//缓冲区
            //把要写的数据存入缓冲区，备写
            //pValue1[0] = (byte)(nValue % 256);
            //pValue1[1] = (byte)(nValue / 256);

            //byte[] b = BitConverter.GetBytes(a);
            //byte[] b1 = BitConverter.GetBytes(nValue);

            byte[] X1 = BitConverter.GetBytes(y1);
            byte[] X2 = BitConverter.GetBytes(x2);
            byte[] Y1 = BitConverter.GetBytes(x1);

            //int nStartAddr = (sta  == JobStation.左工位)? 920:930;
            int nCount = 12;//寄存器个数
            byte[] pValue = new byte[12];//缓冲区

            for (int i = 0; i < 4; i++) pValue[i] = X1[i];
            for (int j = 4; j < 8; j++) pValue[j] = X2[j-4];
            for (int k = 8; k < 12; k++) pValue[k] = Y1[k-8];


            //调用api写数据
            nRet = H3u_Write_Soft_Elem(SoftElemType.REGI_H3U_DW, nStartAddr, nCount/2, pValue, nNetId);
            if(1 != nRet)
            {
                Util.Notify(plcName + "write:" + nStartAddr.ToString() + "失败", true);
            }

            else Util.Notify(plcName + "write data:" + x1.ToString() +" " + x2.ToString() + " " + y1.ToString() + "成功");
            Thread.Sleep(100);
            return (1 == nRet);
        }

        //D130 相机拍照 D920 Y D922 X1 D924 X2
        private void ReceiveDataProc(object o)
        {
            while (true)
            {
                if (bClsoe)
                {
                    Util.Notify(plcName+"退出");
                    break;
                }
                Thread.Sleep(1);
                if(isConnet)
                {
                    if (bRun)
                    {
                        int nval = -1;
                        int nval2 = -1;
                        int nval3 = -1;

                        bool bResult = Read((int)o, ref nval);
                        if (bResult)
                        {
                            if ((0 != nval))
                            {
                                ModbusTcpEvent(null, new ModbusEventArgs(nval, 1200));
                                Write(0,1200);
                            }
                            else
                            {
                                //Thread.Sleep(5);
                                bResult &= Read(1206, ref nval2);
                                if (bResult)
                                {
                                    if ((0 != nval2))
                                    {
                                        ModbusTcpEvent(null, new ModbusEventArgs(nval2, 1206));
                                        Write(0, 1206);
                                    }
                                }

                                //Thread.Sleep(5);
                                bResult &= Read(1208, ref nval3);
                                if (bResult)
                                {
                                    if ((0 != nval3))
                                    {
                                        ModbusTcpEvent(null, new ModbusEventArgs(nval3, 1208));
                                        Write(0, 1208);
                                    }
                                }

                            }
                        }
                        else
                        {
                            isConnet = false;
                        }

                    }
                }
                else
                {
                    Exit_ETH(nNetId);

                    Util.Notify(plcName + "连接中断", true);

                    Thread.Sleep(1000);
                    if (Connect())
                    {
                        EnableReceiveDataEvent();
                    }
                }
            }
        }

//         Stopwatch watch = new Stopwatch();
        public bool Read2(int nStartAddr, ref int val)
        {

            int nCount = 2;
            byte[] pValue = new byte[4];//缓冲区
            int nRet = H3u_Read_Soft_Elem(SoftElemType.REGI_H3U_DW, nStartAddr, nCount, pValue, nNetId);
            Thread.Sleep(15);
            val = (int)BitConverter.ToInt32(pValue, 0);
            if (1 == nRet)
            {
            }
            else
            {
                Util.Notify(plcName+"read:"+ nStartAddr.ToString() +"失败",true);
            }
            return (1 == nRet);
        }

        
        public bool  Read(int nStartAddr , ref int val)
        {
            int nCount = 2;
            byte[] pValue = new byte[2];//缓冲区

            int nRet = H3u_Read_Soft_Elem(SoftElemType.REGI_H3U_DW, nStartAddr, nCount, pValue, nNetId);
            val = (int)BitConverter.ToInt16(pValue, 0);
            //Thread.Sleep(20);

            if (1 == nRet)
            {
                if ((0!= val) /*&&( (1200 == nStartAddr)  || (1206 == nStartAddr))*/)//拍照专用
                {
                    //Write(0, nStartAddr);
                    Util.Notify(plcName + "read:" + nStartAddr.ToString() + "val:" + val.ToString());
                }
                //else if(0 != val)
                //{
                //    //Util.Notify("[" + invoanceIdx.ToString() + "]" + "Read addr" + nStartAddr.ToString() + "val:" + val.ToString());
                //}
            }
            else
            {
                Util.Notify(plcName + "read:" + nStartAddr.ToString()+"失败!",true);
            }
            return (1 == nRet);
        }
    }
}

