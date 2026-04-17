using System;
using System.Collections;
using System.IO;

namespace Yoga.Common.FileAct
{
    class FileComparer : IComparer
    {
        int IComparer.Compare(Object o1, Object o2)
        {
            FileInfo fi1 = o1 as FileInfo;
            FileInfo fi2 = o2 as FileInfo;
            return fi1.CreationTime.CompareTo(fi2.CreationTime);
        }
    }

  public  class FileManger
    {

        public static void DeleteFile(string fileDirect,int saveDay)
        {
            try
            {
                DateTime nowTime = DateTime.Now;
                DirectoryInfo root = new DirectoryInfo(fileDirect);
                DirectoryInfo[] dics = root.GetDirectories();//获取文件夹

                FileAttributes attr = File.GetAttributes(fileDirect);
                if (attr == FileAttributes.Directory)//判断是不是文件夹
                {
                    foreach (DirectoryInfo file in dics)//遍历文件夹
                    {
                        TimeSpan t = nowTime - file.CreationTime;  //当前时间  减去 文件创建时间
                        int day = t.Days;
                        if (day > saveDay)   //保存的时间 ；  单位：天
                        {
                            Directory.Delete(file.FullName, true);  //删除超过时间的文件夹
                            Util.Notify("删除过期文件" + file.FullName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Util.WriteLog(typeof(FileManger), ex);
                Util.Notify("图像文件删除失败");
            }

        }

        public static  void  DeleteOverflowFile(string path,int maxFileNumber)
        {
            try
            {
                DirectoryInfo di = new DirectoryInfo(path);
                FileInfo[] files = di.GetFiles();


                if (files.Length < maxFileNumber)
                {
                    return;
                }
                FileComparer fc = new FileComparer();
                Array.Sort(files, fc);
                int number = files.Length / 10;
                for (int i = 0; i < number; i++)
                {
                    File.Delete(files[i].FullName);
                }
                File.Delete(files[0].FullName);
                Util.Notify("多余图像被删除");
            }
            catch (Exception ex)
            {
                Util.WriteLog(typeof(FileManger), ex);
                Util.Notify("图像文件删除失败");
            }
        }
    }
}
