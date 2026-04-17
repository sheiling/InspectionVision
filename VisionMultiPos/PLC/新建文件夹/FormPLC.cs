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
using Yoga.PLC;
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

        public int signNum;
        public int nStartAddr = 1220;



        public event EventHandler<ModbusEventArgs> ModbusTcpEvent;
        private object portLockObj = new object();
        private bool bClsoe = false;
        Thread hReadDataThread = null;
        public ManualResetEvent hReceiveDataEvent = new ManualResetEvent(true);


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

               // this.serialPort1.BaudRate = int.Parse(UserSetting.Instance.IoRs232Param.BaudRate);
               //// this.serialPort1.BaudRate = int.Parse(ToolsFactory.Rs232Param.BaudRate);
               // //if (int.Parse(ToolsFactory.Rs232Param.DataBits) > 8 || int.Parse(ToolsFactory.Rs232Param.DataBits) < 5)
               // //    ToolsFactory.Rs232Param.DataBits = "8";
               // this.serialPort1.DataBits = int.Parse(UserSetting.Instance.IoRs232Param.DataBits);
               // //this.serialPort1.DataBits = int.Parse(ToolsFactory.Rs232Param.DataBits);
               // //if (int.Parse(ToolsFactory.Rs232Param.DataBits) > 1 )
               // //    ToolsFactory.Rs232Param.StopBits = "1";

               // this.serialPort1.StopBits = (StopBits)Convert.ToInt32(UserSetting.Instance.IoRs232Param.StopBits);
               // this.serialPort1.Parity = (Parity)Convert.ToInt32(UserSetting.Instance.IoRs232Param.Parity);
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
                        //Global.Log.Write("PLC连接成功");

                    }
                    else
                        Util.Notify("PLC连接失败");

                        //Global.Log.Write("PLC连接失败");

                    if (null == hReadDataThread)
                    {
                        hReadDataThread = new Thread(new ParameterizedThreadStart(ReceiveDataProc));
                        hReadDataThread.IsBackground = true;
                        hReadDataThread.Start();
                    }


                    //this.serialPort1.Open();
                    //if (this.serialPort1.IsOpen)
                    //{
                    //    Util.Notify("串口连接成功");
                    //}

                    //if (null == hReadDataThread)
                    //{
                    //    hReadDataThread = new Thread(new ParameterizedThreadStart(ReceiveDataProc));
                    //    hReadDataThread.IsBackground = true;
                    //    hReadDataThread.Start(1200);
                    //}
                }
                catch (Exception ex)
                {
                    Util.Notify("PLC连接失败," + ex.Message,true);
                    //throw new ApplicationException("串口打开失败," + ex.Message);
                }
            }
        }

        private void ReceiveDataProc(object o)
        {
            while (true)
            {
                if (bClsoe)
                {
                    Util.Notify("退出");
                    break;
                }
                hReceiveDataEvent.WaitOne();
                Thread.Sleep(50);
                //this.serialPort1.DiscardInBuffer();
                this.sjsendOut = "D0101001010";
                this.signNum = 1220;
                this.nStartAddr = 1220;
                this.recedstsj();
            }
            Util.Notify("Com連接失敗!!", true);


            //while (serialPort1.IsOpen)
            //{
            //    if (bClsoe)
            //    {
            //        Util.Notify("退出");
            //        break;
            //    }
            //    hReceiveDataEvent.WaitOne();
            //    Thread.Sleep(5);
            //    this.serialPort1.DiscardInBuffer();
            //    this.sjsendOut = "D0120001200";
            //    this.signNum = 1200;
            //    this.recedstsj();
            //}
            //Util.Notify("Com連接失敗!!",true);
        }

        public void sendSingle(int value)
        {
            //this.sendOut = value.ToString("X");
            //this.adres = "D0120201202";
            this.serialPort1.DiscardOutBuffer();
            Thread.Sleep(50);
            this.sendstsj("D0120201202", value.ToString("X"));

            Thread.Sleep(120);
            this.sjsendOut = "D0120201202";
            this.signNum = 1202;
            serialPort1.DiscardInBuffer();
            recedstsj();

            Util.Notify("PLC Write 1202：" + value.ToString());
        }

        public void sendstHCsj(int addr, int sendmsg)
        {

            //代码示例1：把1234567890写入D200中
            //int nStartAddr = 200;
            int nCount = 2;
            int[] pValue = new int[1];//缓冲区
            int nNetId = 0;


            int nValue = sendmsg;
            pValue[0] = nValue;



            //调用api写数据
            int nRet = H3u_Write_Soft_Elem_Int32(SoftElemType.REGI_H3U_DW, addr, nCount, pValue, nNetId);

            if (1 == nRet)
            {
                Util.Notify("PLC Write 1217：" + sendmsg.ToString());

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

                drpBaudRate.Text = UserSetting.Instance.IoRs232Param.BaudRate;
                // int x= Convert.ToInt16(Tools.ToolsFactory.Rs232Param.Parity);
                drpParity.SelectedIndex = Convert.ToInt16(UserSetting.Instance.IoRs232Param.Parity);
                drpDataBits.Text = UserSetting.Instance.IoRs232Param.DataBits;
                drpStopBits.Text = UserSetting.Instance.IoRs232Param.StopBits;

                //this.zckBox.CheckState = CheckState.Checked;
                //this.zckBox.Text = "自 动";
                //this.zckBox.ForeColor = Color.Green;

                if (null == ToolsFactory.DevParam)
                {
                    ToolsFactory.DevParam = new tagDevParam();
                }
                putbox.Text = ToolsFactory.DevParam.putPos.ToString();
                outbox.Text = ToolsFactory.DevParam.outPos.ToString();
                putdelay.Text = ToolsFactory.DevParam.putDelaytm.ToString();
                outdelay.Text = ToolsFactory.DevParam.outDelaytm.ToString();
                picount.Text = ToolsFactory.DevParam.shotCount.ToString();
                sdspeed.Text = ToolsFactory.DevParam.manualSpeed.ToString();
                zdspeed.Text = ToolsFactory.DevParam.autoSpeed.ToString();


                picture1.Text = ToolsFactory.DevParam.shotPos[0].ToString();
                picture2.Text = ToolsFactory.DevParam.shotPos[1].ToString();
                picture3.Text = ToolsFactory.DevParam.shotPos[2].ToString();
                picture4.Text = ToolsFactory.DevParam.shotPos[3].ToString();
                picture5.Text = ToolsFactory.DevParam.shotPos[4].ToString();


                if (null != hReadDataThread)
                    hReceiveDataEvent.Reset();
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
                //UserSetting.Instance.IoRs232Param.Use = true;

                UserSetting.Instance.IoRs232Param.ComName = Portnamebox.Text;
                UserSetting.Instance.IoRs232Param.BaudRate = drpBaudRate.Text;

                UserSetting.Instance.IoRs232Param.Parity = drpParity.SelectedIndex.ToString();
                UserSetting.Instance.IoRs232Param.DataBits = drpDataBits.Text;
                UserSetting.Instance.IoRs232Param.StopBits = drpStopBits.Text;

                //ToolsFactory.Rs232Param.ComName = "COM6";
                //ToolsFactory.Rs232Param.BaudRate = "115200";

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

        private void recedstsj()
        {
            int nCount = 2;
            int[] pValue = new int[1];//缓冲区
            int nNetId = 0;

            int nRet = H3u_Read_Soft_Elem_Int32(SoftElemType.REGI_H3U_DW, nStartAddr, nCount, pValue, nNetId);

            int fValue = pValue[0];
            //txtb_int32.Text = fValue.ToString();

            //string text = "%01#RD" + this.sjsendOut + "**\r";
            //this.serialPort1.Write(text);//"%01#RDD0120201202**\r"
            Thread.Sleep(200);           //"%01#RDD0120201202**\r"
            if (nRet > -1)
            {
                string text2 = "";

                try
                {
                    this.receivedIn = fValue;
                    if (1220 == signNum)
                    {
                        if (2 == receivedIn)
                        {
                            //int num = 0;
                            //this.sendOut = num.ToString("X");
                            //this.adres = "D0120001200";
                            //this.sendstsj("D0100001000", num.ToString("X"));

                            if (null != ModbusTcpEvent)
                            {
                                hReceiveDataEvent.Reset();//停止监听
                                ModbusTcpEvent(this, new ModbusEventArgs(receivedIn, 1220));
                            }
                            Util.Notify("收到PLC触发信号");
                        }
                    }
                    else if (100002 == signNum)
                    {
                        hReceiveDataEvent.Set();//
                        Util.Notify("1202 write-" + receivedIn.ToString() + "success");
                    }
                    else
                    {
                        this.dateVtion();
                    }



                    //text2 = this.serialPort1.ReadExisting();
                    //if ((null != text2) && (13 == text2.Length))//"%01$RD010017\r"
                    //{
                    //    string str = text2.Substring(6, 2);
                    //    string str2 = text2.Substring(8, 2);
                    //    string value = str2 + str;
                    //    this.receivedIn = Convert.ToInt32(value, 16);
                    //    this.serialPort1.DiscardInBuffer();
                    //    if (1200 == signNum)
                    //    {
                    //        if (0 != receivedIn)
                    //        {
                    //            int num = 0;
                    //            this.sendOut = num.ToString("X");
                    //            this.adres = "D0120001200";
                    //            this.sendstsj("D0120001200", num.ToString("X"));

                    //            if (null != ModbusTcpEvent)
                    //            {
                    //                hReceiveDataEvent.Reset();//停止监听
                    //                ModbusTcpEvent(this, new ModbusEventArgs(receivedIn, 1200));
                    //            }
                    //        }
                    //    }
                    //    else if(1202 == signNum)
                    //    {
                    //        hReceiveDataEvent.Set();//
                    //        Util.Notify("1202 write-" + receivedIn.ToString() +"success");
                    //    }
                    //    else
                    //    {
                    //        this.dateVtion();
                    //    }
                    //}
                    //else
                    //{

                    //    //Util.Notify("recv:" + text2, true);

                    //}


                }
                catch (Exception e)
                {

                    Util.Notify(text2 + e.Message,true);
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


        private void sendstsj(string addr,string sendmsg)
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
            if (addr == "D0120201202") Util.Notify(text2);
        }

        private void dateVtion()
        {
            switch (this.signNum)
            {
                case 1:
                    this.xvalue.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 2:
                    this.putbox.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 3:
                    this.outbox.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 4:
                    this.picture1.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 5:
                    this.picture2.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 6:
                    this.picture3.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 7:
                    this.picture4.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 8:
                    this.picture5.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 9:
                    this.sdspeed.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 10:
                    this.zdspeed.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 11:
                    this.putdelay.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 12:
                    this.outdelay.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 13:
                    this.picount.Text = this.receivedIn.ToString();
                    this.signNum = 0;
                    break;
                case 14:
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
            for (int i = 1; i < 5; i++)
            {
                this.serialPort1.DiscardInBuffer();
                switch (i)
                {
                    case 1:
                        this.sjsendOut = "D0249002490";
                        this.signNum = 11;
                        break;
                    case 2:
                        this.sjsendOut = "D0249102491";
                        this.signNum = 12;
                        break;
                    case 3:
                        this.sjsendOut = "D0249202492";
                        this.signNum = 13;
                        break;
                    case 4:
                        this.sjsendOut = "D0008000080";
                        this.signNum = 14;
                        break;
                }
                this.recedstsj();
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
                ToolsFactory.DevParam.putPos = int.Parse(putbox.Text);
                ToolsFactory.DevParam.outPos = int.Parse(outbox.Text);
                ToolsFactory.DevParam.shotPos[0] = int.Parse(picture1.Text);
                ToolsFactory.DevParam.shotPos[1] = int.Parse(picture2.Text);
                ToolsFactory.DevParam.shotPos[2] = int.Parse(picture3.Text);
                ToolsFactory.DevParam.shotPos[3] = int.Parse(picture4.Text);
                ToolsFactory.DevParam.shotPos[4] = int.Parse(picture5.Text);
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
                            this.sendOut = ToolsFactory.DevParam.putPos.ToString("X");
                            this.adres = "D0240002401";
                            this.sendsj();
                            break;
                        case 2:
                            this.sendOut = ToolsFactory.DevParam.outPos.ToString("X");
                            this.adres = "D0240202403";
                            this.sendsj();
                            break;
                        case 3:
                            this.sendOut = ToolsFactory.DevParam.shotPos[0].ToString("X");
                            this.adres = "D0240402405";
                            this.sendsj();
                            break;
                        case 4:
                            this.sendOut = ToolsFactory.DevParam.shotPos[1].ToString("X");
                            this.adres = "D0240602407";
                            this.sendsj();
                            break;
                        case 5:
                            this.sendOut = ToolsFactory.DevParam.shotPos[2].ToString("X");
                            this.adres = "D0240802409";
                            this.sendsj();
                            break;
                        case 6:
                            this.sendOut = ToolsFactory.DevParam.shotPos[3].ToString("X");
                            this.adres = "D0241002411";
                            this.sendsj();
                            break;
                        case 7:
                            this.sendOut = ToolsFactory.DevParam.shotPos[4].ToString("X");
                            this.adres = "D0241202413";
                            this.sendsj();
                            break;
                        case 8:
                            this.sendOut = ToolsFactory.DevParam.manualSpeed.ToString("X");
                            this.adres = "D0241402415";
                            this.sendsj();
                            break;
                        case 9:
                            this.sendOut = ToolsFactory.DevParam.autoSpeed.ToString("X");
                            this.adres = "D0241602417";
                            this.sendsj();
                            break;
                        case 10:
                            this.sendOut = ToolsFactory.DevParam.putDelaytm.ToString("X");
                            this.adres = "D0249002490";
                            //this.sendstsj();
                            break;
                        case 11:
                            this.sendOut = ToolsFactory.DevParam.outDelaytm.ToString("X");
                            this.adres = "D0249102491";
                            //this.sendstsj();
                            break;
                        case 12:
                            this.sendOut = ToolsFactory.DevParam.shotCount.ToString("X");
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
            this.sendOut = num.ToString("X");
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
            this.sjsendOut = "D0010000101";
            this.signNum = 1;
            this.sendzt();
        }

        private void rightbtn_MouseDown(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00511";
            this.rightbtn.BackColor = Color.CadetBlue;
            this.sendzt();
        }

        private void rightbtn_MouseUp(object sender, MouseEventArgs e)
        {
            this.sendOut = "R00510";
            this.rightbtn.BackColor = SystemColors.Control;
            this.sjsendOut = "D0010000101";
            this.signNum = 1;
            this.sendzt();
        }

        private void putbtn_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00521";
            this.sendmvzt();
            Thread.Sleep(50);
            this.sendOut = "R00520";
            this.sendmvzt();
        }


        private void outbtn_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00531";
            this.sendmvzt();
            Thread.Sleep(50);
            this.sendOut = "R00530";
            this.sendmvzt();
        }

        private void picbtn1_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00541";
            this.sendmvzt();
            Thread.Sleep(50);
            this.sendOut = "R00540";
            this.sendmvzt();
        }

        private void picbtn2_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00551";
            this.sendmvzt();
            Thread.Sleep(50);
            this.sendOut = "R00550";
            this.sendmvzt();
        }

        private void picbtn3_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00561";
            this.sendmvzt();
            Thread.Sleep(50);
            this.sendOut = "R00560";
            this.sendmvzt();
        }

        private void picbtn4_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00571";
            this.sendmvzt();
            Thread.Sleep(50);
            this.sendOut = "R00570";
            this.sendmvzt();
        }

        private void picbtn5_Click(object sender, EventArgs e)
        {
            this.sendOut = "R00581";
            this.sendmvzt();
            Thread.Sleep(50);
            this.sendOut = "R00580";
            this.sendmvzt();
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

    }
}
