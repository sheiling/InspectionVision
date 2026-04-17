using System;
using Yoga.TCP;

namespace Yoga
{
    public enum RuningStatus
    {
        系统异常,
        初始化,
        等待运行,
        等待产品,
        图像检测中
    }


    /// <summary>
    /// 系统运行状态管理
    /// </summary>
    public class StatusManger
    {
        private static StatusManger instance;

        private int okCount;
        private int ngCount;
        private RuningStatus runingStatus = RuningStatus.初始化;
        private bool runingResult = true;
        private object lockObject = new object();

        private double cycleTime;
        public event EventHandler<EventArgs> StatusEvent;
        private bool isInterlocking = false;
        private bool isChecker = false;
        private bool isLogin = false;
        //private tagPos2[] tPnt ;
        //private tagPos2[] testPnt;


        public InovanceModbusTcp[] InvocModbus = new InovanceModbusTcp[2];//

        public static StatusManger Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new StatusManger();
                }
                return instance;
            }
        }

        public RuningStatus RuningStatus
        {
            get
            {
                lock (lockObject)
                {
                    return runingStatus;
                }

            }

            set
            {
                lock (lockObject)
                {
                    runingStatus = value;
                    if (StatusEvent != null)
                    {
                        StatusEvent(this, null);
                    }
                }
            }
        }

        public int OkCount
        {
            get
            {
                lock (lockObject)
                {
                    return okCount;
                }
            }

            set
            {
                lock (lockObject)
                {
                    okCount = value;
                }
            }
        }

        public int NgCount
        {
            get
            {
                lock (lockObject)
                {
                    return ngCount;
                }
            }

            set
            {
                lock (lockObject)
                {
                    ngCount = value;
                }
            }
        }

        public bool RuningResult
        {
            get
            {
                lock (lockObject)
                {
                    return runingResult;
                }
            }

            set
            {
                lock (lockObject)
                {
                    runingResult = value;
                    if (StatusEvent != null)
                    {
                        StatusEvent(this, null);
                    }
                }
            }
        }

        public double CycleTime
        {
            get
            {
                lock (lockObject)
                {
                    return cycleTime;
                }
            }
            set
            {
                lock (lockObject)
                {
                    cycleTime = value;
                }
            }
        }
        /// <summary>
        /// 联机状态中
        /// </summary>
        public bool IsInterlocking
        {
            get
            {
                lock (lockObject)
                {
                    return isInterlocking;
                }
            }

            set
            {
                lock (lockObject)
                {
                    isInterlocking = value;
                }
            }
        }

        public bool IsChecker
        {
            get
            {
                lock (lockObject)
                {
                    return isChecker;
                }
            }
            set
            {
                lock (lockObject)
                {
                    isChecker = value;
                }
            }
        }

        public bool IsLogin
        {
            get
            {
                lock (lockObject)
                {
                    return isLogin;
                }
            }
            set
            {
                lock (lockObject)
                {
                    isLogin = value;
                }
            }
        }

        //public tagPos2[] tgPnt
        //{
        //    get
        //    {
        //        if(null == tPnt)
        //        {
        //            tPnt = new tagPos2[4];
        //            for (int i =0; i< tPnt.Length;i++)
        //            {
        //                tPnt[i] = new tagPos2();
        //            }
        //        }
        //        return tPnt;
        //    }
        //    set
        //    {
        //        tPnt = value;
        //    }
        //}


        //public tagPos2[] TestPnt
        //{
        //    get
        //    {
        //        if (null == testPnt)
        //        {
        //            testPnt = new tagPos2[4];
        //            for (int i = 0; i < testPnt.Length; i++)
        //            {
        //                testPnt[i] = new tagPos2();
        //            }
        //        }
        //        return testPnt;
        //    }
        //    set
        //    {
        //        testPnt = value;
        //    }
        //}




    }
}
