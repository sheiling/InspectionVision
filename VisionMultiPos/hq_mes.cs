using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using Newtonsoft;//处理从mes获取的json字符串
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Threading;
using Yoga.Common;

//using System.Windows.
namespace Yoga
{
    public class hq_mes
    {
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int MESBackFunc(StringBuilder data);
        /// <summary>
        /// mes函数执行成功
        /// </summary>
        public const int MesBackOK = 0;
        /// <summary>
        /// MES的句柄
        /// </summary>
        //public static IntPtr hMes = 0;
        public static IntPtr hMes = IntPtr.Zero;

        private const string DLLPATH = "HQMES.dll";
        [DllImport(DLLPATH)]
        public static extern int MesInit(MESBackFunc func, ref IntPtr hMes, StringBuilder sInfo, ref int InfoLen);
        [DllImport(DLLPATH)]
        public static extern int MesStart(IntPtr hMes, string SN, string ActionName, string Tools, StringBuilder sInfo, ref int InfoLen);
        [DllImport(DLLPATH)]
        public static extern int MesStart2(IntPtr hMes, string SN, string SNType, string ActionName, string Tools, StringBuilder sInfo, ref int InfoLen);
        [DllImport(DLLPATH)]
        public static extern int MesEnd(IntPtr hMes, string SN, string ActionName, string Tools, string ErrorCode, StringBuilder sInfo, ref int InfoLen);
        [DllImport(DLLPATH)]
        public static extern int MesEnd2(IntPtr hMes, string SN, string SNType, string ActionName, string Tools, string ErrorCode, string AllData, StringBuilder sInfo, ref int InfoLen);
        [DllImport(DLLPATH)]
        private static extern int MesSaveAndGetExtraInfo(IntPtr hMes, string G_TYPE, string G_POSITION, string G_KEY, string G_VALUE, string G_EXTINFO, StringBuilder sInfo, ref int InfoLen);
        [DllImport(DLLPATH)]
        public static extern int MesUnInit(IntPtr hMes);
        [DllImport(DLLPATH)]
        public static extern int MesStart3(IntPtr hMes, string SN, string SNType, string ActionName, string Tools, string Extinfo, StringBuilder sInfo, ref int InfoLen);

        //public static extern int MesStart3(IntPtr hMes, string SN, string SNType, string ActionName, string Tools, string Extinfo, StringBuilder sInfo, ref int InfoLen);


        /// <summary>
        /// 回调函数
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static int WriteLogFile(StringBuilder data)
        {
            //MessageBox.Show(data.ToString());
            //Util.writelogsss("WriteLogFile:" + data.ToString());
            return 0;
        }
        //static IntPtr hMes = 0;


        public void writelog(Object s)
        {
            try
            {
                string way = "D";
                StreamWriter fs;
                fs = new StreamWriter(way + @":\数据\" + DateTime.Now.ToString("yyyy-MM-dd") + ".log", true);
                fs.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + " =(mes)== " + s);
                fs.Flush();
                fs.Close();
            }
            catch { }

        }
        private static MESBackFunc tempFunc;// 必须要加一个变量，这样不会被回收
        public string init()
        {
            string ss = "";
            try
            {

                int len = 102400;
                StringBuilder strdata = new StringBuilder(len);
                if (hMes == IntPtr.Zero)
                {
                    tempFunc = WriteLogFile;  // 必须要加一个变量，这样不会被回收 这个回调函数赋值只能放在这个位置，防止当多次点击init之后可能会出现回调函数被回收的现象
                    if (0 == MesInit(tempFunc, ref hMes, strdata, ref len))
                    {
                        JObject jt = (JObject)JsonConvert.DeserializeObject(strdata.ToString());
                        string version = "";
                        version = jt.GetValue("H_MSG") == null ? "" : jt.GetValue("H_MSG").ToString();//获取meshelepr的版本
                        //MessageBox.Show("初始化链接MES 成功 ！MEShelper版本：" + version);//strdata会返回一个meshelper的版本号表示初始化成功
                        ss = "ok_初始化链接MES 成功 ！";

                    }
                    else
                    {
                        hMes = IntPtr.Zero;
                        //MessageBox.Show("初始化链接MES 失败 ！");
                        ss = "ngngng_初始化链接MES 失败,请确认MESHelper服务是否启动成功！ ！";

                    }
                    ;
                }
                else
                {
                    MessageBox.Show("请勿重复初始化MES链接！");
                }








                //int len = 102400;
                //StringBuilder strdata = new StringBuilder(len);
                //tempFunc = WriteLogFile;  // 必须要加一个变量，这样不会被回收 这个回调函数赋值只能放在这个位置，防止当多次点击init之后可能会出现回调函数被回收的现象
                //if (hMes == 0)
                //{
                //    if (0 == MesInit(tempFunc, ref hMes, strdata, ref len))
                //    {
                //        GC.KeepAlive(tempFunc);
                //        //MessageBox.Show("初始化链接MES 成功 ！");
                //        //writelog("初始化链接MES 成功 ！");
                //        ss = "ok_初始化链接MES 成功 ！";
                //        mes_run[mes_num] = "ok_初始化链接MES 成功 ！";
                //        mes_num += 1;
                //    }
                //    else
                //    {
                //        ss = "ngngng_初始化链接MES 失败,请确认MESHelper服务是否启动成功！ ！";
                //        mes_run[mes_num] = "ngngng_初始化链接MES 失败,请确认MESHelper服务是否启动成功！ ！";
                //        mes_num += 1;
                //        hMes = 0;
                //        //MessageBox.Show("初始化链接MES 失败,请确认MESHelper服务是否启动成功！");
                //        //writelog("初始化链接MES 失败,请确认MESHelper服务是否启动成功！");
                //    }
                //    ;
                //}
                //else
                //{
                //    ss = "ngngng_请勿重复初始化MES链接！";
                //    mes_run[mes_num] = "ngngng_请勿重复初始化MES链接！";
                //    mes_num += 1;
                //    //MessageBox.Show("请勿重复初始化MES链接！");
                //    //writelog("请勿重复初始化MES链接！");
                //}
                return ss;

            }


            catch (System.Exception ex)
            {
                return ex.ToString();
            }
        }

        public string uninit()
        {
            string ss = "";

            writelog("MesUnInit(hMes)");
            if (0 == MesUnInit(hMes))
            {
                //MessageBox.Show("释放MES链接 成功！");
                ss = "ok_释放MES链接成功";
                mes_run[mes_num] = "ok_释放MES链接成功";
                mes_num += 1;
                //writelog(ss);
            }
            else
            {
                //MessageBox.Show("释放MES链接  失败！");
                ss = "ngngng_释放MES链接失败！";
                mes_run[mes_num] = "ngngng_释放MES链接失败！";
                mes_num += 1;
                //writelog(ss);
            }

            return ss;
        }

        public string template;
        /// <summary>
        /// 使用普通过站
        /// </summary>
        /// <param name="SN"></param>
        /// <param name="ActionName"></param>
        /// <param name="toolName"></param>
        /// <returns></returns>
        public string guozhan(string SN, string ActionName, string toolName)
        {
            template = "";
            ss = "";
            try
            {
                //init();
                if (hMes != IntPtr.Zero)
                {
                    int len = 102400;
                    StringBuilder strdata = new StringBuilder(len);
                    try
                    {

                        //writelog("MesStart(hMes, SN, ActionName, toolName, strdata, ref len) ");
                        writelog("MesStart:"+"SN:"+ SN+ "   ActionName:" + ActionName+ "   toolName:"+ toolName);

                        if (0 == MesStart(hMes, SN, ActionName, toolName.Trim(), strdata, ref len))
                        {
                            writelog("链接MES 成功 ！/r/n" + strdata.ToString());
                            mes_run[mes_num] = "ok_链接MES 成功 ！/r/n" + strdata.ToString();
                            mes_num += 1;
                            //MessageBox.Show("链接MES 成功 ！/r/n" + strdata.ToString());
                            //解析Json，仅作参考
                            //ResDataEntity resData = new ResDataEntity();
                            //resData = Json.ToObject<ResDataEntity>(strdata.ToString());

                            //string strNeedLoad = resData.NeedLoad;
                            //string strSettingName = GetDicValue(resData.DATA, "SettingName");//读取数据
                            //writelog("strNeedLoad: " + strNeedLoad);
                            //writelog("strSettingName: " + strSettingName);
                            ss += strdata.ToString();
                            //template = GetDicValue(resData.DATA, "LogoTemplate");
                            strdata = new StringBuilder(len);
                            writelog("MesEnd(hMes, SN, ActionName, toolName, 0, strdata, ref len)");
                            if (0 == MesEnd(hMes, SN, ActionName, toolName, "0", strdata, ref len))
                            {
                                ss += strdata.ToString() + "—过站成功";
                                //MessageBox.Show("保存数据到MES 成功 ！/r/n" + strdata.ToString());
                                writelog(ss + "ok" + "—过站成功");
                                mes_run[mes_num] = "ok_" + strdata.ToString() + "—过站成功";
                                mes_num += 1;
                                //Json解析参考MesStart
                            }
                            else
                            {
                                mes_run[mes_num] = "ngngng_" + strdata.ToString();
                                mes_num += 1;
                                ss += "ngngng_" + strdata.ToString();
                                //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
                                //Json解析参考MesStart
                                writelog(ss);
                            }
                        }
                        else
                        {
                            //MessageBox.Show("链接MES 失败 ！/r/n" + strdata.ToString());
                            //解析Json，仅作参考
                            //Dictionary<string, Object> resData = new Dictionary<string, object>();
                            //resData = Json.ToObject<Dictionary<string, Object>>(strdata.ToString());
                            //string strMsg = GetDicValue(resData, "H_MSG");//读取数据
                            //writelog("resData: " + resData);
                            //writelog("strMsg: " + strMsg);
                            ss += "ngngng_" + strdata.ToString();
                            mes_run[mes_num] = "ngngng_" + strdata.ToString();
                            mes_num += 1;
                            writelog("ngngng_" + strdata.ToString());
                        }
                    }
                    catch (System.Exception ex)
                    {
                        ss += "ngngng_" + strdata.ToString();
                        writelog("ngngng_" + ex.ToString());
                        return "ngngng_" + ex.ToString();
                    }

                }
                else
                {
                    ss += "ngngng_" + "请初始化MES链接";
                    //MessageBox.Show("请初始化MES链接！");
                    writelog("ngngng_" + "请初始化MES链接 ");
                    mes_run[mes_num] = "ngngng_请初始化MES链接";
                    mes_num += 1;
                }


                //if (hMes != 0)
                //{
                //    writelog("MesUnInit(hMes)");
                //    if (0 == MesUnInit(hMes))
                //    {
                //        hMes = 0;
                //        mes_run[mes_num] = "ok_释放MES链接 成功";
                //        mes_num += 1;
                //        //MessageBox.Show("释放MES链接 成功！");
                //        //ss = "释放MES链接成功！_ok";
                //        //writelog(ss);
                //    }
                //    else
                //    {
                //        mes_run[mes_num] = "ngngng_释放MES链接 失败";
                //        mes_num += 1;
                //        //MessageBox.Show("释放MES链接  失败！");
                //        //ss = "释放MES链接失败！";
                //        //writelog(ss);
                //    }
                //}
                //else
                //{
                //    mes_run[mes_num] = "ngngng_请初始化MES链接";
                //    mes_num += 1;
                //    //MessageBox.Show("请初始化MES链接！");
                //    //ss = "请初始化MES链接！";
                //    //writelog(ss);
                //}
                return ss;

            }

            catch (System.Exception ex)
            {
                writelog(ex.ToString());
                return "ngngng_" + ex.ToString();
            }
        }
        public string err_code_out = "";
        public string MEID = "";
        public string IMEI1 = "";
        public string IMEI2 = "";
        public string CSN = "";
        public string MAC = "";
        public string EAN = "";

        public string BtAddr = "";
        public string WifiAddr = "";

        public string NetScramble = "";
        public string guozhan1(string SN, string ActionName, string toolName, bool theree)//string SN, string ActionName, string toolName
        {
            int len12 = 102400;
            //int len12 = 819200;

            StringBuilder strdata = new StringBuilder(len12);
            string ErrorCode = "0";//需要填入这个方法参数
            string ErrorDes = "";
            string AllData = "";
            string extinfo = "";
            string SNType = "1";//表示流程检查的输入数据类型：1 SN  2 IMEI  3 CSN  4 蓝牙 5 WiFi  6 入网证
            if (hMes != IntPtr.Zero)
            {
                //string SN = "GG230609000001";
                //string ActionName = "ExteriorCheck";
                //string toolName = "123";
                Thread.Sleep(300);
                //MesStart3(hMes, SN, SNType, ActionName, toolName, extinfo, strdata, ref len12);
                if (0 == MesStart3(hMes, SN, SNType, ActionName, toolName, extinfo, strdata, ref len12))
                {
                    writelog("链接MES 成功 ！/r/n" + strdata.ToString());
                    //mes_run[mes_num] = "ok_链接MES 成功 ！/r/n" + strdata.ToString();
                    //mes_num += 1;
                    //ss += strdata.ToString();
                    //string re = strdata.ToString();
                    //JObject jo = (JObject)JsonConvert.DeserializeObject(strdata.ToString());
                    if(!theree)
                    {
                        return "NG链接MES 成功_" + strdata.ToString();

                    }
                    //string data = jo.GetValue("DATA") == null ? "" : jo.GetValue("DATA").ToString();
                    //JObject jo2 = (JObject)JsonConvert.DeserializeObject(data);
                    strdata = new StringBuilder(len12);

                    mes_num += 1;
                    writelog("MesEnd2(" + hMes.ToString() + "," + SN + ", 1," + ActionName + "," + toolName + "," + ErrorCode + " , ," + strdata.ToString() + ",ref len)");
                    mes_run[mes_num] = "MesEnd2(" + hMes + "," + SN + ", 1," + ActionName + "," + toolName + "," + ErrorCode + " , ," + strdata.ToString() + ",ref len)";
                    mes_num += 1;
                    if (0 == MesEnd2(hMes, SN, "1", ActionName, toolName, ErrorCode/*G_CODE*/, "", strdata /*G_DESC*/, ref len12))
                    {
                        //ss += strdata.ToString() + "过站成功";
                        ss = strdata.ToString() + "过站成功";

                        writelog(ss + "ok");
                        writelog(ss + "过站成功");
                        mes_run[mes_num] = "ok_" + strdata.ToString();
                        mes_num += 1;

                        return "ok_" + ss;


                    }
                    else
                    {
                        writelog("保存数据到MES  失败 ！/r/n" + ss);
                        return "ngngng_" + ss;
                    }
                }
                else
                {
                    writelog("ngngng_链接MES 失败:"+ strdata.ToString());
                    return "ngngng_链接MES 失败:" + strdata.ToString();
                }
            }
            else
            {
                writelog("ngngng_初始化链接MES 失败,请确认MESHelper服务是否启动成功！ ！ ");
                return "ngngng_初始化链接MES 失败,请确认MESHelper服务是否启动成功！ ！ "+ss;
            }


        }
        public string guozhan_CheckIMEI(string SN, string ActionName, string toolName, List<string> bar, List<string> bar_type, string err_string, Boolean found_ng)
        {
            MEID = "";
            IMEI1 = "";
            IMEI2 = "";
            CSN = "";
            MAC = "";
            EAN = "";

            BtAddr = "";
            WifiAddr = "";

            NetScramble = "";
            //try
            //{
            //    JObject jo = (JObject)JsonConvert.DeserializeObject(ssss );

            //    string data = jo.GetValue("DATA") == null ? "" : jo.GetValue("DATA").ToString();
            //    JObject jo2 = (JObject)JsonConvert.DeserializeObject(data);

            //    MEID = jo2.GetValue("MEID") == null ? "" : jo2.GetValue("MEID").ToString();

            //    IMEI1 = jo2.GetValue("IMEI1") == null ? "" : jo2.GetValue("IMEI1").ToString();
            //    IMEI2 = jo2.GetValue("IMEI2") == null ? "" : jo2.GetValue("IMEI2").ToString();
            //    CSN = jo2.GetValue("CSN") == null ? "" : jo2.GetValue("CSN").ToString();
            //    MAC = jo2.GetValue("MAC") == null ? "" : jo2.GetValue("MAC").ToString();
            //    EAN = jo2.GetValue("EAN") == null ? "" : jo2.GetValue("EAN").ToString();
            //    NetScramble = jo2.GetValue("NetScramble") == null ? "" : jo2.GetValue("NetScramble").ToString();

            //    writelog("MEID:" + MEID);
            //    writelog("IMEI1:" + IMEI1);
            //    writelog("IMEI2:" + IMEI2);
            //    writelog("CSN:" + CSN);
            //    writelog("MAC:" + MAC);
            //    writelog("EAN:" + EAN);
            //    writelog("NetScramble:" + NetScramble);
            //}
            //catch
            //{ writelog("转换失败"); }
            template = "";
            err_code_out = "";
            ss = "";
            try
            {
                //init();
                if (hMes != IntPtr.Zero)
                {
                    int len = 102400;
                    StringBuilder strdata = new StringBuilder(len);
                    try
                    {
                        writelog("MesStart(hMes, SN, ActionName, toolName, strdata, ref len) ");
                        if (0 == MesStart(hMes, SN, ActionName, toolName, strdata, ref len))
                        {
                            writelog("链接MES 成功 ！/r/n" + strdata.ToString());
                            mes_run[mes_num] = "ok_链接MES 成功 ！/r/n" + strdata.ToString();
                            mes_num += 1;
                            ss += strdata.ToString();
                            string re = strdata.ToString();
                            JObject jo = (JObject)JsonConvert.DeserializeObject(strdata.ToString());

                            string data = jo.GetValue("DATA") == null ? "" : jo.GetValue("DATA").ToString();
                            JObject jo2 = (JObject)JsonConvert.DeserializeObject(data);
                            try
                            {


                                MEID = jo2.GetValue("MEID") == null ? "" : jo2.GetValue("MEID").ToString();

                                IMEI1 = jo2.GetValue("IMEI1") == null ? "" : jo2.GetValue("IMEI1").ToString();
                                IMEI2 = jo2.GetValue("IMEI2") == null ? "" : jo2.GetValue("IMEI2").ToString();
                                CSN = jo2.GetValue("CSN") == null ? "" : jo2.GetValue("CSN").ToString();
                                MAC = jo2.GetValue("MAC") == null ? "" : jo2.GetValue("MAC").ToString();
                                EAN = jo2.GetValue("EAN") == null ? "" : jo2.GetValue("EAN").ToString();
                                BtAddr = jo2.GetValue("BtAddr") == null ? "" : jo2.GetValue("BtAddr").ToString();
                                WifiAddr = jo2.GetValue("WifiAddr") == null ? "" : jo2.GetValue("WifiAddr").ToString();

                                NetScramble = jo2.GetValue("NetScramble") == null ? "" : jo2.GetValue("NetScramble").ToString();

                                writelog("MEID:" + MEID);
                                writelog("IMEI1:" + IMEI1);
                                writelog("IMEI2:" + IMEI2);
                                writelog("CSN:" + CSN);
                                writelog("MAC:" + MAC);
                                writelog("EAN:" + EAN);
                                writelog("BtAddr:" + BtAddr);
                                writelog("WifiAddr:" + WifiAddr);


                                writelog("NetScramble:" + NetScramble);
                            }
                            catch
                            { writelog("转换失败"); }
                            int kkk = bar.Count;
                            writelog("收到核对条码个数：" + kkk);
                            mes_run[mes_num] = "ok_收到核对条码个数：" + kkk;
                            mes_num += 1;
                            bool found_mes_num = false;
                            bool found_mes_hun = false;
                            string mes_ng = "";
                            //if (kkk == 0)
                            //{
                            //    found_mes_num = true;
                            //}
                            if (re == null)
                                re = "";
                            for (int i = 0; i < kkk; i++)
                            {
                                if (re.Contains(bar[i]))
                                {

                                    if (re.Contains(bar_type[i]))
                                    {
                                        string thevalue = jo2.GetValue(bar_type[i]) == null ? "" : jo2.GetValue(bar_type[i]).ToString();

                                        if (thevalue == bar[i])
                                        {
                                            writelog("码" + (i + 1) + " = " + bar[i] + "：OK");
                                            mes_run[mes_num] = "ok_条码" + (i + 1) + " = " + bar[i] + "：OK";
                                            mes_num += 1;
                                        }
                                        else
                                        {
                                            writelog("码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  后台配置 = " + thevalue);
                                            mes_run[mes_num] = "条码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  后台配置 = " + thevalue;
                                            mes_num += 1;
                                            err_code_out += ", " + bar_type[i] + " 码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  后台配置 = " + thevalue;
                                            found_ng = true;

                                        }
                                    }
                                    else
                                    {
                                        writelog("码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  类型错误 = ");
                                        mes_run[mes_num] = "条码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  类型错误 = ";
                                        mes_num += 1;
                                        err_code_out += ", " + bar_type[i] + " 码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  类型错误 = ";
                                        found_ng = true;
                                    }

                                    //writelog("码" + (i + 1) + " = " + bar[i] + "：OK");
                                    //mes_run[mes_num] = "ok_条码" + (i + 1) + " = " + bar[i] + "：OK";
                                    //mes_num += 1;
                                }
                                else
                                {
                                    found_mes_hun = true;
                                    writelog("码" + (i + 1) + " = " + bar[i] + "：NG");
                                    mes_run[mes_num] = "ngngng_条码" + (i + 1) + " = " + bar[i] + "：NG";
                                    mes_num += 1;
                                    mes_ng += "," + bar[i];
                                    if (err_string == "")
                                    {
                                        err_string += "码" + (i + 1) + " = " + bar[i] + "：比对失败";
                                        if (err_code_out == "")
                                        {
                                            string type = "";
                                            if (bar_type[i] == "MEID")
                                                type = MEID;
                                            if (bar_type[i] == "IMEI1")
                                                type = IMEI1;
                                            if (bar_type[i] == "IMEI2")
                                                type = IMEI2;
                                            if (bar_type[i] == "CSN")
                                                type = CSN;
                                            if (bar_type[i] == "MAC")
                                                type = MAC;
                                            if (bar_type[i] == "EAN")
                                                type = EAN;

                                            if (bar_type[i] == "BtAddr")
                                                type = BtAddr;
                                            if (bar_type[i] == "WifiAddr")
                                                type = WifiAddr;

                                            if (bar_type[i] == "NetScramble")
                                                type = NetScramble;


                                            err_code_out = bar_type[i] + " 码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  后台配置 = " + type;
                                        }
                                        else
                                        {
                                            string type = "";
                                            if (bar_type[i] == "MEID")
                                                type = MEID;
                                            if (bar_type[i] == "IMEI1")
                                                type = IMEI1;
                                            if (bar_type[i] == "IMEI2")
                                                type = IMEI2;
                                            if (bar_type[i] == "CSN")
                                                type = CSN;
                                            if (bar_type[i] == "MAC")
                                                type = MAC;
                                            if (bar_type[i] == "EAN")
                                                type = EAN;

                                            if (bar_type[i] == "BtAddr")
                                                type = BtAddr;
                                            if (bar_type[i] == "WifiAddr")
                                                type = WifiAddr;

                                            if (bar_type[i] == "NetScramble")
                                                type = NetScramble;

                                            err_code_out += ", " + bar_type[i] + " 码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  后台配置 = " + type;
                                        }
                                    }
                                    else
                                    {
                                        string type = "";
                                        if (bar_type[i] == "MEID")
                                            type = MEID;
                                        if (bar_type[i] == "IMEI1")
                                            type = IMEI1;
                                        if (bar_type[i] == "IMEI2")
                                            type = IMEI2;
                                        if (bar_type[i] == "CSN")
                                            type = CSN;
                                        if (bar_type[i] == "MAC")
                                            type = MAC;
                                        if (bar_type[i] == "EAN")
                                            type = EAN;
                                        if (bar_type[i] == "BtAddr")
                                            type = BtAddr;
                                        if (bar_type[i] == "WifiAddr")
                                            type = WifiAddr;


                                        if (bar_type[i] == "NetScramble")
                                            type = NetScramble;

                                        err_code_out += ", " + bar_type[i] + " 码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  后台配置 = " + type;
                                        if (err_code_out == "")
                                        {


                                            err_code_out = bar_type[i] + " 码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  后台配置 = " + type;
                                        }
                                        else
                                        {
                                            err_code_out += ", " + bar_type[i] + " 码" + (i + 1) + " = " + bar[i] + "：比对失败" + "  后台配置 = " + type;
                                        }
                                    }
                                    writelog(err_code_out);
                                }
                            }

                            if (found_mes_num == false)
                            {


                                string ErrorCode = "";
                                if (found_ng == true)
                                {
                                    ErrorCode = "FAIL";
                                }
                                if (found_mes_hun == true)
                                {
                                    ErrorCode = "accordancefail";
                                }

                                strdata = new StringBuilder(len);
                                strdata.Append(err_string);
                                writelog("写入MesEnd2=" + err_string);
                                mes_run[mes_num] = "写入MesEnd2=" + err_string;
                                mes_num += 1;
                                writelog("MesEnd2(" + hMes + "," + SN + ", 1," + ActionName + "," + toolName + "," + ErrorCode + " , ," + strdata.ToString() + ",ref len)");
                                mes_run[mes_num] = "MesEnd2(" + hMes + "," + SN + ", 1," + ActionName + "," + toolName + "," + ErrorCode + " , ," + strdata.ToString() + ",ref len)";
                                mes_num += 1;
                                Application.DoEvents();
                                Thread.Sleep(200);
                                Application.DoEvents();
                                if (0 == MesEnd2(hMes, SN, "1", ActionName, toolName, ErrorCode/*G_CODE*/, "", strdata /*G_DESC*/, ref len))
                                {
                                    if (found_mes_hun == false)
                                    {
                                        if (found_ng == false)
                                        {
                                            ss += strdata.ToString() + "过站成功";

                                            writelog(ss + "ok");
                                            writelog(ss + "过站成功");
                                            mes_run[mes_num] = "ok_" + strdata.ToString();
                                            mes_num += 1;
                                        }
                                        else
                                        {
                                            ss += strdata.ToString() + "_NG写入成功";

                                            writelog(ss + "_ng");
                                            writelog(ss + "NG写入成功");
                                            mes_run[mes_num] = "ngngng_NG写入成功_" + strdata.ToString();
                                            mes_num += 1;
                                        }

                                    }
                                    else
                                    {
                                        ss += strdata.ToString() + "_NG写入成功";

                                        writelog(ss + "_ng");
                                        writelog(ss + "NG写入成功");
                                        mes_run[mes_num] = "ngngng_NG写入成功_" + strdata.ToString();
                                        mes_num += 1;
                                    }
                                }
                                else
                                {
                                    mes_run[mes_num] = "ngngng_" + strdata.ToString();
                                    mes_num += 1;
                                    ss += strdata.ToString();
                                    //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
                                    //Json解析参考MesStart
                                    writelog(ss);
                                }
                            }
                            else
                            {
                                ss = "核对条码为0，或者有条码混料，或者扰码混料" + ss;
                                mes_run[mes_num] = "ngngng_核对条码为0，或者有条码混料，或者扰码混料";
                                mes_num += 1;
                            }

                        }
                        else
                        {
                            //MessageBox.Show("链接MES 失败 ！/r/n" + strdata.ToString());
                            //解析Json，仅作参考
                            //Dictionary<string, Object> resData = new Dictionary<string, object>();
                            //resData = Json.ToObject<Dictionary<string, Object>>(strdata.ToString());
                            //string strMsg = GetDicValue(resData, "H_MSG");//读取数据
                            //writelog("resData: " + resData);
                            writelog("strMsg: " + strdata.ToString());
                            ss += strdata.ToString();

                        }
                    }
                    catch (System.Exception ex)
                    {
                        writelog(ex.ToString());
                        return ex.ToString();
                    }

                }
                else
                {
                    //MessageBox.Show("请初始化MES链接！");
                    writelog("请初始化MES链接: ");
                    mes_run[mes_num] = "ngngng_请初始化MES链接";
                    mes_num += 1;
                }


                //if (hMes != 0)
                //{
                //    writelog("MesUnInit(hMes)");
                //    if (0 == MesUnInit(hMes))
                //    {
                //        hMes = 0;
                //        mes_run[mes_num] = "ok_释放MES链接 成功";
                //        mes_num += 1;
                //        //MessageBox.Show("释放MES链接 成功！");
                //        //ss = "释放MES链接成功！_ok";
                //        //writelog(ss);
                //    }
                //    else
                //    {
                //        //MessageBox.Show("释放MES链接  失败！");
                //        //ss = "释放MES链接失败！";
                //        //writelog(ss);
                //        mes_run[mes_num] = "ngngng_释放MES链接  失败";
                //        mes_num += 1;
                //    }
                //}
                //else
                //{
                //    mes_run[mes_num] = "ngngng_请初始化MES链接";
                //    mes_num += 1;
                //    //MessageBox.Show("请初始化MES链接！");
                //    //ss = "请初始化MES链接！";
                //    //writelog(ss);
                //}
                return ss;

            }

            catch (System.Exception ex)
            {
                writelog(ex.ToString());
                return ex.ToString();
            }
        }
        public string guozhan_CheckIMEI(string SN, string ActionName, string toolName, List<string> bar, string err_string, Boolean found_ng, string pc_name)
        {
            template = "";
            ss = "";

            try
            {
                //init();
                if (hMes != IntPtr.Zero)
                {
                    int len = 102400;
                    StringBuilder strdata = new StringBuilder(len);
                    try
                    {
                        writelog("MesStart(hMes, SN, ActionName, toolName, strdata, ref len) ");
                        if (0 == MesStart(hMes, SN, ActionName, toolName, strdata, ref len))
                        {
                            writelog("链接MES 成功 ！/r/n" + strdata.ToString());
                            mes_run[mes_num] = "ok_链接MES 成功 ！/r/n" + strdata.ToString();
                            mes_num += 1;
                            ss += strdata.ToString();
                            string re = strdata.ToString();

                            int kkk = bar.Count;
                            writelog("收到核对条码个数：" + kkk);
                            mes_run[mes_num] = "ok_收到核对条码个数：" + kkk;
                            mes_num += 1;
                            bool found_mes_num = false;
                            bool found_mes_hun = false;
                            string mes_ng = "";
                            //if (kkk == 0)
                            //{
                            //    found_mes_num = true;
                            //}

                            for (int i = 0; i < kkk; i++)
                            {
                                if (re.Contains(bar[i]))
                                {
                                    writelog("码" + (i + 1) + " = " + bar[i] + "：OK");
                                    mes_run[mes_num] = "ok_条码" + (i + 1) + " = " + bar[i] + "：OK";
                                    mes_num += 1;
                                }
                                else
                                {
                                    found_mes_hun = true;
                                    writelog("码" + (i + 1) + " = " + bar[i] + "：NG");
                                    mes_run[mes_num] = "ngngng_条码" + (i + 1) + " = " + bar[i] + "：NG";
                                    mes_num += 1;
                                    mes_ng += "," + bar[i];
                                    if (err_string == "")
                                    {
                                        err_string += "码" + (i + 1) + " = " + bar[i] + "：比对失败";
                                    }
                                    else
                                    {
                                        err_string += ", " + "码" + (i + 1) + " = " + bar[i] + "：比对失败";
                                    }
                                    ss = "ngngng_条码" + (i + 1) + " = " + bar[i] + "：NG (请检查该码是否正确，如果正确请确保mes抛出该码)";
                                    return ss;
                                }
                            }

                            if (found_mes_num == false)
                            {


                                string ErrorCode = "";
                                if (found_mes_hun == true)
                                {
                                    ErrorCode = pc_name + "-" + ActionName + "-FAIL";
                                }
                                if (found_ng == true)
                                {
                                    ErrorCode = pc_name + "-" + ActionName + "-FAIL";
                                }
                                strdata = new StringBuilder(len);
                                strdata.Append(err_string);
                                writelog("写入MesEnd2=" + err_string);
                                mes_run[mes_num] = "写入MesEnd2=" + err_string;
                                mes_num += 1;
                                writelog("MesEnd2(" + hMes + "," + SN + ", 1," + ActionName + "," + toolName + "," + ErrorCode + " , ," + strdata.ToString() + ",ref len)");
                                mes_run[mes_num] = "MesEnd2(" + hMes + "," + SN + ", 1," + ActionName + "," + toolName + "," + ErrorCode + " , ," + strdata.ToString() + ",ref len)";
                                mes_num += 1;
                                if (0 == MesEnd2(hMes, SN, "1", ActionName, toolName, ErrorCode/*G_CODE*/, "", strdata /*G_DESC*/, ref len))
                                {
                                    if (found_mes_hun == false)
                                    {
                                        if (found_ng == false)
                                        {
                                            ss += strdata.ToString() + "过站成功";

                                            writelog(ss + "ok");
                                            writelog(ss + "过站成功");
                                            mes_run[mes_num] = "ok_" + strdata.ToString();
                                            mes_num += 1;
                                        }
                                        else
                                        {
                                            ss += strdata.ToString() + "_NG写入成功";

                                            writelog(ss + "_ng");
                                            writelog(ss + "NG写入成功");
                                            mes_run[mes_num] = "ngngng_NG写入成功_" + strdata.ToString();
                                            mes_num += 1;
                                        }

                                    }
                                    else
                                    {
                                        ss += strdata.ToString() + "_NG写入成功";

                                        writelog(ss + "_ng");
                                        writelog(ss + "NG写入成功");
                                        mes_run[mes_num] = "ngngng_NG写入成功_" + strdata.ToString();
                                        mes_num += 1;
                                    }
                                }
                                else
                                {
                                    mes_run[mes_num] = "ngngng_" + strdata.ToString();
                                    mes_num += 1;
                                    ss += strdata.ToString();
                                    //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
                                    //Json解析参考MesStart
                                    writelog(ss);
                                }
                            }
                            else
                            {
                                ss = "核对条码为0，或者有条码混料，或者扰码混料" + ss;
                                mes_run[mes_num] = "ngngng_核对条码为0，或者有条码混料，或者扰码混料";
                                mes_num += 1;
                            }

                        }
                        else
                        {
                            //MessageBox.Show("链接MES 失败 ！/r/n" + strdata.ToString());
                            //解析Json，仅作参考
                            //Dictionary<string, Object> resData = new Dictionary<string, object>();
                            //resData = Json.ToObject<Dictionary<string, Object>>(strdata.ToString());
                            //string strMsg = GetDicValue(resData, "H_MSG");//读取数据
                            //writelog("resData: " + resData);
                            writelog("strMsg: " + strdata.ToString());
                            ss += strdata.ToString();

                        }
                    }
                    catch (System.Exception ex)
                    {
                        writelog(ex.ToString());
                        return ex.ToString();
                    }

                }
                else
                {
                    //MessageBox.Show("请初始化MES链接！");
                    writelog("请初始化MES链接: ");
                    mes_run[mes_num] = "ngngng_请初始化MES链接";
                    mes_num += 1;
                }


                //if (hMes != 0)
                //{
                //    writelog("MesUnInit(hMes)");
                //    if (0 == MesUnInit(hMes))
                //    {
                //        hMes = 0;
                //        mes_run[mes_num] = "ok_释放MES链接 成功";
                //        mes_num += 1;
                //        //MessageBox.Show("释放MES链接 成功！");
                //        //ss = "释放MES链接成功！_ok";
                //        //writelog(ss);
                //    }
                //    else
                //    {
                //        //MessageBox.Show("释放MES链接  失败！");
                //        //ss = "释放MES链接失败！";
                //        //writelog(ss);
                //        mes_run[mes_num] = "ngngng_释放MES链接  失败";
                //        mes_num += 1;
                //    }
                //}
                //else
                //{
                //    mes_run[mes_num] = "ngngng_请初始化MES链接";
                //    mes_num += 1;
                //    //MessageBox.Show("请初始化MES链接！");
                //    //ss = "请初始化MES链接！";
                //    //writelog(ss);
                //}
                return ss;

            }

            catch (System.Exception ex)
            {
                writelog(ex.ToString());
                return ex.ToString();
            }
        }
        public string SearchMidString(string s, string s1, string s2)
        {

            try
            {

                //'获取搜索到的数目  
                int n1, n2;
                n1 = s.IndexOf(s1, 0) + s1.Length;
                // '开始位置  
                n2 = s.IndexOf(s2, n1);
                // '结束位置  
                return s.Substring(n1, n2 - n1);
                // '取搜索的条数，用结束的位置-开始的位置,并返回  
            }
            catch
            {
                return "";
            }
        }
        public string Search_leftString(string s, string s1, string s2)
        {
            try
            {
                //'获取搜索到的数目  
                int n1, n2;
                n1 = s.IndexOf(s1, 0) + s1.Length;
                // '开始位置  
                n2 = s.IndexOf(s2, n1);
                // '结束位置  
                return s.Substring(n1, n2 - n1);
                // '取搜索的条数，用结束的位置-开始的位置,并返回  
            }
            catch
            {
                return "";
            }
        }
        public string Search_rightString(string s, string s1, string s2)
        {
            try
            {
                //  '获取搜索到的数目  
                int n1, n2;
                n1 = s.IndexOf(s1, 0);
                //'开始位置  k
                n2 = s.Length;
                // '结束位置  
                return s.Substring(n1, n2 - n1);
                // '取搜索的条数，用结束的位置-开始的位置,并返回  
            }
            catch
            {
                return "";
            }
        }
        List<string> bar_bd;
        /// <summary>
        /// 关联绑定
        /// </summary>
        /// <param name="SN"></param>
        /// <param name="ActionName"></param>
        /// <param name="toolName"></param>
        /// <param name="bar"></param>
        /// <param name="bar_hd"></param>
        /// <returns></returns>
        public string guozhan_AutoLink(string SN, string ActionName, string toolName, List<string> bar, List<string> bar_hd)
        {
            template = "";
            ss = "";
            try
            {

                if (hMes != IntPtr.Zero)
                {
                    int len = 10240000;
                    StringBuilder strdata = new StringBuilder(len);
                    string strdata_str = "";
                    try
                    {
                        writelog("MesStart(hMes, SN, ActionName, toolName, strdata, ref len) ");
                        if (0 == MesStart(hMes, SN, ActionName, toolName, strdata, ref len))
                        {

                            writelog("MesStart链接MES 成功 ！/r/n" + strdata.ToString());
                            mes_run[mes_num] = "ok_MesStart链接MES 成功 ！/r/n" + strdata.ToString();
                            mes_num += 1;
                            ss += strdata.ToString();
                            //strdata =new StringBuilder( sasasa);
                            strdata_str = strdata.ToString();
                            int kkk_hd = bar_hd.Count;
                            writelog("收到核对条码个数：" + kkk_hd);
                            mes_run[mes_num] = "ok_收到核对条码个数：" + kkk_hd;
                            mes_num += 1;
                            bool found_mes_num = false;
                            bool found_mes_hun = false;
                            string mes_ng = "";
                            //if (kkk == 0)
                            //{
                            //    found_mes_num = true;
                            //}
                            bool found_mes = false;

                            for (int i = 0; i < kkk_hd; i++)
                            {
                                if (strdata_str.Contains(bar_hd[i]))
                                {
                                    writelog("码" + i + 1 + " = " + bar_hd[i] + "：OK");
                                    mes_run[mes_num] = "ok_条码" + i + 1 + " = " + bar_hd[i] + "：OK";
                                    mes_num += 1;
                                }
                                else
                                {
                                    found_mes_hun = true;
                                    found_mes = true;
                                    writelog("码" + i + 1 + " = " + bar_hd[i] + "：NG");
                                    mes_run[mes_num] = "ngngng_条码" + i + 1 + " = " + bar_hd[i] + "：NG";
                                    mes_num += 1;
                                    ss = "ngngng_条码" + (i + 1) + " = " + bar[i] + "：NG (请检查该码是否正确，如果正确请确保mes抛出该码)";
                                    return ss;
                                }
                            }

                            string re = strdata.ToString();
                            int kkk = bar.Count;
                            writelog("收到捡料条码个数：" + kkk);
                            mes_run[mes_num] = "收到捡料条码个数：" + kkk;
                            mes_num += 1;
                            if (kkk == 0)
                            {
                                found_mes = true;
                            }
                            for (int i = 0; i < kkk; i++)
                            {

                                writelog("捡料条码" + i + 1 + "：" + bar[i]);
                                mes_run[mes_num] = "捡料条码" + i + 1 + "：" + bar[i];
                                mes_num += 1;
                            }

                            JObject jo = (JObject)JsonConvert.DeserializeObject(strdata.ToString());
                            string data = jo.GetValue("DATA").ToString();
                            strdata = strdata.Replace("/r/n", "");
                            JObject jo2 = (JObject)JsonConvert.DeserializeObject(data);
                            JArray jar = JArray.Parse(jo2["CompList"].ToString());
                            List<string> list_Category_old = new List<string>();
                            List<string>[] list_BarcodeFormat_old = new List<string>[100];
                            List<int>[] list_Category_pos = new List<int>[100];
                            bar_bd = new List<string>();
                            for (var i = 0; i < jar.Count; i++)
                            {

                                list_Category_pos[i] = new List<int>();
                                list_BarcodeFormat_old[i] = new List<string>();

                                JObject j = JObject.Parse(jar[i].ToString());

                                //writelog("Category" + " = " + j["Category"].ToString());
                                //writelog("BarcodeFormat" + " = " + j["BarcodeFormat"].ToString().Replace("*", ""));
                                if (i > 0)
                                {
                                    if (list_Category_old.Contains(j["Category"].ToString()) == false)
                                    {
                                        list_Category_old.Add(j["Category"].ToString());
                                        //list_BarcodeFormat_old[list_Category_old.Count - 1].Add(j["BarcodeFormat"].ToString().Replace("*", " "));
                                        string s = j["BarcodeFormat"].ToString();
                                        list_BarcodeFormat_old[list_Category_old.Count - 1].Add(s);
                                        //string gz = j["BarcodeFormat"].ToString().Replace("*", " ").Trim();
                                        //string[] gz_list = s.Trim().Split('*');

                                        //int kk = 0;
                                        //foreach (string gz in gz_list)
                                        //{
                                        //    if (gz != "")
                                        //    {
                                        //        int pos = s.IndexOf(gz);
                                        //        int k = list_Category_old.IndexOf(j["Category"].ToString());
                                        //        list_Category_pos[list_Category_old.Count - 1,kk].Add(pos);
                                        //        list_BarcodeFormat_old[list_Category_old.Count - 1,kk].Add(gz);
                                        //        kk += 1;
                                        //    }
                                        //}
                                    }
                                    else
                                    {
                                        int k = list_Category_old.IndexOf(j["Category"].ToString());
                                        //list_BarcodeFormat_old[k].Add(j["BarcodeFormat"].ToString().Replace("*", " "));
                                        string s = j["BarcodeFormat"].ToString();
                                        list_BarcodeFormat_old[k].Add(s);
                                        //string gz = j["BarcodeFormat"].ToString().Replace("*", " ").Trim();
                                        //string[] gz_list = s.Trim().Split('*');
                                        //int kk = 0;
                                        //foreach (string gz in gz_list)
                                        //{
                                        //    if (gz != "")
                                        //    {
                                        //        int pos = s.IndexOf(gz);
                                        //        list_Category_pos[k,kk].Add(pos);
                                        //        list_BarcodeFormat_old[k,kk].Add(gz);
                                        //        kk += 1;
                                        //    }
                                        //}
                                    }

                                }
                                else
                                {
                                    list_Category_old.Add(j["Category"].ToString());
                                    //list_BarcodeFormat_old[list_Category_old.Count - 1].Add(j["BarcodeFormat"].ToString().Replace("*", " "));
                                    string s = j["BarcodeFormat"].ToString();
                                    list_BarcodeFormat_old[list_Category_old.Count - 1].Add(s);
                                    //string gz = j["BarcodeFormat"].ToString().Replace("*", " ").Trim();
                                    //string[] gz_list = Regex.Split(s, "*", RegexOptions.IgnorePatternWhitespace);
                                    //string[] gz_list = s.Trim().Split('*');
                                    //int kk = 0;
                                    //foreach (string gz in gz_list)
                                    //{
                                    //    if (gz != "")
                                    //    {

                                    //        int pos = s.IndexOf(gz);
                                    //        list_Category_pos[list_Category_old.Count - 1,kk].Add(pos);
                                    //        list_BarcodeFormat_old[list_Category_old.Count - 1,kk].Add(gz);
                                    //        kk += 1;

                                    //    }
                                    //}




                                }
                            }
                            if (list_Category_old.Count > 0)
                            {
                                for (var i = 0; i < list_Category_old.Count; i++)
                                {
                                    //for (var k = 0; k < list_BarcodeFormat_old[i].Count; k++)
                                    {
                                        //writelog(list_Category_old[i] + " = " + list_BarcodeFormat_old[i,k]);
                                    }
                                }
                                bar_bd = new List<string>();
                                for (int i = 1; i < bar.Count + 1; i++)
                                {
                                    bar_bd.Add("");
                                }
                                for (int i = 1; i < bar.Count + 1; i++)
                                {
                                    for (int j = 1; j < list_Category_old.Count + 1; j++)
                                    {
                                        bool exit = false;

                                        for (var k = 0; k < list_BarcodeFormat_old[j - 1].Count; k++)
                                        {
                                            if (list_BarcodeFormat_old[j - 1][k] != "")
                                            {
                                                string sss = bar[i - 1];
                                                if (sss.Length == list_BarcodeFormat_old[j - 1][k].Length)
                                                {
                                                    char[] ArryA = sss.ToCharArray();
                                                    char[] ArryB = list_BarcodeFormat_old[j - 1][k].ToCharArray();

                                                    for (var nnn = 0; nnn < list_BarcodeFormat_old[j - 1][k].Length; nnn++)
                                                    {
                                                        if (ArryB[nnn] == '*')
                                                        {
                                                            ArryA[nnn] = '*';
                                                        }
                                                    }
                                                    string sa = ArryA.ToString();
                                                    string sb = ArryA.ToString();
                                                    Boolean ng = false;
                                                    for (var nnn = 0; nnn < list_BarcodeFormat_old[j - 1][k].Length; nnn++)
                                                    {
                                                        if (ArryB[nnn] != ArryA[nnn])
                                                        {
                                                            ng = true;
                                                        }
                                                    }
                                                    if (ng == false)
                                                    {
                                                        bar_bd[j - 1] = bar[i - 1];
                                                        writelog("自动匹配绑定顺序" + j + "：" + bar_bd[j - 1]);
                                                        mes_run[mes_num] = "自动匹配绑定顺序" + j + "：" + bar_bd[j - 1];
                                                        mes_num += 1;

                                                        bar[i - 1] = "已使用";
                                                        for (var kk = 0; kk < list_BarcodeFormat_old[j - 1].Count; kk++)
                                                        {
                                                            list_BarcodeFormat_old[j - 1][kk] = "拜拜";
                                                        }

                                                        exit = true;
                                                        break;
                                                    }
                                                }

                                                //string sss = bar[i - 1].Substring(list_Category_pos[i - 1, j - 1][k], list_BarcodeFormat_old[i - 1, j - 1][k].Length);
                                                //if (sss == list_BarcodeFormat_old[i - 1, j - 1][k])
                                                //{
                                                //    bar_bd[j - 1] = bar[i - 1];
                                                //    bar[i - 1] = "已使用";
                                                //    list_BarcodeFormat_old[i-1,j - 1][k] = "拜拜";

                                                //    exit = true;

                                                //    break;
                                                //}
                                            }

                                            else
                                            {

                                            }
                                        }
                                        if (exit == true)
                                        {
                                            break;
                                        }

                                    }

                                }
                                //for (int i = 0; i < bar_bd.Count; i++)
                                //{
                                //    if (bar_bd[i] == "")
                                //    {
                                //        bar_bd.Remove("");
                                //    }
                                //}

                                strdata_str = "";
                                for (int i = 0; i < list_Category_old.Count; i++)
                                {
                                    if (i == 0)
                                    {
                                        strdata_str += "{\n";
                                    }
                                    strdata_str += "\"" + list_Category_old[i] + "\"";
                                    strdata_str += ":";
                                    if (bar_bd[i] == "")
                                        bar_bd[i] = "规则有问题比如长度或者输入码无此规则";
                                    strdata_str += "\"" + bar_bd[i] + "\"";
                                    if (i != list_Category_old.Count - 1)
                                    {
                                        strdata_str += ",\n";

                                    }
                                    else
                                    {
                                        strdata_str += "\n}";
                                    }
                                }


                            }
                            else
                            {

                                writelog("未获取到绑定规则，请检查后台配置");
                                found_mes = true;
                                mes_run[mes_num] = "未获取到绑定规则，请检查后台配置";
                                mes_num += 1;
                            }


                            //if (found_mes == false)
                            //{
                            //    len = 102400;
                            //    strdata = new StringBuilder(len);

                            //    writelog("MesEnd(hMes, SN, ActionName, toolName, 0, strdata, ref len)");
                            //    if (0 == MesStart3(hMes, SN, "1", ActionName, toolName, strdata_str, strdata, ref len))
                            //    {
                            //        ss += strdata.ToString() + "MesStart3成功";
                            //        //MessageBox.Show("保存数据到MES 成功 ！/r/n" + strdata.ToString());
                            //        //writelog(ss + "ok");
                            //        writelog(ss + "MesStart3成功");

                            //        //Json解析参考MesStart
                            //    }
                            //    else
                            //    {
                            //        ss += strdata.ToString();
                            //        //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
                            //        //Json解析参考MesStart
                            //        writelog(ss);
                            //        found_mes = true;
                            //    }
                            //}
                            if (found_mes == false)
                            {

                                len = 102400;
                                strdata = new StringBuilder(len);
                                //Thread.Sleep(1500);
                                writelog("MesEnd2(hMes, SN, 1, ActionName, toolName,0 , strdata_str, strdata, ref len)");
                                int k = 1;
                                //invoke(new Action(() =>
                                //    { }
                                //));


                                if (0 == MesEnd2(hMes, SN, "1", ActionName, toolName, ""/*G_CODE*/, strdata_str, strdata/*G_DESC*/, ref len))
                                {
                                    ss += strdata_str;
                                    ss += strdata.ToString() + "——过站成功";
                                    //MessageBox.Show("保存数据到MES 成功 ！/r/n" + strdata.ToString());
                                    writelog(ss + "ok");
                                    writelog(ss + "过站成功");
                                    mes_run[mes_num] = "ok_" + strdata.ToString();
                                    mes_num += 1;

                                    //Json解析参考MesStart
                                }
                                else
                                {
                                    ss += strdata_str;
                                    ss += strdata.ToString() + "——过站失败";
                                    //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
                                    //Json解析参考MesStart
                                    writelog(ss + "——过站失败");
                                    mes_run[mes_num] = "ngngng_" + strdata.ToString();
                                    mes_num += 1;
                                }
                            }
                            else
                            {
                                ss = "捡料条码个数不对，或者有条码混料" + ss;
                                mes_run[mes_num] = "ngngng_捡料条码个数不对，或者有条码混料";
                                mes_num += 1;
                            }

                        }
                        else
                        {
                            //MessageBox.Show("链接MES 失败 ！/r/n" + strdata.ToString());
                            //解析Json，仅作参考
                            //Dictionary<string, Object> resData = new Dictionary<string, object>();
                            //resData = Json.ToObject<Dictionary<string, Object>>(strdata.ToString());
                            //string strMsg = GetDicValue(resData, "H_MSG");//读取数据
                            //writelog("resData: " + resData);
                            writelog("strMsg: " + strdata.ToString());
                            ss += strdata.ToString();

                        }
                    }
                    catch (System.Exception ex)
                    {
                        writelog(ex.ToString());
                        return ex.ToString();
                    }

                }
                else
                {
                    //MessageBox.Show("请初始化MES链接！");
                    writelog("请初始化MES链接: ");
                    mes_run[mes_num] = "ngngng_请初始化MES链接";
                    mes_num += 1;
                    ss += "ngngng_请初始化MES链接";
                }



                return ss;

            }

            catch (System.Exception ex)
            {
                writelog(ex.ToString());
                return ex.ToString();
            }
        }
        public string guozhan_AutoLink(string SN, string ActionName, string toolName, List<string> bar)
        {
            template = "";
            ss = "";
            try
            {

                if (hMes != IntPtr.Zero)
                {
                    int len = 10240000;
                    StringBuilder strdata = new StringBuilder(len);
                    string strdata_str = "";
                    try
                    {
                        writelog("MesStart(hMes, SN, ActionName, toolName, strdata, ref len) ");
                        if (0 == MesStart(hMes, SN, ActionName, toolName, strdata, ref len))
                        {
                            writelog("MesStart链接MES 成功 ！/r/n" + strdata.ToString());
                            mes_run[mes_num] = "ok_MesStart链接MES 成功 ！/r/n" + strdata.ToString();
                            mes_num += 1;
                            ss += strdata.ToString();

                            strdata_str = strdata.ToString();

                            string re = strdata.ToString();
                            int kkk = bar.Count;
                            writelog("收到捡料条码个数：" + kkk);
                            mes_run[mes_num] = "收到捡料条码个数：" + kkk;
                            mes_num += 1;
                            bool found_mes = false;
                            if (kkk == 0)
                            {
                                found_mes = true;
                            }
                            for (int i = 0; i < kkk; i++)
                            {

                                writelog("捡料条码" + i + 1 + "：" + bar[i]);
                                mes_run[mes_num] = "捡料条码" + i + 1 + "：" + bar[i];
                                mes_num += 1;
                            }

                            JObject jo = (JObject)JsonConvert.DeserializeObject(strdata.ToString());
                            string data = jo.GetValue("DATA").ToString();
                            strdata = strdata.Replace("/r/n", "");
                            JObject jo2 = (JObject)JsonConvert.DeserializeObject(data);
                            JArray jar = JArray.Parse(jo2["CompList"].ToString());
                            List<string> list_Category_old = new List<string>();
                            List<string>[] list_BarcodeFormat_old = new List<string>[100];

                            for (var i = 0; i < jar.Count; i++)
                            {
                                list_BarcodeFormat_old[i] = new List<string>();
                                JObject j = JObject.Parse(jar[i].ToString());

                                writelog("Category" + " = " + j["Category"].ToString());
                                writelog("BarcodeFormat" + " = " + j["BarcodeFormat"].ToString().Replace("*", ""));
                                if (i > 0)
                                {
                                    if (list_Category_old.Contains(j["Category"].ToString()) == false)
                                    {
                                        list_Category_old.Add(j["Category"].ToString());
                                        list_BarcodeFormat_old[list_Category_old.Count - 1].Add(j["BarcodeFormat"].ToString().Replace("*", ""));

                                    }
                                    else
                                    {
                                        int k = list_Category_old.IndexOf(j["Category"].ToString());
                                        list_BarcodeFormat_old[k].Add(j["BarcodeFormat"].ToString().Replace("*", ""));
                                    }

                                }
                                else
                                {
                                    list_Category_old.Add(j["Category"].ToString());
                                    list_BarcodeFormat_old[list_Category_old.Count - 1].Add(j["BarcodeFormat"].ToString().Replace("*", ""));
                                }
                            }
                            if (list_Category_old.Count > 0)
                            {
                                for (var i = 0; i < list_Category_old.Count; i++)
                                {
                                    for (var k = 0; k < list_BarcodeFormat_old[i].Count; k++)
                                    {
                                        writelog(list_Category_old[i] + " = " + list_BarcodeFormat_old[i][k]);
                                    }
                                }
                                bar_bd = new List<string>();
                                for (int i = 1; i < bar.Count + 1; i++)
                                {
                                    bar_bd.Add("");
                                }
                                for (int i = 1; i < bar.Count + 1; i++)
                                {
                                    for (int j = 1; j < list_Category_old.Count + 1; j++)
                                    {
                                        for (var k = 0; k < list_BarcodeFormat_old[j - 1].Count; k++)
                                        {
                                            if (list_BarcodeFormat_old[j - 1][k] != "")
                                            {

                                                if (bar[i - 1].Contains(list_BarcodeFormat_old[j - 1][k]))
                                                {
                                                    bar_bd[j - 1] = bar[i - 1];
                                                    writelog("自动匹配绑定顺序" + j + "：" + bar_bd[j - 1]);
                                                    mes_run[mes_num] = "自动匹配绑定顺序" + j + "：" + bar_bd[j - 1];
                                                    mes_num += 1;
                                                    // bar_bd.Add(bar[i - 1]);
                                                    break;
                                                }
                                            }

                                            else
                                            {
                                                found_mes = true;
                                                writelog("BarcodeFormat材料规则new-第" + j + "：为空，请检查后台配置");
                                                mes_run[mes_num] = "BarcodeFormat材料规则new-第" + j + "：为空，请检查后台配置";
                                                mes_num += 1;
                                            }
                                        }
                                    }

                                }
                                strdata_str = "";
                                for (int i = 0; i < list_Category_old.Count; i++)
                                {
                                    if (i == 0)
                                    {
                                        strdata_str += "{\n";
                                    }
                                    strdata_str += "\"" + list_Category_old[i] + "\"";
                                    strdata_str += ":";

                                    strdata_str += "\"" + bar_bd[i] + "\"";
                                    if (i != list_Category_old.Count - 1)
                                    {
                                        strdata_str += ",\n";

                                    }
                                    else
                                    {
                                        strdata_str += "\n}";
                                    }
                                }

                                writelog("strdata_str回传：" + strdata_str);
                                mes_run[mes_num] = "strdata_str回传：" + strdata_str;
                                mes_num += 1;
                            }
                            else
                            {
                                writelog("未获取到绑定规则，请检查后台配置");
                                found_mes = true;
                                mes_run[mes_num] = "未获取到绑定规则，请检查后台配置";
                                mes_num += 1;
                            }

                            //if (found_mes == false)
                            //{
                            //    len = 102400;
                            //    strdata = new StringBuilder(len);

                            //    writelog("MesEnd(hMes, SN, ActionName, toolName, 0, strdata, ref len)");
                            //    if (0 == MesStart3(hMes, SN, "1", ActionName, toolName, strdata_str, strdata, ref len))
                            //    {
                            //        ss += strdata.ToString() + "MesStart3成功";
                            //        //MessageBox.Show("保存数据到MES 成功 ！/r/n" + strdata.ToString());
                            //        //writelog(ss + "ok");
                            //        writelog(ss + "MesStart3成功");

                            //        //Json解析参考MesStart
                            //    }
                            //    else
                            //    {
                            //        ss += strdata.ToString();
                            //        //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
                            //        //Json解析参考MesStart
                            //        writelog(ss);
                            //        found_mes = true;
                            //    }
                            //}
                            if (found_mes == false)
                            {

                                len = 102400;
                                strdata = new StringBuilder(len);
                                //Thread.Sleep(1500);
                                writelog("MesEnd2(hMes, SN, 1, ActionName, toolName,0 , strdata_str, strdata, ref len)");
                                int k = 1;
                                //invoke(new Action(() =>
                                //    { }
                                //));


                                if (0 == MesEnd2(hMes, SN, "1", ActionName, toolName, ""/*G_CODE*/, strdata_str, strdata/*G_DESC*/, ref len))
                                {
                                    ss += strdata_str;
                                    ss += strdata.ToString() + "——过站成功";
                                    //MessageBox.Show("保存数据到MES 成功 ！/r/n" + strdata.ToString());
                                    writelog(ss + "ok");
                                    writelog(ss + "过站成功");
                                    mes_run[mes_num] = "ok_" + strdata.ToString();
                                    mes_num += 1;

                                    //Json解析参考MesStart
                                }
                                else
                                {
                                    ss += strdata_str;
                                    ss += strdata.ToString() + "——过站失败";
                                    //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
                                    //Json解析参考MesStart
                                    writelog(ss + "——过站失败");
                                    mes_run[mes_num] = "ngngng_" + strdata.ToString();
                                    mes_num += 1;
                                }
                            }
                            else
                            {
                                ss = "捡料条码个数不对，或者有条码混料" + ss;
                                mes_run[mes_num] = "ngngng_捡料条码个数不对，或者有条码混料";
                                mes_num += 1;
                            }

                        }
                        else
                        {
                            //MessageBox.Show("链接MES 失败 ！/r/n" + strdata.ToString());
                            //解析Json，仅作参考
                            //Dictionary<string, Object> resData = new Dictionary<string, object>();
                            //resData = Json.ToObject<Dictionary<string, Object>>(strdata.ToString());
                            //string strMsg = GetDicValue(resData, "H_MSG");//读取数据
                            //writelog("resData: " + resData);
                            writelog("strMsg: " + strdata.ToString());
                            ss += strdata.ToString();

                        }
                    }
                    catch (System.Exception ex)
                    {
                        writelog(ex.ToString());
                        return ex.ToString();
                    }

                }
                else
                {
                    //MessageBox.Show("请初始化MES链接！");
                    writelog("请初始化MES链接: ");
                    mes_run[mes_num] = "ngngng_请初始化MES链接";
                    mes_num += 1;
                    ss += "ngngng_请初始化MES链接";
                }



                return ss;

            }

            catch (System.Exception ex)
            {
                writelog(ex.ToString());
                return ex.ToString();
            }
        }
        //public string guozhan_AutoLink(string SN, string ActionName, string toolName, List<string> bar, List<string> bar_hd)
        //{
        //    template = "";
        //    ss = "";
        //    try
        //    {

        //        if (hMes != 0)
        //        {
        //            int len = 10240000;
        //            StringBuilder strdata = new StringBuilder(len);
        //            string strdata_str = "";
        //            try
        //            {
        //                writelog("MesStart(hMes, SN, ActionName, toolName, strdata, ref len) ");
        //                if (0 == MesStart(hMes, SN, ActionName, toolName, strdata, ref len))
        //                {
        //                    writelog("MesStart链接MES 成功 ！/r/n" + strdata.ToString());
        //                    mes_run[mes_num] = "ok_MesStart链接MES 成功 ！/r/n" + strdata.ToString();
        //                    mes_num += 1;
        //                    ss += strdata.ToString();

        //                    strdata_str = strdata.ToString();

        //                    string re = strdata.ToString();
        //                    int kkk = bar.Count;
        //                    writelog("收到捡料条码个数：" + kkk);
        //                    mes_run[mes_num] = "收到捡料条码个数：" + kkk;
        //                    mes_num += 1;
        //                    bool found_mes = false;
        //                    if (kkk == 0)
        //                    {
        //                        found_mes = true;
        //                    }
        //                    //核对
        //                    int kkk2 = bar_hd.Count;
        //                    writelog("收到核对条码个数：" + kkk2);

        //                    //if (kkk2 == 0)
        //                    //{
        //                    //    found_mes = true;
        //                    //}

        //                    for (int i = 0; i < kkk2; i++)
        //                    {
        //                        if (re.Contains(bar_hd[i]))
        //                        {
        //                            writelog("条码" + i + "：OK");
        //                        }
        //                        else
        //                        {
        //                            found_mes = true;
        //                            writelog("条码" + i + "：NG");

        //                        }
        //                    }
        //                    for (int i = 0; i < kkk; i++)
        //                    {

        //                        writelog("捡料条码" + i + 1 + "：" + bar[i]);
        //                        mes_run[mes_num] = "捡料条码" + i + 1 + "：" + bar[i];
        //                        mes_num += 1;
        //                    }

        //                    JObject jo = (JObject)JsonConvert.DeserializeObject(strdata.ToString());
        //                    string data = jo.GetValue("DATA").ToString();
        //                    strdata = strdata.Replace("/r/n", "");
        //                    JObject jo2 = (JObject)JsonConvert.DeserializeObject(data);
        //                    JArray jar = JArray.Parse(jo2["CompList"].ToString());
        //                    List<string> list_Category_old = new List<string>();
        //                    List<string>[] list_BarcodeFormat_old = new List<string>[100];

        //                    for (var i = 0; i < jar.Count; i++)
        //                    {
        //                        list_BarcodeFormat_old[i] = new List<string>();
        //                        JObject j = JObject.Parse(jar[i].ToString());

        //                        writelog("Category" + " = " + j["Category"].ToString());
        //                        writelog("BarcodeFormat" + " = " + j["BarcodeFormat"].ToString().Replace("*", ""));
        //                        if (i > 0)
        //                        {
        //                            if (list_Category_old.Contains(j["Category"].ToString()) == false)
        //                            {
        //                                list_Category_old.Add(j["Category"].ToString());
        //                                list_BarcodeFormat_old[list_Category_old.Count - 1].Add(j["BarcodeFormat"].ToString().Replace("*", ""));

        //                            }
        //                            else
        //                            {
        //                                int k = list_Category_old.IndexOf(j["Category"].ToString());
        //                                list_BarcodeFormat_old[k].Add(j["BarcodeFormat"].ToString().Replace("*", ""));
        //                            }

        //                        }
        //                        else
        //                        {
        //                            list_Category_old.Add(j["Category"].ToString());
        //                            list_BarcodeFormat_old[list_Category_old.Count - 1].Add(j["BarcodeFormat"].ToString().Replace("*", ""));
        //                        }
        //                    }
        //                    if (list_Category_old.Count > 0)
        //                    {
        //                        for (var i = 0; i < list_Category_old.Count; i++)
        //                        {
        //                            for (var k = 0; k < list_BarcodeFormat_old[i].Count; k++)
        //                            {
        //                                writelog(list_Category_old[i] + " = " + list_BarcodeFormat_old[i][k]);
        //                            }
        //                        }
        //                        bar_bd = new List<string>();
        //                        for (int i = 1; i < bar.Count + 1; i++)
        //                        {
        //                            bar_bd.Add("");
        //                        }
        //                        for (int i = 1; i < bar.Count + 1; i++)
        //                        {
        //                            for (int j = 1; j < list_Category_old.Count + 1; j++)
        //                            {
        //                                for (var k = 0; k < list_BarcodeFormat_old[j - 1].Count; k++)
        //                                {
        //                                    if (list_BarcodeFormat_old[j - 1][k] != "")
        //                                    {

        //                                        if (bar[i - 1].Contains(list_BarcodeFormat_old[j - 1][k]))
        //                                        {
        //                                            bar_bd[j - 1] = bar[i - 1];
        //                                            writelog("自动匹配绑定顺序" + j + "：" + bar_bd[j - 1]);
        //                                            mes_run[mes_num] = "自动匹配绑定顺序" + j + "：" + bar_bd[j - 1];
        //                                            mes_num += 1;
        //                                            // bar_bd.Add(bar[i - 1]);
        //                                            break;
        //                                        }
        //                                    }

        //                                    else
        //                                    {
        //                                        found_mes = true;
        //                                        writelog("BarcodeFormat材料规则new-第" + j + "：为空，请检查后台配置");
        //                                        mes_run[mes_num] = "BarcodeFormat材料规则new-第" + j + "：为空，请检查后台配置";
        //                                        mes_num += 1;
        //                                    }
        //                                }
        //                            }

        //                        }
        //                        strdata_str = "";
        //                        for (int i = 0; i < list_Category_old.Count; i++)
        //                        {
        //                            if (i == 0)
        //                            {
        //                                strdata_str += "{\n";
        //                            }
        //                            strdata_str += "\"" + list_Category_old[i] + "\"";
        //                            strdata_str += ":";

        //                            strdata_str += "\"" + bar_bd[i] + "\"";
        //                            if (i != list_Category_old.Count - 1)
        //                            {
        //                                strdata_str += ",\n";

        //                            }
        //                            else
        //                            {
        //                                strdata_str += "\n}";
        //                            }
        //                        }

        //                        writelog("strdata_str回传：" + strdata_str);
        //                        mes_run[mes_num] = "strdata_str回传：" + strdata_str;
        //                        mes_num += 1;
        //                    }
        //                    else
        //                    {
        //                        writelog("未获取到绑定规则，请检查后台配置");
        //                        found_mes = true;
        //                        mes_run[mes_num] = "未获取到绑定规则，请检查后台配置";
        //                        mes_num += 1;
        //                    }

        //                    //if (found_mes == false)
        //                    //{
        //                    //    len = 102400;
        //                    //    strdata = new StringBuilder(len);

        //                    //    writelog("MesEnd(hMes, SN, ActionName, toolName, 0, strdata, ref len)");
        //                    //    if (0 == MesStart3(hMes, SN, "1", ActionName, toolName, strdata_str, strdata, ref len))
        //                    //    {
        //                    //        ss += strdata.ToString() + "MesStart3成功";
        //                    //        //MessageBox.Show("保存数据到MES 成功 ！/r/n" + strdata.ToString());
        //                    //        //writelog(ss + "ok");
        //                    //        writelog(ss + "MesStart3成功");

        //                    //        //Json解析参考MesStart
        //                    //    }
        //                    //    else
        //                    //    {
        //                    //        ss += strdata.ToString();
        //                    //        //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
        //                    //        //Json解析参考MesStart
        //                    //        writelog(ss);
        //                    //        found_mes = true;
        //                    //    }
        //                    //}
        //                    if (found_mes == false)
        //                    {

        //                        len = 102400;
        //                        strdata = new StringBuilder(len);
        //                        //Thread.Sleep(1500);
        //                        writelog("MesEnd2(hMes, SN, 1, ActionName, toolName,0 , strdata_str, strdata, ref len)");
        //                        int k = 1;
        //                        //invoke(new Action(() =>
        //                        //    { }
        //                        //));


        //                        if (0 == MesEnd2(hMes, SN, "1", ActionName, toolName, ""/*G_CODE*/, strdata_str, strdata/*G_DESC*/, ref len))
        //                        {
        //                            ss += strdata_str;
        //                            ss += strdata.ToString() + "——过站成功";
        //                            //MessageBox.Show("保存数据到MES 成功 ！/r/n" + strdata.ToString());
        //                            writelog(ss + "ok");
        //                            writelog(ss + "过站成功");
        //                            mes_run[mes_num] = "ok_" + strdata.ToString();
        //                            mes_num += 1;

        //                            //Json解析参考MesStart
        //                        }
        //                        else
        //                        {
        //                            ss += strdata_str;
        //                            ss += strdata.ToString() + "——过站失败";
        //                            //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
        //                            //Json解析参考MesStart
        //                            writelog(ss + "——过站失败");
        //                            mes_run[mes_num] = "ngngng_" + strdata.ToString();
        //                            mes_num += 1;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        ss = "捡料条码个数不对，或者有条码混料" + ss;
        //                        mes_run[mes_num] = "ngngng_捡料条码个数不对，或者有条码混料";
        //                        mes_num += 1;
        //                    }

        //                }
        //                else
        //                {
        //                    //MessageBox.Show("链接MES 失败 ！/r/n" + strdata.ToString());
        //                    //解析Json，仅作参考
        //                    //Dictionary<string, Object> resData = new Dictionary<string, object>();
        //                    //resData = Json.ToObject<Dictionary<string, Object>>(strdata.ToString());
        //                    //string strMsg = GetDicValue(resData, "H_MSG");//读取数据
        //                    //writelog("resData: " + resData);
        //                    writelog("strMsg: " + strdata.ToString());
        //                    ss += strdata.ToString();

        //                }
        //            }
        //            catch (System.Exception ex)
        //            {
        //                writelog(ex.ToString());
        //                return ex.ToString();
        //            }

        //        }
        //        else
        //        {
        //            //MessageBox.Show("请初始化MES链接！");
        //            writelog("请初始化MES链接: ");
        //            mes_run[mes_num] = "ngngng_请初始化MES链接";
        //            mes_num += 1;
        //            ss += "ngngng_请初始化MES链接";
        //        }



        //        return ss;

        //    }

        //    catch (System.Exception ex)
        //    {
        //        writelog(ex.ToString());
        //        return ex.ToString();
        //    }
        //}

        public string messtart(string SN, string ActionName, string toolName)
        {
            string ss = "";
            int len = 102400;
            StringBuilder strdata = new StringBuilder(len);
            //StringBuilder SN = new StringBuilder("12345678901002");
            //StringBuilder ActionName = new StringBuilder("BT");
            //StringBuilder toolName = new StringBuilder("PRESSTOOL");

            if (0 == MesStart(hMes, SN, ActionName, toolName, strdata, ref len))
            {
                //MessageBox.Show("链接MesStart 成功 ！/r/n" + strdata.ToString());
                //解析Json，仅作参考
                //ResDataEntity resData = new ResDataEntity();
                //resData = Json.ToObject<ResDataEntity>(strdata.ToString());
                ////string strNeedLoad = resData.NeedLoad;
                //string strSettingName = GetDicValue(resData.DATA, "SettingName");//读取数据
                //writelog("strNeedLoad: " + strNeedLoad);
                //writelog("strSettingName: " + strSettingName);
                ss = "ok_" + strdata.ToString();
            }
            else
            {
                ss = "ngngng_" + strdata.ToString();
                //MessageBox.Show("链接MES 失败 ！/r/n" + strdata.ToString());
                //解析Json，仅作参考
                //Dictionary<string, Object> resData = new Dictionary<string, object>();
                //resData = Json.ToObject<Dictionary<string, Object>>(strdata.ToString());
                //string strMsg = GetDicValue(resData, "H_MSG");//读取数据
                //writelog("strMsg: " + strMsg);
            }
            return ss;
            //}
            //catch (System.Exception ex)
            //{
            //    writelog(ex.ToString());
            //    return ex.ToString();
            //}

        }
        public string mesend(string SN, string ActionName, string toolName)
        {
            string ss = "";
            int len = 102400;
            StringBuilder strdata = new StringBuilder(len);
            try
            {
                writelog("MesEnd(hMes, SN, ActionName, toolName, 0, strdata, ref len)");
                if (0 == MesEnd(hMes, SN, ActionName, toolName, "0", strdata, ref len))
                {
                    ss = "ok_MesEnd:";
                    ss += strdata.ToString();
                    //MessageBox.Show("保存数据到MES 成功 ！/r/n" + strdata.ToString());
                    //writelog(ss);

                    //Json解析参考MesStart
                }
                else
                {
                    ss = "ngngng_MesEnd:";
                    ss += strdata.ToString();
                    //MessageBox.Show("保存数据到MES  失败 ！/r/n" + strdata.ToString());
                    //Json解析参考MesStart
                    //writelog("MesEnd:" +ss);
                }
                return ss;
            }
            catch (System.Exception ex)
            {
                writelog(ex.ToString());
                return ex.ToString();
            }

        }

        string ss = "";
        public string guozhan_pre_template(string SN, string ActionName, string toolName)
        {
            template = "";
            ss = "";
            try
            {
                //  init();
                if (hMes != IntPtr.Zero)
                {
                    int len = 102400;
                    StringBuilder strdata = new StringBuilder(len);
                    try
                    {
                        writelog("MesStart(hMes, SN, ActionName, toolName, strdata, ref len) ");
                        if (0 == MesStart(hMes, SN, ActionName, toolName, strdata, ref len))
                        {
                            writelog("链接MES 成功 ！/r/n" + strdata.ToString());
                            mes_run[mes_num] = "ok_链接MES 成功 ！/r/n" + strdata.ToString();
                            mes_num += 1;
                            mes_net = strdata.ToString();
                            //MessageBox.Show("链接MES 成功 ！/r/n" + strdata.ToString());
                            ////解析Json，仅作参考
                            //ResDataEntity resData = new ResDataEntity();
                            //resData = Json.ToObject<ResDataEntity>(strdata.ToString());

                            //string strNeedLoad = resData.NeedLoad;
                            //string strSettingName = GetDicValue(resData.DATA, "SettingName");//读取数据
                            //writelog("strNeedLoad: " + strNeedLoad);
                            //writelog("strSettingName: " + strSettingName);
                            ss += strdata.ToString();
                            //template = GetDicValue(resData.DATA, "LogoTemplate");

                        }
                        else
                        {
                            //MessageBox.Show("链接MES 失败 ！/r/n" + strdata.ToString());
                            //解析Json，仅作参考
                            //Dictionary<string, Object> resData = new Dictionary<string, object>();
                            //resData = Json.ToObject<Dictionary<string, Object>>(strdata.ToString());
                            //string strMsg = GetDicValue(resData, "H_MSG");//读取数据
                            ////writelog("resData: " + resData);
                            //writelog("strMsg: " + strMsg);
                            ss += strdata.ToString();

                        }
                    }
                    catch (System.Exception ex)
                    {
                        writelog(ex.ToString());
                        return ex.ToString();
                    }

                }
                else
                {
                    ss = "ngngng_初始化链接MES 失败,请确认MESHelper服务是否启动成功！ ！";
                    writelog("ngngng_初始化链接MES 失败,请确认MESHelper服务是否启动成功！ ！ ");
                    mes_run[mes_num] = "ngngng_初始化链接MES 失败,请确认MESHelper服务是否启动成功！ ！";
                    mes_num += 1;
                }


                //if (hMes != 0)
                //{
                //    writelog("MesUnInit(hMes)");
                //    if (0 == MesUnInit(hMes))
                //    {
                //        hMes = 0;
                //        mes_run[mes_num] = "ok_释放MES链接 成功！";
                //        mes_num += 1;
                //        //MessageBox.Show("释放MES链接 成功！");
                //        //ss = "释放MES链接成功！_ok";
                //        //writelog(ss);
                //    }
                //    else
                //    {
                //        mes_run[mes_num] = "ngngng_释放MES链接  失败！";
                //        mes_num += 1;
                //        //MessageBox.Show("释放MES链接  失败！");
                //        //ss = "释放MES链接失败！";
                //        //writelog(ss);
                //    }
                //}
                //else
                //{
                //    //MessageBox.Show("请初始化MES链接！");
                //    //ss = "请初始化MES链接！";
                //    //writelog(ss);
                //    mes_run[mes_num] = "ngngng_请初始化MES链接！";
                //    mes_num += 1;
                //}
                return ss;

            }

            catch (System.Exception ex)
            {
                writelog(ex.ToString());
                return ex.ToString();
            }
        }
        public string[] mes_run = new string[5000];
        public int mes_num = 0;
        public string mes_net;
        private string GetDicValue(Dictionary<string, object> dic, string key)
        {
            if (dic == null)
            {
                return "";
            }
            return dic.ContainsKey(key) ? dic[key].ToString() : "";
        }
    }
}
