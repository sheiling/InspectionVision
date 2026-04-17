using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.Common.FileAct;

namespace Yoga
{
    public class IniStatus
    {
        public static IniStatus Instance = new IniStatus();
        private string password;

        public static string word_fqc;
        public static string word_all;
        public static string themac;
        public static string CodeModel;


        private string checkPassword;
        private int ngImageCount;
        private int camearCount;
        private int cameraFlag;
        private int logionDelay;
        public static int savaImageDay;
        public static int ctrlCardFlag;

        private int grab2DNum;
        private int grab3DNum;
        public static int thengnum;

        public static int thengnum3d;
        public static int thengnum2d;
        public static int thetpcount;
        public static int thezkcount;
        public static int theoknum;

        public static int the3dnow;
        public static int GrabPPNum;
        public static int Grab3DNum;

        public static string theMES;
        public static string CSVpath;

        public static hq_mes hqmes;

        public static string szServer;
        public static string szDatabase;
        public static string PersistSecurityInfo;
        public static string szUser;
        public static string szToolVersion;
        public static string szPassword;
        public static UInt32 keypartlistnum;
        public static string[] keypartlist = new string[21];
        public static string testVersion;
        public static string iOperator;
        public static string iResCode;
        public static string iResCode2;
        public static string[] Expos = new string[21];

        public static string szFpWOName;
        public static int nState;
        public static int Threebefore2D;
        public static long cleartime = 0;

        public static string szPcbSN;
        public static string szflag;
        public static string szResult;
        public static string WorkID;
        public static string currentstationName;
        public static string currentstationName2;
        public static string currentstationName3;

        public static string Keyenceprj1;
        public static string Keyenceprj2;

        public static string pointini1;
        public static string pointini2;
        public static string pointini3;

        public static string XKStep;
        public static string XKStation;
        public static string XKUserName;
        public static string XKgongdan;
        public static double pointvalue1;
        public static double pointvalue2;

        public static double pointvalue10;
        public static double pointvalue20;

        public static string MesUpLoadPath;
        public static string UpLoadName;
        public static string UpLoadPWD;
        public static string UpLoadModel;
        public static bool PicUpLoad = false;


        public static string LineName;
        public static string pc_name;
        public static int Net_NG = 0;
        public static string testModel;
        public static string currentstation;
        public static string currentstation2;
        public static string currentstation3;
        public static bool lianji = true;



        public static string FpcName;
        public static string Fuser;
        public static string baseUrl;
        public static string Fline;
        public static string SourceTpye;
        public static string WorkOrder;
        public static string FprocCode;
        public static string InfoType;
        public static string Signature;
        public static string[] TypeName = new string[12];
        public static string prjName;
        public static string snType;



        public static string TypeName1;
        public static string TypeName2;
        public static string TypeName3;
        public static string TypeName4;
        public static string TypeName5;
        public static string TypeName6;
        public static string TypeName7;
        public static string TypeName8;
        public static string TypeName9;
        public static string TypeName10;
        public static string TypeName11;
        public static string TypeName12;





        public static string codevalue;

        public static string ActionName_link;
        public static string toolName;


        //public List<string> listCalibTupFile = new List<string>();
        public string Password
        {
            get
            {
                return password;
            }

            private set
            {
                password = value;
            }
        }

        public int Grab2DNum
        {
            get
            {
                return grab2DNum;
            }

            private set
            {
                grab2DNum = value;
            }
        }
        //public int Grab3DNum
        //{
        //    get
        //    {
        //        return grab3DNum;
        //    }

        //    private set
        //    {
        //        grab3DNum = value;
        //    }
        //}
        public int NgImageCount
        {
            get
            {
                return ngImageCount;
            }

            private set
            {
                ngImageCount = value;
            }
        }

        public int CamearCount
        {
            get
            {
                if (camearCount>8)
                {
                    camearCount = 8;
                }
                return camearCount;
            }

            private set
            {
                camearCount = value;
            }
        }

        public int SavaImageDay
        {
            get
            {
                if (savaImageDay<1)
                {
                    savaImageDay = 1;
                }
                return savaImageDay;
            }

            private set
            {
                savaImageDay = value;
            }

        }
        public int CameraFlag
        {
            get
            {
                return cameraFlag;
            }

            set
            {
                cameraFlag = value;
            }
        }
        public int CtrlCardFlag
        {
            get
            {
                return ctrlCardFlag;
            }

            private set
            {
                ctrlCardFlag = value;
            }
        }
        public int LogionDelay
        {
            get
            {
                return logionDelay;
            }

            set
            {
                logionDelay = value;
            }
        }

        public string CheckPassword
        {
            get
            {
                return checkPassword;
            }

            set
            {
                checkPassword = value;
            }
        }

        public void WritePassWordINI(string passwordTmp)
        {
            string iniPath = Environment.CurrentDirectory + "\\user.ini";

            try
            {
                INIOperation.INIWriteValue(iniPath, "passWord", "admin", passwordTmp);
            }
            catch { }
            Password = passwordTmp;
        }


        public void ReadINI()
        {
            string iniPath = Environment.CurrentDirectory + "\\user.ini";
            string passwordTmp = null;
            string chekcPasswordTmp = null;
            string ngImageCountTmp = null;
            string camearCountTmp = null;
            string cameraFlagTmp = null;
            string ctrlCardFlagTmp = null;
            string saveImgDayTmp = null;
            string grab2DNumTmp = null;
            string grab3DNumTmp = null;
            string iniPath2 = Environment.CurrentDirectory + "\\JobFiles\\Job.ini";


            string logionDelayTmp = null;
            try
            {
                word_fqc = INIOperation.INIGetStringValue(iniPath, "passWord", "word_fqc", null);
                word_all = INIOperation.INIGetStringValue(iniPath, "passWord", "word_all", null);

                
                passwordTmp = INIOperation.INIGetStringValue(iniPath, "passWord", "word", null);

                chekcPasswordTmp = INIOperation.INIGetStringValue(iniPath, "passWord", "checker", null);

                ngImageCountTmp = INIOperation.INIGetStringValue(iniPath, "setting", "ngImageCount", null);

                //thengnum = int.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "ngImageCount", null));
                thengnum3d = int.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "ngImageCount3d", null));
                thengnum2d = int.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "ngImageCount2d", null));

                thetpcount = int.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "ngImageCount", null));
                //thezkcount = int.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "okImageCount", null));


                pointvalue1 = double.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "keyencevalue1", null));
                pointvalue2 = double.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "keyencevalue2", null));

                pointvalue10 = double.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "keyencevalue10", null));
                pointvalue20 = double.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "keyencevalue20", null));

                theoknum = int.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "okImageCount", null));

                cleartime = long.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "cleartime", null));


                camearCountTmp = INIOperation.INIGetStringValue(iniPath, "setting", "camearCount", null);

                cameraFlagTmp = INIOperation.INIGetStringValue(iniPath, "setting", "cameraFlag", null);

                logionDelayTmp = INIOperation.INIGetStringValue(iniPath, "setting", "logionDelay", null);
                ctrlCardFlagTmp = INIOperation.INIGetStringValue(iniPath, "setting", "ctrlCard", null);
                saveImgDayTmp = INIOperation.INIGetStringValue(iniPath, "setting", "saveImageDay", null);
                savaImageDay = int.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "saveImageDay", null));
                grab2DNumTmp = INIOperation.INIGetStringValue(iniPath, "setting", "Grab2DNum", null);
                grab3DNumTmp = INIOperation.INIGetStringValue(iniPath, "setting", "Grab3DNum", null);
                Grab3DNum = int.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "Grab3DNum", null));

                GrabPPNum = int.Parse(INIOperation.INIGetStringValue(iniPath, "setting", "GrabPPNum", null));
                theMES = INIOperation.INIGetStringValue(iniPath, "setting", "MES", null);


                ActionName_link = INIOperation.INIGetStringValue(iniPath, "setting", "ActionName_link", null);
                toolName = INIOperation.INIGetStringValue(iniPath, "setting", "toolName", null);
                CSVpath = INIOperation.INIGetStringValue(iniPath, "setting", "CSVpath", null);

                CodeModel = INIOperation.INIGetStringValue(iniPath, "setting", "CodeModel", null);


                szPcbSN = INIOperation.INIGetStringValue(iniPath, "database", "szPcbSN", null);

                currentstation = INIOperation.INIGetStringValue(iniPath, "database", "currentStationID", null);
                currentstationName = INIOperation.INIGetStringValue(iniPath, "database", "currentStationName", null);
                currentstation2 = INIOperation.INIGetStringValue(iniPath, "database", "currentStationID_2", null);
                currentstationName2 = INIOperation.INIGetStringValue(iniPath, "database", "currentStationName_2", null);
                currentstation3 = INIOperation.INIGetStringValue(iniPath, "database", "currentStationID_3", null);
                currentstationName3 = INIOperation.INIGetStringValue(iniPath, "database", "currentStationName_3", null);

                WorkID = INIOperation.INIGetStringValue(iniPath, "database", "testWorkID", null);
                szDatabase = INIOperation.INIGetStringValue(iniPath, "database", "InitialCatalog", null);
                LineName = INIOperation.INIGetStringValue(iniPath, "database", "Line", null);
                //mac = Module1.GetINI("database", "mac", "", Module1.strFilePath + "database.ini");
                szUser = INIOperation.INIGetStringValue(iniPath, "database", "UserID", null);
                szPassword = INIOperation.INIGetStringValue(iniPath, "database", "Password", null);
                WorkID = INIOperation.INIGetStringValue(iniPath, "database", "testWorkID", null);

                testVersion = INIOperation.INIGetStringValue(iniPath, "database", "testVersion", null);


                szFpWOName = INIOperation.INIGetStringValue(iniPath, "database", "FpWOName", null);

                Expos[0] = INIOperation.INIGetStringValue(iniPath, "setting", "Exps1", null);
                Expos[1] = INIOperation.INIGetStringValue(iniPath, "setting", "Exps2", null);
                Expos[2] = INIOperation.INIGetStringValue(iniPath, "setting", "Exps3", null);
                Expos[3] = INIOperation.INIGetStringValue(iniPath, "setting", "Exps4", null);

                iOperator = INIOperation.INIGetStringValue(iniPath, "database", "iOperator", null);
                iResCode = INIOperation.INIGetStringValue(iniPath, "database", "iResCode", null);
                iResCode2 = INIOperation.INIGetStringValue(iniPath, "database", "iResCode2", null);




                //                public static string baseUrl;
                //public static string WorkOrder;
                //public static string FprocCode;
                //public static string InfoType;
                //public static string Signature;
                //public static string TypeName1;
                //public static string TypeName2;
                //public static string TypeName3;
                //public static string TypeName4;
                //public static string TypeName5;
                //public static string TypeName6;
                //public static string TypeName7;
                //public static string TypeName8;
                //public static string TypeName9;
                //public static string TypeName10;
                //public static string TypeName11;
                //public static string TypeName12;
                baseUrl = INIOperation.INIGetStringValue(iniPath, "database", "baseUrl", null);
                SourceTpye = INIOperation.INIGetStringValue(iniPath, "database", "SourceTpye", null);
                WorkOrder = INIOperation.INIGetStringValue(iniPath, "database", "WorkOrder", null);
                Fline = INIOperation.INIGetStringValue(iniPath, "database", "Fline", null);
                FprocCode = INIOperation.INIGetStringValue(iniPath, "database", "FprocCode", null);
                snType = INIOperation.INIGetStringValue(iniPath, "database", "snType", null);

                InfoType = INIOperation.INIGetStringValue(iniPath, "database", "InfoType", null);
                Signature = INIOperation.INIGetStringValue(iniPath, "database", "Signature", null);
                Fuser = INIOperation.INIGetStringValue(iniPath, "database", "Fuser", null);
                FpcName = INIOperation.INIGetStringValue(iniPath, "database", "FpcName", null);

                TypeName[0] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName1", null);
                TypeName[1] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName2", null);
                TypeName[2] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName3", null);
                TypeName[3] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName4", null);
                TypeName[4] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName5", null);
                TypeName[5] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName6", null);
                TypeName[6] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName7", null);
                TypeName[7] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName8", null);
                TypeName[8] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName9", null);
                TypeName[9] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName10", null);
                TypeName[10] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName11", null);
                TypeName[11] = INIOperation.INIGetStringValue(iniPath, "database", "TypeName12", null);


                XKStep = INIOperation.INIGetStringValue(iniPath, "database", "XKStep", null);
                XKStation = INIOperation.INIGetStringValue(iniPath, "database", "XKStation", null);
                XKUserName = INIOperation.INIGetStringValue(iniPath, "database", "XKUserName", null);
                XKgongdan = INIOperation.INIGetStringValue(iniPath, "database", "XKgongdan", null);

                MesUpLoadPath = INIOperation.INIGetStringValue(iniPath, "database", "MesUpLoadPath", null);
                UpLoadName = INIOperation.INIGetStringValue(iniPath, "database", "UpLoadName", null);
                UpLoadPWD = INIOperation.INIGetStringValue(iniPath, "database", "UpLoadPWD", null);
                UpLoadModel = INIOperation.INIGetStringValue(iniPath, "database", "UpLoadModel", null);
                PicUpLoad = bool.Parse(INIOperation.INIGetStringValue(iniPath, "database", "PicUpLoad", null));


                Threebefore2D = int.Parse(INIOperation.INIGetStringValue(iniPath, "database", "Threebefore2D", null));



                //passwordTmp = INIOperation.INIGetStringValue(iniPath, "passWord", "admin", null);


                pointini1 = INIOperation.INIGetStringValue(iniPath2, "yanzheng", "pointini1", null);
                pointini2 = INIOperation.INIGetStringValue(iniPath2, "yanzheng", "pointini2", null);
                pointini3 = INIOperation.INIGetStringValue(iniPath2, "yanzheng", "pointini3", null);

            }
            catch { }

            if (passwordTmp == null)
            {
                Password = "123";
                try
                {
                    INIOperation.INIWriteValue(iniPath, "passWord", "word", Password);
                }
                catch { }
            }
            else
            {
                Password = passwordTmp;
            }
            if (chekcPasswordTmp == null)
            {
                CheckPassword = "999";
                try
                {
                    INIOperation.INIWriteValue(iniPath, "passWord", "checker", CheckPassword);
                }
                catch { }
            }
            else
            {
                CheckPassword = chekcPasswordTmp;
            }
            int number;
            if (ngImageCountTmp == null || (int.TryParse(ngImageCountTmp, out number) == false))
            {
                NgImageCount = 2000;
                try
                {
                    INIOperation.INIWriteValue(iniPath, "setting", "ngImageCount", NgImageCount.ToString());
                }
                catch { }
            }
            else
            {

                NgImageCount = number;
            }

            int cameraNo;
            if (camearCountTmp == null || (int.TryParse(camearCountTmp, out cameraNo) == false))
            {
                CamearCount = 1;
                try
                {
                    INIOperation.INIWriteValue(iniPath, "setting", "camearCount", CamearCount.ToString());
                }
                catch { }
            }
            else
            {
                CamearCount = cameraNo;
            }

            int ctrlCardNo;
            if (ctrlCardFlagTmp == null || (int.TryParse(ctrlCardFlagTmp, out ctrlCardNo) == false))
            {
                CtrlCardFlag = 0;
                try
                {
                    INIOperation.INIWriteValue(iniPath, "setting", "ctrlCard", CtrlCardFlag.ToString());
                }
                catch { }
            }
            else
            {
                CtrlCardFlag = ctrlCardNo;
            }

            int grabnumber;
            if (grab2DNumTmp == null || (int.TryParse(grab2DNumTmp, out grabnumber) == false))
            {
                Grab2DNum = 1;
                try
                {
                    INIOperation.INIWriteValue(iniPath, "setting", "Grab2DNum", Grab2DNum.ToString());
                }
                catch { }
            }
            else
            {

                Grab2DNum = grabnumber;
            }

            int grabnumber3D;
            if (grab3DNumTmp == null || (int.TryParse(grab3DNumTmp, out grabnumber3D) == false))
            {
                Grab3DNum = 1;
                try
                {
                    INIOperation.INIWriteValue(iniPath, "setting", "Grab3DNum", Grab3DNum.ToString());
                }
                catch { }
            }
            else
            {

                Grab3DNum = grabnumber3D;
            }



            if (cameraFlagTmp == null || (int.TryParse(cameraFlagTmp, out cameraFlag) == false))
            {
                cameraFlag = 0;
                try
                {
                    INIOperation.INIWriteValue(iniPath, "setting", "cameraFlag", cameraFlag.ToString());
                }
                catch { }
            }
            Camera.CameraManger.CameraFlag = cameraFlag;

            if (logionDelayTmp == null || (int.TryParse(logionDelayTmp, out logionDelay) == false))
            {
                logionDelay = 2;
                try
                {
                    INIOperation.INIWriteValue(iniPath, "setting", "logionDelay", logionDelay.ToString());
                }
                catch { }
            }
            if (saveImgDayTmp == null || (int.TryParse(saveImgDayTmp, out savaImageDay) == false))
            {
                SavaImageDay = 30;
                try
                {
                    INIOperation.INIWriteValue(iniPath, "setting", "saveImageDay", SavaImageDay.ToString());
                }
                catch { }
            }

        }
    }
}
