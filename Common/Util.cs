using System;
using System.IO;


namespace Yoga.Common
{
    /// <summary>
    /// 日志及log记录等杂项
    /// </summary>
    public static class Util
    {
        public static event EventHandler<MessageEventArgs> MessageEvent;

        /// <summary>
        /// 输出日志到Log4Net
        /// </summary>
        /// <param name="t"></param>
        /// <param name="ex"></param>

        public static void WriteLog(Type t, Exception ex)
        {
            log4net.ILog log = log4net.LogManager.GetLogger(t);

            log.Error("Error", ex);
        }

        /// <summary>
        /// 输出日志到Log4Net
        /// </summary>
        /// <param name="t"></param>
        /// <param name="msg"></param>

        public static void WriteLog(Type t, string msg)
        {
            log4net.ILog log = log4net.LogManager.GetLogger(t);
            log.Error(msg);

        }

        public static void writelogsss(object s)
        {
            try
            {
                //string iniPath = Environment.CurrentDirectory + "\\user.ini";

                StreamWriter fs = default(StreamWriter);
                fs = new StreamWriter(Environment.CurrentDirectory + "\\log\\" + " 运行数据" + DateTime.Now.ToString("yyyy-MM-dd") + ".log", true);
                fs.WriteLine("[" + string.Format(DateTime.Now.ToString("HH:mm:ss:fff") + "]---->>") + s.ToString());
                //fs.WriteLine(s);

                fs.Flush();
                fs.Close();
            }
            catch (Exception)
            {

            }

        }

        /// <summary>消息通知</summary>
        /// <param name="message">信息</param>
        public static void Notify(string message,bool bRed=false)
        {
            if (MessageEvent != null)
            {
                MessageEvent(null, new MessageEventArgs(message,bRed));
            }
        }
    }
}
