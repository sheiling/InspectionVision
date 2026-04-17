using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yoga.ImageControl;
using Yoga.Tools.Matching;
using Yoga.Tools.Metrology;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using Yoga.Tools.FitMark;

namespace Yoga.Tools.Calib9Point
{
    [Serializable]
    /// <summary>
    /// 九点标定工具
    /// </summary>
    public class Calib9PointTool : ToolBase, /*IToolEnable,*/ ICalibration
    {
        #region 字段
        private static string toolType = "九点标定";
        private MatchingTool matchingTool;
        private MetrologyTool metrologyTool;
        private FitMarkTool fitMarkTool;

        /// <summary>
        /// 训练用图像
        /// </summary>
        public HImage TrainImage;
        double minScore = 0.6;

        HHomMat2D homMat2D ;

        HTuple matchingRow = new HTuple();
        HTuple matchingCol = new HTuple();

        HTuple metroRow = new HTuple(), metroCol = new HTuple();

        HTuple realRow = new HTuple();
        HTuple realCol = new HTuple();

        HTuple checkRow = new HTuple();
        HTuple checkCol = new HTuple();
        double errRowMax;
        double errColMax;

        BindingList<PointD> realPoints;
        #endregion
        #region 属性

        public FitMarkTool FitMarkTool
        {
            get
            {
                if (fitMarkTool == null)
                {
                    fitMarkTool = new FitMarkTool(base.settingIndex);
                    fitMarkTool.SetToolName(this.Name + "_" + fitMarkTool.GetToolType());
                }
                return fitMarkTool;
            }
        }

        public MatchingTool MatchingTool
        {
            get
            {
                if (matchingTool == null)
                {
                    matchingTool = new MatchingTool(base.settingIndex);
                    matchingTool.SetToolName(this.Name + "_" + matchingTool.GetToolType());
                }
                return matchingTool;
            }
        }
        public MetrologyTool MetrologyTool
        {
            get
            {
                if (metrologyTool == null)
                {
                    metrologyTool = new MetrologyTool(base.settingIndex);
                    metrologyTool.SetToolName(this.Name + "_" + metrologyTool.GetToolType());
                }
                return metrologyTool;
            }
        }
        public static string ToolType
        {
            get
            {
                return toolType;
            }
        }

        public double MinScore
        {
            get
            {
                return minScore;
            }

            set
            {
                minScore = value;
            }
        }

        public double ErrRowMax
        {
            get
            {
                return errRowMax;
            }

        }

        public double ErrColMax
        {
            get
            {
                return errColMax;
            }
        }

        public BindingList<PointD> RealPoints
        {
            get
            {
                if (realPoints == null)
                {
                    realPoints = new BindingList<PointD>();
                    for (int i = 0; i < 3; i++)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            PointD point = new PointD(j, i);
                            realPoints.Add(point);
                        }

                    }
                }
                return realPoints;
            }

            set
            {
                realPoints = value;
            }
        }
        #endregion

        public Calib9PointTool(int settingIndex)
        {
            base.settingIndex = settingIndex;
            this.IsOk = true;
        }
        public override ToolsSettingUnit GetSettingUnit(HImage image)
        {
            if (settingUnit == null)
            {
                settingUnit = new Calib9PointToolUnit(this);
            }
            return settingUnit;
        }
        public override string GetToolType()
        {
            return toolType;
        }

        public override bool SerializeCheck()
        {
            if (matchingTool == null || matchingTool.SerializeCheck()==false)
            {
                ExceptionText = "匹配工具设置未完成";
                return false;
            }
            if (metrologyTool == null || metrologyTool.SerializeCheck() == false)
            {
                ExceptionText = "圆拟合工具设置未完成";
                return false;
            }
            if (TrainImage == null || TrainImage.IsInitialized() == false)
            {
                ExceptionText = "标定图像未设置";
                return false;
            }
            if (homMat2D == null )
            {
                ExceptionText = "标定未开始";
                return false;
            }
            return true;
        }

        public bool DoCalibration(HImage himage,HWndCtrl viewCtrl)
        {
            metroRow = new HTuple();
            metroCol = new HTuple();

            checkCol = new HTuple();
            checkRow = new HTuple();
            FitMarkTool.Run(himage);
            FitMarkTool.ShowResult(viewCtrl);
            viewCtrl.Repaint();
            return false;
        }

        public bool DoCalibration()
        {
            metroRow = new HTuple();
            metroCol = new HTuple();

            checkCol = new HTuple();
            checkRow = new HTuple();
            MatchingTool.Run(TrainImage);
            MatchingResult result = MatchingTool.MatchingResults;
         
            //个数校验
            if (result.Count != 9)
            {
                ExceptionText = string.Format("标志点查找失败,找到特征{0},要求个数为9", result.Count);
                return false;
            }
            //分数校验
            foreach (var item in result.Score.DArr)
            {
                if (item < MinScore)
                {

                    ExceptionText = string.Format("匹配分数过低,当前分数{0:f2},要求最低分{1}", item, MinScore);
                    return false;
                }
            }
            //排序
            //行序号
            HTuple indices = result.Row.TupleSortIndex();
            HTuple sortRow = result.Row.TupleSort();
            HTuple sortCol;
            HOperatorSet.TupleGenConst(9, 0, out sortCol);
            for (int i = 0; i < 9; i++)
            {
                sortCol[i] = result.Col[(int)indices[i]];
            }
            //列筛选
            HTuple selectCol1 = sortCol.TupleSelect(new HTuple(0, 1, 2));
            HTuple selectCol2 = sortCol.TupleSelect(new HTuple(3, 4, 5));
            HTuple selectCol3 = sortCol.TupleSelect(new HTuple(6, 7, 8));

            HTuple selectRow1 = sortRow.TupleSelect(new HTuple(0, 1, 2));
            HTuple selectRow2 = sortRow.TupleSelect(new HTuple(3, 4, 5));
            HTuple selectRow3 = sortRow.TupleSelect(new HTuple(6, 7, 8));
            //获得排序后的序号
            HTuple indicesCol1 = selectCol1.TupleSortIndex();
            HTuple indicesCol2 = selectCol2.TupleSortIndex();
            HTuple indicesCol3 = selectCol3.TupleSortIndex();
            matchingCol = selectCol1.TupleSort().TupleConcat(selectCol2.TupleSort(), selectCol3.TupleSort());
            HTuple row1 = new HTuple(), row2 = new HTuple(), row3 = new HTuple();
            for (int i = 0; i < 3; i++)
            {
                row1[i] = selectRow1[(int)indicesCol1[i]];
                row2[i] = selectRow2[(int)indicesCol2[i]];
                row3[i] = selectRow3[(int)indicesCol3[i]];
            }
            matchingRow = row1.TupleConcat(row2, row3);
            metrologyTool.SetRefSystem(new HTuple(0, 0, 0));
            metrologyTool.UpdateResults(TrainImage, new HTuple(0, 0, 0));
            
            List<MetrologyResult> resultDataWorldList = metrologyTool.ResultDataWorldList;
            if (resultDataWorldList.Count == 1 && resultDataWorldList[0] is MetrologyResultCircularArc)
            {
                HTuple dat = resultDataWorldList[0].GetData();
                if (dat == null)
                {

                    ExceptionText = string.Format("标志点圆拟合失败,请检查设置");
                    return false;
                }
                HTuple row;
                HTuple col;
                HOperatorSet.TupleGenConst(9, dat[0], out row);
                HOperatorSet.TupleGenConst(9, dat[1], out col);

                HTuple distance;
                HOperatorSet.DistancePp(row, col, matchingRow, matchingCol, out distance);
                HTuple indices1 = distance.TupleSortIndex();
                System.Diagnostics.Debug.WriteLine("参考点序号: " + indices1[0].I.ToString());
                HTuple distanceRow = new HTuple(), distanceCol = new HTuple();
                distanceRow = matchingRow[(int)indices1[0]];
                distanceCol = matchingCol[(int)indices1[0]];
                metrologyTool.SetRefSystem(new HTuple(distanceRow.D, distanceCol.D, 0));

                for (int i = 0; i < 9; i++)
                {
                    metrologyTool.UpdateResults(TrainImage, new HTuple(matchingRow[i].D, matchingCol[i].D, 0));
                    HTuple r1 = metrologyTool.ResultDataWorldList[0].GetData();
                    if (r1 == null)
                    {

                        ExceptionText = string.Format("标志点圆{0}拟合失败,请检查设置", i + 1);
                        return false;
                    }

                    metroRow[i] = r1[0].D;
                    metroCol[i] = r1[1].D;
                }
            }
           
            if (metroRow.Length != 9 || metroCol.Length != 9)
            {
                ExceptionText = string.Format("标志点圆个数异常,当前仅{0}个,请检查设置", metroRow.Length);
                return false;
            }

            HTuple realRow = new HTuple(), realCol = new HTuple();

            for (int i = 0; i < RealPoints.Count; i++)
            {
                realCol[i] = RealPoints[i].X;
                realRow[i] = RealPoints[i].Y;
            }
            if (realCol == null || realRow == null || realRow.Length != 9 || realCol.Length != 9)
            {
                ExceptionText = string.Format("实际坐标值参数异常,请检查设置");
                return false;
            }
            homMat2D = new HHomMat2D();

            //九点的矩阵映射
            homMat2D.VectorToHomMat2d(metroCol, metroRow, realCol, realRow);

            //将九点直接验证结果
            checkCol = homMat2D.AffineTransPoint2d(metroCol, metroRow, out checkRow);
            //获取到行及列方向的误差
            HTuple errRow = (realRow - checkRow).TupleAbs();
            HTuple errCol = (realCol - checkCol).TupleAbs();
            errRowMax = errRow.TupleMax();
            errColMax = errCol.TupleMax();
            return true;
        }
        public void ShowCalibResult(HWndCtrl viewCtrl)
        {
            viewCtrl.ClearList();
            viewCtrl.AddIconicVar(TrainImage);
           // too.RuningFinish = true;
            for (int i = 0; i < metroRow.Length; i++)
            {
                HObject cross;
                HOperatorSet.GenCrossContourXld(out cross, matchingRow[i], matchingCol[i], 20, 0);
                HWndMessage message = new HWndMessage((i + 1).ToString(), (int)metroRow[i].D, (int)metroCol[i].D);
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "blue");
                viewCtrl.AddIconicVar(cross);

                HObject cross1;
                HOperatorSet.GenCrossContourXld(out cross1, metroRow[i], metroCol[i], 20, 0);
                viewCtrl.ChangeGraphicSettings(GraphicsContext.GC_COLOR, "green");
                viewCtrl.AddIconicVar(cross1);
                viewCtrl.AddIconicVar(message);
            }
            if (metroRow.Length != 9)
            {
                metrologyTool.ShowResult(viewCtrl);
            }

            viewCtrl.Repaint();
        }

        public DataTable GetResultDT()
        {
            if (metroCol == null || metroCol.Length != 9 ||
                metroRow == null || metroRow.Length != 9 ||
                checkCol == null || checkCol.Length != 9 ||
                checkRow == null || checkRow.Length != 9
                )
            {
                return null;
            }
            DataTable dtResult = new DataTable();
            dtResult.Columns.Add("像素X", typeof(string));
            dtResult.Columns.Add("像素Y", typeof(string));
            dtResult.Columns.Add("实际X", typeof(string));
            dtResult.Columns.Add("实际Y", typeof(string));

            dtResult.Columns.Add("计算X", typeof(string));
            dtResult.Columns.Add("计算Y", typeof(string));
            for (int i = 0; i < checkRow.Length; i++)
            {
                DataRow dr = dtResult.NewRow();
                dr["像素X"] = metroCol[i].D.ToString(); //通过名称赋值
                dr["像素Y"] = metroRow[i].D.ToString();

                dr["实际X"] = RealPoints[i].X.ToString();
                dr["实际Y"] = RealPoints[i].Y.ToString();

                dr["计算X"] = checkCol[i].D.ToString();
                dr["计算Y"] = checkRow[i].D.ToString();
                dtResult.Rows.Add(dr);
            }

            return dtResult;
        }
        public override void ShowResult(HWndCtrl viewCtrl)
        {
            if (RuningFinish == false)
            {
                return;
            }
            ;
        }


        public void ImagePointsToWorldPlane(HTuple px, HTuple py, out HTuple rx, out HTuple ry)
        {
            rx = null;
            ry = null;
            if (homMat2D == null)
            {
                return;
            }
            rx = homMat2D.AffineTransPoint2d(px, py, out ry);
        }

        public override void SetTrainingImage(HImage image)
        {
            TrainImage = image;
        }
    }
}
