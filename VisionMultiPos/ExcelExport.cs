using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using NPOI.XWPF.UserModel;
using System.Data;
using System.Windows.Forms;

namespace Yoga
{
    public class ExcelExport
    {
        public DataTable dt;    //显示
        public DataTable dt2;    //保存是否ng

    //    public string stroutHead = "38-FL0,40-FL1,42-FL2,39-FL3,37-FL4,36-FL5,35-FL6,34-FL7,33-FL8,32-FL9,31-FL10,30-FL11,29-FL12,28-FL13,3-FL14,2-FL15,6-FL16,8-FL17,10-FL18,12-FL19,5-FL20,1-FL21,4-FL22,7-FL23,9-FL24,11-FL25,41-FD0" +
    //",47-SL0,48-SL1,50-SL2,46-SL3,49-SL4,51-SL5,52-SL6,53-SL7,54-SL8,55-SL9,24-SL10,23-SL11,22-SL12,17-SL13,21-SL14,16-SL15,20-SL16,15-SL17,13-SL18,19-SL19,14-SL20,18-SL21,43-SL22,45-SD0,53-SD1";
        public string stroutHead = "1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23,24,25,26,27" +
    ",28,29,30,31,32,33,34,35,36,37,38,39,40,41,42,43,44,45,46,47,48,49,50,51,52";
        //    public string stroutNormal = "-0.15,-0.1,-0.213,-0.228,-0.35,-0.55,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.3,-0.245,-0.245,-0.1,-0.1,-0.1,-0.1,-0.195,-0.195,-0.1,0.45" +
        //",-0.213,-0.15,-0.15,-0.227,-0.05,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.1,-0.245,-0.245,-0.298,-0.1,-0.1,-0.1,-0.245,-0.213,0.45,1";
        public string stroutNormal = "0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0" +
    ",0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0";


        public int nColumn = IniStatus.ctrlCardFlag;//(56+46)/2 = 51 /// 51 + 3 = 共54 列  
        public ExcelExport(string localFilePath)
        {
            //表头
            dt = new DataTable();
            dt2 = new DataTable();
            DataColumn col1 = new DataColumn("时间", typeof(string));
            DataColumn col2 = new DataColumn("时间", typeof(string));
            dt.Columns.Add(col1);
            dt2.Columns.Add(col2);
            col1 = new DataColumn("条码", typeof(string));
            col2 = new DataColumn("条码", typeof(string));
            dt.Columns.Add(col1);
            dt2.Columns.Add(col2);
            string thestr = stroutHead;
            List<string> listhead = new List<string>(thestr.Split(','));



            for (int i = 0; i < nColumn; i++)
            {
                int j = i + 1;
                //string str = "P" + j.ToString();
                string str = listhead[i];

                col1 = new DataColumn(str, typeof(string));
                col2 = new DataColumn(str, typeof(string));
                dt.Columns.Add(col1);
                dt2.Columns.Add(col2);
            }
            col1 = new DataColumn("判定", typeof(string));
            col2 = new DataColumn("判定", typeof(string));
            dt.Columns.Add(col1);
            dt2.Columns.Add(col2);

            //判断文件是否存在，若存在，读取文件加到dt中
            AddDataByOrigin(localFilePath);


        }
        public void AddData(string strBarcode,string str1,string str2,bool okng)
        {
            DataRow rw1 = dt.NewRow();
            DataRow rw2 = dt2.NewRow();
            rw1["时间"] = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            rw2["时间"] = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            rw1["条码"] = strBarcode;
            rw2["条码"] = strBarcode;

            List<string> listhead = new List<string>(stroutHead.Split(','));

            if (str1!="" && str2!="")
            {
                List<string> list1 = new List<string>(str1.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
                List<string> list2 = new List<string>(str2.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
                List<string> list1temp1 = list1.Take(list1.ToArray().Length / 2).ToList();
                List<string> list1temp2 = list1.Skip(list1.ToArray().Length / 2).Take(list1.ToArray().Length / 2).ToList();
                List<string> list2temp1 = list2.Take(list2.ToArray().Length / 2).ToList();
                List<string> list2temp2 = list2.Skip(list2.ToArray().Length / 2).Take(list2.ToArray().Length / 2).ToList();
                List<string> listResult1 = list1temp1.Concat(list2temp1).ToList<string>();
                List<string> listResult2 = list1temp2.Concat(list2temp2).ToList<string>();

                for (int i = 0; i < nColumn; i++)
                {
                    int j = i + 1;
                    //string str = "P" + j.ToString();
                    string str = listhead[i];

                    rw1[str] = listResult1[i];
                    rw2[str] = listResult2[i];

                }

            }
            else
            {
                for (int i = 0; i < nColumn; i++)
                {
                    int j = i + 1;
                    //string str = "P" + j.ToString();
                    string str = listhead[i];

                    rw1[str] = "00";
                    rw2[str] = "00";

                }
            }




            //bool isNG = listResult2.Contains("1");
            if (okng)
            {
                rw1["判定"] = "OK";
                rw2["判定"] = "OK";
            }
            else
            {
                rw1["判定"] = "NG";
                rw2["判定"] = "NG";
            }


            string strDate = rw1["时间"].ToString().Substring(0, 8);
            if (dt.Rows.Count > 1)
            {
                string strLastDate = dt.Rows[dt.Rows.Count - 1]["时间"].ToString().Substring(0, 8);
                if (strLastDate != strDate)
                {
                    dt.Rows.Clear();
                    dt2.Rows.Clear();
                }
            }


            dt.Rows.Add(rw1);
            dt2.Rows.Add(rw2);
        }
        public void ExportDataToExcel(string localFilePath)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("Sheet1");
            #region 各单元格样式

            ICellStyle styleBig = workbook.CreateCellStyle();
            styleBig.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center; //居中
            styleBig.VerticalAlignment = VerticalAlignment.Center;//垂直居中 
            styleBig.WrapText = true;//自动换行

            IFont fontBig = workbook.CreateFont();
            fontBig.FontHeightInPoints = 14;
            fontBig.FontName = "Calibri";
            fontBig.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;
            styleBig.SetFont(fontBig);

            ICellStyle styleBlack = workbook.CreateCellStyle();
            styleBlack.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center; //居中
            styleBlack.VerticalAlignment = VerticalAlignment.Center;//垂直居中 
            styleBlack.WrapText = false;//自动换行

            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 11;
            font.FontName = "Calibri";
            font.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;
            styleBlack.SetFont(font);

            ICellStyle styleBlue = workbook.CreateCellStyle();
            styleBlue.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center; //居中
            styleBlue.VerticalAlignment = VerticalAlignment.Center;//垂直居中 
            styleBlue.WrapText = true;//自动换行

            // 蓝色字体
            IFont fontBlue = workbook.CreateFont();
            fontBlue.FontHeightInPoints = 11;
            fontBlue.FontName = "Calibri";
            fontBlue.Color = NPOI.HSSF.Util.HSSFColor.Blue.Index;
            styleBlue.SetFont(fontBlue);

            ICellStyle styleRed = workbook.CreateCellStyle();
            styleRed.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center; //居中
            styleRed.VerticalAlignment = VerticalAlignment.Center;//垂直居中 
            styleRed.WrapText = true;//自动换行

            // 红色字体
            IFont fontRed = workbook.CreateFont();
            fontRed.FontHeightInPoints = 11;
            fontRed.Color = NPOI.HSSF.Util.HSSFColor.Red.Index;
            fontRed.FontName = "Calibri";
            styleRed.SetFont(fontRed);
            #endregion

            try
            {
                //首行合并 表格标题
                sheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, dt.Columns.Count - 1));//起始行，结束行，起始列，结束列
                IRow rowName = sheet.CreateRow(0);
                rowName.Height = 30 * 20; //行高
                NPOI.SS.UserModel.ICell cell0 = rowName.CreateCell(0);
                string strName = " 闻泰螺丝浮高检测数据" ;
                cell0.SetCellValue(strName);
                cell0.CellStyle = styleBig;

                //项目标题
                IRow rowHeader = sheet.CreateRow(1);
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    NPOI.SS.UserModel.ICell cell = rowHeader.CreateCell(i);
                    cell.SetCellValue(dt.Columns[i].ColumnName);
                    cell.CellStyle = styleBlack;
                }
                List<string> listnom = new List<string>(stroutNormal.Split(','));

                //标准值
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    IRow rowStdData = sheet.CreateRow(i + 2);
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        NPOI.SS.UserModel.ICell cell = rowStdData.CreateCell(j);
                        if (j == 1)
                        {
                            cell.SetCellValue("标准值");
                        }
                        else if (j > 1 && j < dt.Columns.Count - 1)
                        {
                            //cell.SetCellValue("10"); //StdValue
                            cell.SetCellValue(listnom[j-2]); //StdValue

                        }

                        cell.CellStyle = styleBlack;
                    }
                }

                //数据行
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    IRow rowData = sheet.CreateRow(i + 3);
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        NPOI.SS.UserModel.ICell cell = rowData.CreateCell(j);
                        cell.SetCellValue(dt.Rows[i][j].ToString());
                        if (j > 1 && j < dt.Columns.Count - 1)
                        {
                            if (dt2.Rows[i][j].ToString() == "1")
                            {
                                cell.CellStyle = styleRed; //红色标记
                            }
                            else
                            {
                                cell.CellStyle = styleBlue; //蓝色标记
                            }

                        }
                        else
                        {
                            cell.CellStyle = styleBlack; //黑色标记 
                        }
                    }
                }
                //转为字节数组  
                MemoryStream stream = new MemoryStream();
                workbook.Write(stream);
                var buf = stream.ToArray();

                string folderPath = Path.GetDirectoryName(localFilePath);
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                //保存为Excel文件  
                //using (FileStream fs = new FileStream(localFilePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                //{
                //    fs.Write(buf, 0, buf.Length);
                //    fs.Flush();
                //    //fs.Close();
                //}
                using (FileStream fs = new FileStream(localFilePath, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(buf, 0, buf.Length);
                    fs.Flush();
                    fs.Close();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public void AddDataByOrigin(string localFilePath)
        {
            IWorkbook workbook = new XSSFWorkbook();
            #region 各单元格样式

            ICellStyle styleBig = workbook.CreateCellStyle();
            styleBig.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center; //居中
            styleBig.VerticalAlignment = VerticalAlignment.Center;//垂直居中 
            styleBig.WrapText = true;//自动换行

            IFont fontBig = workbook.CreateFont();
            fontBig.FontHeightInPoints = 14;
            fontBig.FontName = "Calibri";
            fontBig.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;
            styleBig.SetFont(fontBig);

            ICellStyle styleBlack = workbook.CreateCellStyle();
            styleBlack.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center; //居中
            styleBlack.VerticalAlignment = VerticalAlignment.Center;//垂直居中 
            styleBlack.WrapText = false;//自动换行

            IFont font = workbook.CreateFont();
            font.FontHeightInPoints = 11;
            font.FontName = "Calibri";
            font.Color = NPOI.HSSF.Util.HSSFColor.Black.Index;
            styleBlack.SetFont(font);

            ICellStyle styleBlue = workbook.CreateCellStyle();
            styleBlue.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center; //居中
            styleBlue.VerticalAlignment = VerticalAlignment.Center;//垂直居中 
            styleBlue.WrapText = true;//自动换行

            // 蓝色字体
            IFont fontBlue = workbook.CreateFont();
            fontBlue.FontHeightInPoints = 11;
            fontBlue.FontName = "Calibri";
            fontBlue.Color = NPOI.HSSF.Util.HSSFColor.Blue.Index;
            styleBlue.SetFont(fontBlue);

            ICellStyle styleRed = workbook.CreateCellStyle();
            styleRed.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center; //居中
            styleRed.VerticalAlignment = VerticalAlignment.Center;//垂直居中 
            styleRed.WrapText = true;//自动换行

            // 红色字体
            IFont fontRed = workbook.CreateFont();
            fontRed.FontHeightInPoints = 11;
            fontRed.Color = NPOI.HSSF.Util.HSSFColor.Red.Index;
            fontRed.FontName = "Calibri";
            styleRed.SetFont(fontRed);
            #endregion
            if (!File.Exists(localFilePath))
            {
                return;
            }
            //从原文件中获得数据
            ISheet sheet = null;
            FileStream fs = new FileStream(localFilePath, FileMode.Open, FileAccess.Read);
            List<string> listhead = new List<string>(stroutHead.Split(','));

            IWorkbook workbook1 = new XSSFWorkbook(fs);
            sheet = workbook1.GetSheet("Sheet1");
            if (sheet != null)
            {
                int rowCount = sheet.LastRowNum;  //行数

                for (int i = 3; i < rowCount + 1; i++)
                {

                    DataRow rw1 = dt.NewRow();
                    DataRow rw2 = dt2.NewRow();


                    IRow SelectedRow = sheet.GetRow(i);
                    int cellCount = SelectedRow.LastCellNum; //一行最后一个cell的编号 即总的列数

                    NPOI.SS.UserModel.ICell cell0 = SelectedRow.GetCell(0);
                    NPOI.SS.UserModel.ICell cell1 = SelectedRow.GetCell(1);
                    rw1["时间"] = cell0.StringCellValue;
                    rw2["时间"] = cell0.StringCellValue;
                    rw1["条码"] = cell1.StringCellValue;
                    rw2["条码"] = cell1.StringCellValue;


                    //数据
                    for (int k = 2; k < cellCount - 1; k++)
                    {
                        NPOI.SS.UserModel.ICell cell = SelectedRow.GetCell(k);
                        if (cell != null)
                        {
                            string cellValue = cell.StringCellValue;
                            int j = k - 2;
                            //  string str = "P" + j.ToString();
                            string str = listhead[j];
                            rw1[str] = cell.StringCellValue;


                            //if (cell.CellStyle.GetFont(workbook1).Color == NPOI.HSSF.Util.HSSFColor.Red.Index)
                            //{

                            //    rw2[str] = "1";
                            //}
                            //else if (cell.CellStyle.GetFont(workbook1).Color == NPOI.HSSF.Util.HSSFColor.Blue.Index)
                            //{

                            //    rw2[str] = "0";
                            //}
                        }
                    }

                    NPOI.SS.UserModel.ICell cellL = SelectedRow.GetCell(cellCount - 1);

                    rw1["判定"] = cellL.StringCellValue;
                    rw2["判定"] = cellL.StringCellValue;

                    dt.Rows.Add(rw1);
                    dt2.Rows.Add(rw2);
                }


            }
            fs.Close();
        }

    }
}

