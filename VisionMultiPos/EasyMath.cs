using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.IO;
using Yoga.Common;

namespace Yoga
{
   public static  class EasyMath
    {

        [System.Runtime.InteropServices.DllImport("keysp.dll")]
        static extern bool XXY_Convert(double Input_X, double Input_Y, double Input_Theta, ref int Output_X1, ref int Output_X2, ref int Output_Y1, ref int Output_Y2);
        [System.Runtime.InteropServices.DllImport("keysp.dll")]
        static extern bool XXY_ReverseConvert(int Input_X1, int Input_X2, int Input_Y1, ref double Output_X, ref double Output_Y, ref double Output_Theta);
        [System.Runtime.InteropServices.DllImport("keysp.dll")]
        static extern bool XXY_SetOffset(double OffsetX, double OffsetY);
        [System.Runtime.InteropServices.DllImport("keysp.dll")]
        static extern bool XXY_SetParameter(double Lead, double Resolution, double M1A, double M1B, double M2A, double M2B, double M3A, double M3B, double M4A, double M4B);
        public static void pts_to_best_line(out HObject ho_Line, HTuple hv_Rows, HTuple hv_Cols,HTuple hv_ActiveNum, out HTuple hv_Row1, out HTuple hv_Col1, out HTuple hv_Row2,out HTuple hv_Col2)
        {
            // Local iconic variables 
            HObject ho_Contour = null;
            // Local control variables 
            HTuple hv_Length = null, hv_Nr = new HTuple();
            HTuple hv_Nc = new HTuple(), hv_Dist = new HTuple(), hv_Length1 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Line);
            HOperatorSet.GenEmptyObj(out ho_Contour);
            hv_Row1 = 0;
            hv_Col1 = 0;
            hv_Row2 = 0;
            hv_Col2 = 0;
            ho_Line.Dispose();
            HOperatorSet.GenEmptyObj(out ho_Line);
            HOperatorSet.TupleLength(hv_Cols, out hv_Length);

            if ((int)((new HTuple(hv_Length.TupleGreaterEqual(hv_ActiveNum))).TupleAnd(new HTuple(hv_ActiveNum.TupleGreater(
                1)))) != 0)
            {

                ho_Contour.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_Contour, hv_Rows, hv_Cols);
                HOperatorSet.FitLineContourXld(ho_Contour, "tukey", hv_ActiveNum, 0, 5, 2,
                    out hv_Row1, out hv_Col1, out hv_Row2, out hv_Col2, out hv_Nr, out hv_Nc,
                    out hv_Dist);
                HOperatorSet.TupleLength(hv_Dist, out hv_Length1);
                if ((int)(new HTuple(hv_Length1.TupleLess(1))) != 0)
                {
                    ho_Contour.Dispose();

                    return;
                }
                ho_Line.Dispose();
                HOperatorSet.GenContourPolygonXld(out ho_Line, hv_Row1.TupleConcat(hv_Row2),
                    hv_Col1.TupleConcat(hv_Col2));

            }

            ho_Contour.Dispose();

            return;
        }

        //         public static double Pixel2mm = 0.0;
        //         public static HImage hMap = new HImage();
        public static void Init()
        {
            //LoadParameter();
            //XXY2503的
#if !DEBUG
                        //bool bret = XXY_SetParameter(2, 2000, -2505, -3240, -6882, -3880, 1793, 11262.5, -3415.5, -15526);

#endif
        }
        public static  void  CalculateMM2XXY(double X, double Y, double R, ref int x1, ref int x2, ref int  y1)
        {
            int/* x1 = 0, x2 = 0, y1 = 0,*/ y2 = 0;
            XXY_SetOffset(0, 0);
            XXY_Convert(X, Y,R, ref x1, ref x2, ref y1, ref y2);
        }

        public static void ReverseConvert(object sender, EventArgs e)
        {
            //double x = 0, y = 0, theta = 0;
            XXY_SetOffset(0, 0);
            //XXY_ReverseConvert(Convert.ToInt16(TextBox_RM1.Text), Convert.ToInt16(TextBox_RM2.Text), Convert.ToInt16(TextBox_RM3.Text), ref x, ref y, ref theta);
        }

        public static double CaluSideRatio(double w, double h)
        {
            return Math.Sqrt(w * w + h * h);
        }

        public static void  CaluNewXY(double  X, double Y, double w, double h, double theTa,ref double X2,ref  double Y2)
        {
            double Atan = Math.Atan(h/w );
            if (Math.Abs(theTa) > 0.7854)//
                theTa = theTa - Math.PI / 2;
            double sin = Math.Sin(Atan - theTa);
            double cos = Math.Cos(Atan - theTa);
           
            double r= CaluSideRatio(w, h);

            if(w<0.0)
                X2 = Math.Round(X - sin * r, 2);
            else
                X2 =Math.Round( X + sin * r,2);
            if(h<0.0)
                Y2 = Math.Round(Y -cos * r,2);
            else
                Y2 = Math.Round(Y + cos * r, 2);


        }

        //
        public static void CaluDisPoint2SidePoint(double x1, double y1, double theta, double x2, double y2,ref double w, ref double h)
        {
            HObject cross;
            HTuple row, col, dis1,dis2;
            HOperatorSet.GenCrossContourXld(out  cross, x1, y1, 30, theta);
            HOperatorSet.GetContourXld(cross, out row, out col);

            HOperatorSet.DistancePl(x2, y2, row[0], col[0], row[1], col[1], out dis1);//Row方向距离
            HOperatorSet.DistancePl(x2, y2, row[3], col[3], row[4], col[4], out dis2);//Col方向距离

            if (x1 > x2) dis1 = -dis1;
            if (y1 > y2) dis2 = -dis2;

            Util.Notify("dis1:" + dis1.D.ToString("f2") + "dis2:" + dis2.D.ToString("f2"));
//             if (Math.Abs(theta) > 0.7854)
//             {
//                 w = dis1;
//                 h = dis2;
//             }
//             else
            {
                w = dis1;
                h = dis2;
            }
        }
        public static double CaluDisLineToLine(HTuple hv_rowA1, HTuple hv_colA1, HTuple hv_rowA2, HTuple hv_colA2, HTuple hv_rowB1, HTuple hv_colB1, HTuple hv_rowB2, HTuple hv_colB2)
        {
            HTuple distance;
            HOperatorSet.DistancePl((hv_rowA1 + hv_rowA2) / 2.0 , (hv_colA1 + hv_colA2) / 2.0, hv_rowB1, hv_colB1, hv_colA2, hv_colB2, out distance);
            return distance.D;
        }

        public static double CaluDisMultiLineToLine(HTuple hv_rows, HTuple hv_cols,HTuple hv_row1,HTuple hv_col1,HTuple hv_row2, HTuple hv_col2,ref double theta)
        {
            HObject ho_Line;
            HTuple row1, col1, row2, col2;
            HTuple  distances= new HTuple();
            const int  Numbers = 5;
            int   direction = 1;
            try
            {
                if (hv_rows.TupleLength() > 0)
                {
//                     hv_rows.WriteTuple("D:\\新建文件夹\\boRows_" + ncount.ToString()+".tup");
//                     hv_cols.WriteTuple("D:\\新建文件夹\\boCols_" + ncount.ToString()+".tup");
//                     hv_row1.WriteTuple("D:\\新建文件夹\\morow1_" + ncount.ToString() + ".tup");
//                     hv_col1.WriteTuple("D:\\新建文件夹\\mocol1_" + ncount.ToString() + ".tup");
//                     hv_row2.WriteTuple("D:\\新建文件夹\\morow2_" + ncount.ToString() + ".tup");
//                     hv_col2.WriteTuple("D:\\新建文件夹\\mocol2_" + ncount.ToString() + ".tup");

//                     ncount++;

                    int len = hv_rows.Length;
                    int activeNum = (int)len / Numbers;
                    HObject cross;
                    HOperatorSet.GenCrossContourXld(out cross, hv_rows, hv_cols, 36, 0.7853);

                    HObject regionLines;
                    HTuple rows, cols;
                    HOperatorSet.GenRegionLine(out regionLines, hv_row1, hv_col1, hv_row2, hv_col2);
                    HOperatorSet.GetRegionPoints(regionLines, out rows, out cols);
                    regionLines.Dispose();

                    if ((hv_row1 - hv_row2).TupleAbs() > (hv_col1 - hv_col2).TupleAbs())//
                    {
                        if (hv_cols.TupleMean() < cols.TupleMean())//
                        {
                            direction = -1;
                        }
                    }
                    else
                    {
                        if (hv_rows.TupleMean() < rows.TupleMean())//
                        {
                            direction = -1;
                        }
                    }


                    for (int i = 0; i< Numbers; i++)
                    {
                        int count = i * activeNum;
                        HTuple resultRow = new HTuple();
                        HTuple resultCol = new HTuple();
                        HTuple dis;
                        for (int index = 0; index< activeNum; index++)
                        {
                            resultRow =  resultRow.TupleConcat(hv_rows[index + count]);
                            resultCol =  resultCol.TupleConcat(hv_cols[index + count]);
                        }

                        pts_to_best_line(out ho_Line, resultRow, resultCol, activeNum, out row1, out col1, out row2, out col2);
                        HOperatorSet.DistancePl((row1 + row2) / 2, (col1+ col2)/2, hv_row1,hv_col1, hv_row2, hv_col2, out dis);
                        //if (direction < 0)
                        //    dis = -dis;
                       distances = distances.TupleConcat(dis);

                        ho_Line.Dispose();
                        Util.Notify("dis:"+ dis.D.ToString("f3"));
                    }
                    cross.Dispose();

                    if (distances.TupleLength() > 0)
                    {
                        HTuple max = distances.TupleMax();
                        HTuple min = distances.TupleMin();
                        HTuple hOffset = max - min;
                        HTuple angle =0.0;

                        if ((hv_row1-hv_row2).TupleAbs() > (hv_col1-hv_col2).TupleAbs())
                        {
                            HTuple hrow = (hv_rows[len - 1] - hv_rows[0]) / Numbers * 2 * (Numbers * 2 - 2);
                            hrow = hrow.TupleAbs();
                            HOperatorSet.AngleLx(5000, distances[0], 5000 - hrow, distances[Numbers - 1], out angle);
                        }
                        else
                        {
                            HTuple hCol= ((hv_cols[len - 1] - hv_cols[0]) / (Numbers * 2) )* (Numbers * 2 - 2);
                            hCol = hCol.TupleAbs();
                            //HTuple tempDis = distances.TupleAbs();
                            HOperatorSet.AngleLx(distances[0], 5000 - hCol, distances[Numbers - 1], 5000, out angle);
                        }

                        theta = angle.TupleDeg();
                        theta = Math.Round(theta, 3);
                        if (theta>45.00)
                        {
                            theta = (90 - theta);
                            Util.Notify("theta>45度..");
                        }

                        if (direction<0)
                        {
                            theta = -theta;
                            Util.Notify("theta取反..." + theta.ToString("f4"));
                        }


//                         distances = distances.TupleMean();

                        distances = distances[2];

                        if (direction < 0) distances = -distances;

                        Util.Notify("distances:" + distances.D.ToString("f3"));

                        return distances;
                    }
                }

            }
            catch(HalconException ex)
            {
                string s = ex.GetErrorMessage();
            }
            return 0.00;
        }

        public static void LoadParameter()
        {
            //try
            //{
//                 string filePath = Environment.CurrentDirectory + "\\Pixel2mm.tup";
// 
//                 HTuple tup;
//                 HOperatorSet.ReadTuple(filePath, out tup);
//                 if (tup.TupleLength() > 0)
//                 {
//                     Pixel2mm = tup.D;
//                 }
//                 filePath = Environment.CurrentDirectory + "\\map.tif";
//                 hMap.ReadImage(filePath);

            //}
            //catch ()
            //{

            //    Util.Notify("加载标定文件失败!");
            //}
        }
    }
}

