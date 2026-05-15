using System;
using System.Collections;
using HalconDotNet;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Drawing;

namespace Yoga.ImageControl
{
    /// <summary>
    ///halcon窗体控制类
    /// </summary>
    public class HWndCtrl
    {  
        /// <summary> 
        /// 最大显示图形个数
        /// </summary>
        private const int MAX_NUM_OBJ_LIST = 800;

        private bool mousePressed = false;

        private bool isShowCross = false;
        private bool isShowMessage = true;
        private double startX, startY;
        private bool inMeasureLine;
        /// <summary>HALCON window</summary>
        private HWindowControl viewPort;

        private ContextMenuStrip /**/        hv_MenuStrip;                                    //右键菜单控件
        // 窗体控件右键菜单内容
        ToolStripMenuItem fit_strip;

        ToolStripMenuItem fit_showImageOnly;
        ToolStripMenuItem mapImageOnly;

        ToolStripMenuItem openImg_strip;

        ToolStripMenuItem saveImg_strip;
        ToolStripMenuItem saveWindow_strip;

        ToolStripMenuItem showCross_shrip;

        ToolStripMenuItem showMessage_strip;
        ToolStripMenuItem measureLine_strip;
        /// <summary>
        /// Instance of ROIController, which manages ROI interaction
        /// </summary>
        private ROIController roiManager;
        private string backguoundColor = "black";
        /// <summary>
        /// 显示模式
        /// </summary>
        private ShowMode showMode;

        private ResultShow resultShow = ResultShow.处理后;
        /* Basic parameters, like dimension of window and displayed image part */
        private int windowWidth;
        private int windowHeight;
        private int imageWidth = 0;
        private int imageHeight = 0;


        private double ImgRow1, ImgCol1, ImgRow2, ImgCol2;


        // 设定图像的窗口显示部分
        private int zoom_beginRow, zoom_beginCol, zoom_endRow, zoom_endCol;
        // 获取图像的当前显示部分
        private int current_beginRow, current_beginCol, current_endRow, current_endCol;

        /// <summary>
        /// 鼠标位置图片状态信息
        /// </summary>
        public string MousePosMessage { get; private set; }

        public int WindowWidth
        {
            get
            {
                return windowWidth;
            }

        }

        public int WindowHeight
        {
            get
            {
                return windowHeight;
            }
        }

        public ResultShow ResultShow
        {
            get
            {
                return resultShow;
            }

            set
            {
                resultShow = value;
                Repaint();
            }
        }

        public int ImageWidth
        {
            get
            {
                return imageWidth;
            }
        }

        public int ImageHeight
        {
            get
            {
                return imageHeight;
            }
        }

        public double ZoomWndFactor
        {
            get
            {
                return zoomWndFactor;
            }

            private set
            {

                zoomWndFactor = value;
            }
        }

        public event EventHandler<ViewEventArgs> NotifyIconEvent;
        public event EventHandler<MouseDbdownEventArgs> ImageDoubleClickEvent;

        private double zoomWndFactor;

        /// <summary> 
        /// Halcon图像窗口的显示对象集合,
        /// 超过了最大显示个数则起始位置图像会被移除显示列表
        /// </summary>
        private List<HObjectEntry> HObjList;

        /// <summary>
        /// Instance that describes the graphical context for the
        /// HALCON window. According on the graphical settings
        /// attached to each HALCON object, this graphical context list 
        /// is updated constantly.
        /// </summary>
        private GraphicsContext mGC;


        /// <summary> 
        /// Initializes the image dimension, mouse delegation, and the 
        /// graphical context setup of the instance.
        /// </summary>
        /// <param name="view"> HALCON window </param>
        public HWndCtrl(HWindowControl view)
        {
            viewPort = view;
            windowWidth = viewPort.Size.Width;
            windowHeight = viewPort.Size.Height;

            ZoomWndFactor = (double)imageWidth / viewPort.Width;

            showMode = ShowMode.IncludeROI;

            viewPort.HMouseUp += new HalconDotNet.HMouseEventHandler(this.mouseUp);
            viewPort.HMouseDown += new HalconDotNet.HMouseEventHandler(this.mouseDown);
            viewPort.HMouseMove += new HalconDotNet.HMouseEventHandler(this.mouseMoved);
            //新添加滚轮事件
            viewPort.HMouseWheel += new HalconDotNet.HMouseEventHandler(this.mouseWheel);
            viewPort.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.mouseDoubleClick);


            // graphical stack 
            HObjList = new List<HObjectEntry>();
            mGC = new GraphicsContext();

            fit_strip = new ToolStripMenuItem("适应窗口");
            fit_strip.Click += new EventHandler((s, e) => DispImageFit());
            //fit_strip.Font = new System.Drawing.Font("微软雅黑", 10);

            fit_showImageOnly = new ToolStripMenuItem("显示原图/所有");
            fit_showImageOnly.Click += new EventHandler((s, e) => ShowImageOnly());

            mapImageOnly = new ToolStripMenuItem("校正/显示图像");
            mapImageOnly.Click += new EventHandler((s, e) => MapedImageOnly());

            openImg_strip = new ToolStripMenuItem("打开图像");
            openImg_strip.Click += new EventHandler((s, e) => OpenImage());

            //openImg_strip.Font = new System.Drawing.Font("微软雅黑", 10);

            saveImg_strip = new ToolStripMenuItem("保存原始图像");
            saveImg_strip.Click += new EventHandler((s, e) => SaveImage());

            saveWindow_strip = new ToolStripMenuItem("截图另存");
            saveWindow_strip.Click += new EventHandler((s, e) => SaveWindowDump());


            showCross_shrip = new ToolStripMenuItem("显示/隐藏十字");
            showCross_shrip.Click += new EventHandler((s, e) => ShowCross());


            showMessage_strip = new ToolStripMenuItem("显示/隐藏文字");
            showMessage_strip.Click += new EventHandler((s, e) => ShowMessage());

            measureLine_strip = new ToolStripMenuItem("距离测量");
            measureLine_strip.Click += MeasureLine_strip_Click;
            hv_MenuStrip = new ContextMenuStrip();
            hv_MenuStrip.Items.Add(fit_strip);
            hv_MenuStrip.Items.Add(new ToolStripSeparator());

            hv_MenuStrip.Font = new System.Drawing.Font("微软雅黑", 10);
            hv_MenuStrip.Items.Add(fit_showImageOnly);

            hv_MenuStrip.Items.Add(showCross_shrip);
            hv_MenuStrip.Items.Add(showMessage_strip);
            hv_MenuStrip.Items.Add(new ToolStripSeparator());

            hv_MenuStrip.Items.Add(openImg_strip);
            hv_MenuStrip.Items.Add(saveImg_strip);
            hv_MenuStrip.Items.Add(saveWindow_strip);
            hv_MenuStrip.Items.Add(new ToolStripSeparator());

            hv_MenuStrip.Items.Add(measureLine_strip);

            viewPort.ContextMenuStrip = hv_MenuStrip;


            //m_CtrlHStatusLabelCtrl.BringToFront();
            //viewPort.ResumeLayout(false);
            //viewPort.PerformLayout();
            //HOperatorSet.SetSystem("filename_encoding", "utf8");
             
        }

        private void mouseDoubleClick(object sender, MouseEventArgs e)
        {
          //Yoga.Common.Util.Notify("mouseDoubleClick");
        }

        private void ShowImageOnly()
        {
            if (ResultShow == ResultShow.原图)
            {
                ResultShow = ResultShow.处理后;
            }
            else
            {
                ResultShow = ResultShow.原图;
            }
        }

        HImage hMap = new HImage();
        private void MapedImageOnly()
        {
            if(hMap.IsInitialized())
            {

            }
            else
            {
                string filePath = Environment.CurrentDirectory + "\\map.tif";
                hMap.ReadImage(filePath);
                HImage hv_image = HObjList[0].HObj as HImage;
                HImage img = hv_image.MapImage(hMap);

               ClearList();
               ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
               AddIconicVar(img);
               Repaint();
            }
        }

        public HImage DumpWindows()
        {
            return viewPort.HalconWindow.DumpWindowImage();
        }

        public void DrawPoint(out double x, out double y)
        {
            viewPort.Focus();
            HWndMessage message = new HWndMessage("鼠标左键点击点位置,鼠标右键完成。", 20, 20, 20, "green");
            message.DispMessage(viewPort.HalconWindow, "window", 1);

            inMeasureLine = true;
            viewPort.ContextMenuStrip = null;

            //获取当前显示信息
            HTuple hv_Red = null, hv_Green = null, hv_Blue = null;
            int hv_lineWidth;
            HWindow window = viewPort.HalconWindow;
            window.GetRgb(out hv_Red, out hv_Green, out hv_Blue);

            hv_lineWidth = (int)window.GetLineWidth();
            string hv_Draw = window.GetDraw();
            window.SetLineWidth(1);//设置线宽
            window.SetLineStyle(new HTuple());
            window.SetColor("green");//画点的颜色

            window.DrawPoint(out y, out x);
            //恢复窗口显示信息
            window.SetRgb(hv_Red, hv_Green, hv_Blue);
            window.SetLineWidth(hv_lineWidth);
            window.SetDraw(hv_Draw);

            viewPort.ContextMenuStrip = hv_MenuStrip;
            inMeasureLine = false;
            Repaint();
        }
        private void MeasureLine_strip_Click(object sender, EventArgs e)
        {
            viewPort.Focus();
            HWndMessage message = new HWndMessage("鼠标点击两个位置后,单击鼠标右键完成。", 20, 20, 20, "green");
            message.DispMessage(viewPort.HalconWindow, "window", 1);
            inMeasureLine = true;
            viewPort.ContextMenuStrip = null;
            double r1, c1, r2, c2;
            HTuple dd;

            //获取当前显示信息
            HTuple hv_Red = null, hv_Green = null, hv_Blue = null;
            int hv_lineWidth;
            HWindow window = viewPort.HalconWindow;
            window.GetRgb(out hv_Red, out hv_Green, out hv_Blue);

            hv_lineWidth = (int)window.GetLineWidth();
            string hv_Draw = window.GetDraw();
            window.SetLineWidth(1);//设置线宽
            window.SetLineStyle(new HTuple());
            window.SetColor("green");//画点的颜色

            window.DrawLine(out r1, out c1, out r2, out c2);
            window.DispLine(r1, c1, r2, c2);
            //恢复窗口显示信息
            window.SetRgb(hv_Red, hv_Green, hv_Blue);
            window.SetLineWidth(hv_lineWidth);
            window.SetDraw(hv_Draw);


            HOperatorSet.DistancePp(r1, c1, r2, c2, out dd);
            double dr = Math.Abs(r2 - r1);
            double dc = Math.Abs(c2 - c1);
            MessageBox.Show(string.Format("直线距离{0:f2}px\rx轴距离{1:f2}px\ry轴距离{2:f2}px", dd.D, dc, dr), "结果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //hv_MenuStrip.Visible = true;
            viewPort.ContextMenuStrip = hv_MenuStrip;
            inMeasureLine = false;
            Repaint();
        }

        private void ShowMessage()
        {
            isShowMessage = !isShowMessage;
            //if (openImageFileDialog.ShowDialog() == DialogResult.OK)
            //{
            //    string file = openImageFileDialog.FileName;
            //}

            //    HImage img = 
            //ClearList();
            //ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
            //AddIconicVar(CurrentImgArrary[currentSettingIndex - 1]);

            Repaint();
        }

        private void ShowCross()
        {
            isShowCross = !isShowCross;
            Repaint();
        }

        private void DispImageFit()
        {
            ResetWindow();
            Repaint();
            
        }

        private void SaveWindowDump()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG图像|*.png|所有文件|*.*";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (String.IsNullOrEmpty(sfd.FileName))
                    return;

                //截取窗口图
                HOperatorSet.DumpWindow(viewPort.HalconWindow, "png best", sfd.FileName);
            }
        }

        private void OpenImage()
        {
            OpenFileDialog sfd = new OpenFileDialog();
            sfd.Filter = "图像文件 |*.bmp;*.png;*.tif;*.jpg|all files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (String.IsNullOrEmpty(sfd.FileName))
                {
                    return;
                }
                string file = sfd.FileName;
                HImage img = new HImage(file);

                ClearList();
                ChangeGraphicSettings(GraphicsContext.GC_LINESTYLE, new HTuple());
                AddIconicVar(img);
                Repaint();

            }
        }
        private void SaveImage()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "BMP图像|*.bmp|TIF图像|*.tif|所有文件|*.*";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (String.IsNullOrEmpty(sfd.FileName))
                {
                    return;
                }
                if (HObjList == null || HObjList.Count < 1)
                {
                    return;
                }
                HImage hv_image = HObjList[0].HObj as HImage;
                if (hv_image != null && hv_image.IsInitialized())
                {
                    if(sfd.FilterIndex==2)
                    {
                        HOperatorSet.WriteImage(hv_image, "tiff", 0, sfd.FileName);

                    }
                    else
                    {
                        HOperatorSet.WriteImage(hv_image, "bmp", 0, sfd.FileName);

                    }
                }

            }
        }

        private void TriggerNotifyIconEvent(ViewEventArgs e)
        {
            if (NotifyIconEvent != null)
            {
                NotifyIconEvent(this, e);
            }
        }

        private void mouseWheel(object sender, HMouseEventArgs e)
        {
            if (inMeasureLine)
            {
                return;
            }
            double Row, Column;
            int Button;
            try
            {
                viewPort.HalconWindow.GetMpositionSubPix(out Row, out Column, out Button);
            }
            catch (HalconException)
            {
                return;
            }

            double mode = 1;
            if (e.Delta > 0)
            {
                mode = 1;
            }
            else
            {
                mode = -1;
            }
            DispImageZoom(mode, Row, Column);
        }


        /// <summary>
        /// 注册窗体的ROI控制类
        /// </summary>
        /// <param name="rC"> 
        /// Controller that manages interactive ROIs for the HALCON window 
        /// </param>
        public void useROIController(ROIController rC)
        {
            roiManager = rC;
            rC.setViewController(this);
        }


        /// <summary>
        /// 设置是否显示roi
        /// </summary>
        /// <param name="mode"></param>
        public void SetDispLevel(ShowMode mode)
        {
            showMode = mode;
        }

        /****************************************************************************/
        /*                          graphical element                               */
        /****************************************************************************/
        private void zoomImage(double x, double y, double scale)
        {
            double lengthC, lengthR;
            double percentC, percentR;
            int lenC, lenR;

            percentC = (x - ImgCol1) / (ImgCol2 - ImgCol1);
            percentR = (y - ImgRow1) / (ImgRow2 - ImgRow1);

            lengthC = (ImgCol2 - ImgCol1) * scale;
            lengthR = (ImgRow2 - ImgRow1) * scale;

            ImgCol1 = x - lengthC * percentC;
            ImgCol2 = x + lengthC * (1 - percentC);

            ImgRow1 = y - lengthR * percentR;
            ImgRow2 = y + lengthR * (1 - percentR);

            lenC = (int)Math.Round(lengthC);
            lenR = (int)Math.Round(lengthR);

            System.Drawing.Rectangle rect = viewPort.ImagePart;
            rect.X = (int)Math.Round(ImgCol1);
            rect.Y = (int)Math.Round(ImgRow1);
            rect.Width = (lenC > 0) ? lenC : 1;
            rect.Height = (lenR > 0) ? lenR : 1;
            viewPort.ImagePart = rect;
            ZoomWndFactor *= scale;
            Repaint();
        }
        void DispImageZoom(double mode, double Mouse_row, double Mouse_col)
        {
            try
            {
                viewPort.HalconWindow.GetPart(out current_beginRow, out current_beginCol, out current_endRow, out current_endCol);
            }
            catch
            {
                return;
            }

            if (mode > 0)                 // 放大图像
            {
                zoom_beginRow = (int)(current_beginRow + (Mouse_row - current_beginRow) * 0.300d);
                zoom_beginCol = (int)(current_beginCol + (Mouse_col - current_beginCol) * 0.300d);
                zoom_endRow = (int)(current_endRow - (current_endRow - Mouse_row) * 0.300d);
                zoom_endCol = (int)(current_endCol - (current_endCol - Mouse_col) * 0.300d);
            }
            else                // 缩小图像
            {
                zoom_beginRow = (int)(Mouse_row - (Mouse_row - current_beginRow) / 0.700d);
                zoom_beginCol = (int)(Mouse_col - (Mouse_col - current_beginCol) / 0.700d);
                zoom_endRow = (int)(Mouse_row + (current_endRow - Mouse_row) / 0.700d);
                zoom_endCol = (int)(Mouse_col + (current_endCol - Mouse_col) / 0.700d);
            }

            try
            {
                int hw_width, hw_height;
                hw_width = viewPort.WindowSize.Width;
                hw_height = viewPort.WindowSize.Height;

                bool _isOutOfArea = true;
                bool _isOutOfSize = true;
                bool _isOutOfPixel = true;  //避免像素过大

                _isOutOfArea = zoom_beginRow >= imageHeight || zoom_endRow <= 0 || zoom_beginCol >= imageWidth || zoom_endCol < 0;
                _isOutOfSize = (zoom_endRow - zoom_beginRow) > imageHeight * 20 || (zoom_endCol - zoom_beginCol) > imageWidth * 20;
                _isOutOfPixel = hw_height / (zoom_endRow - zoom_beginRow) > 500 || hw_width / (zoom_endCol - zoom_beginCol) > 500;

                if (_isOutOfArea || _isOutOfSize || _isOutOfPixel)
                {
                    return;
                }

                //viewPort.HalconWindow.ClearWindow();

                viewPort.HalconWindow.SetPaint(new HTuple("default"));
                //              保持图像显示比例
                viewPort.HalconWindow.SetPart(zoom_beginRow, zoom_beginCol, zoom_endRow, zoom_beginCol + (zoom_endRow - zoom_beginRow) * hw_width / hw_height);

                int w = (zoom_endRow - zoom_beginRow) * hw_width / hw_height;
                int w0 = current_endCol - current_beginCol;
                double scale = (double)w / w0;
                ZoomWndFactor *= scale;
                Repaint();

            }
            catch         //ex.Message;
            {
                //DispImageFit();
            }
        }
        /// <summary>
        /// Scales the HALCON window according to the value scale
        /// </summary>
        public void scaleWindow(double scale)
        {
            ImgRow1 = 0;
            ImgCol1 = 0;

            ImgRow2 = imageHeight;
            ImgCol2 = imageWidth;

            viewPort.Width = (int)(ImgCol2 * scale);
            viewPort.Height = (int)(ImgRow2 * scale);

            ZoomWndFactor = ((double)imageWidth / viewPort.Width);
        }

        /// <summary>
        /// Recalculates the image-window-factor, which needs to be added to 
        /// the scale factor for zooming an image. This way the zoom gets 
        /// adjusted to the window-image relation, expressed by the equation 
        /// imageWidth/viewPort.Width.
        /// </summary>
        public void setZoomWndFactor()
        {
            ZoomWndFactor = ((double)imageWidth / viewPort.Width);
        }

        /// <summary>
        /// Sets the image-window-factor to the value zoomF
        /// </summary>
        public void setZoomWndFactor(double zoomF)
        {
            ZoomWndFactor = zoomF;
        }

        /*******************************************************************/
        private void moveImage(double motionX, double motionY)
        {
            viewPort.HalconWindow.GetPart(out current_beginRow, out current_beginCol, out current_endRow, out current_endCol);

            ImgRow1 = current_beginRow - (int)motionY;
            ImgRow2 = current_endRow - (int)motionY;

            ImgCol1 = current_beginCol - (int)motionX;
            ImgCol2 = current_endCol - (int)motionX;

            viewPort.HalconWindow.SetPart((int)ImgRow1, (int)ImgCol1,
                (int)ImgRow2, (int)ImgCol2);
            Repaint();
        }


        /// <summary>
        /// Resets all parameters that concern the HALCON window display 
        /// setup to their initial values and clears the ROI list.
        /// </summary>
        public void ResetAll()
        {
            ImgRow1 = 0;
            ImgCol1 = 0;
            ImgRow2 = imageHeight;
            ImgCol2 = imageWidth;

            ZoomWndFactor = (double)imageWidth / viewPort.Width;

            System.Drawing.Rectangle rect = viewPort.ImagePart;
            rect.X = (int)ImgCol1;
            rect.Y = (int)ImgRow1;
            rect.Width = imageWidth;
            rect.Height = imageHeight;
            viewPort.ImagePart = rect;


            if (roiManager != null)
                roiManager.Reset();
        }
        /// <summary>
        /// 窗口图像显示区域重置,不刷新图像
        /// </summary>
		public void ResetWindow()
        {
            if (imageHeight == 0)
            {
                return;
            }
            //判断行缩放还是列缩放
            double scaleC = (double)imageWidth / viewPort.Width;
            double scaleR = (double)imageHeight / viewPort.Height;

            double w, h;
            if (scaleC < scaleR)
            {

                h = viewPort.Height * scaleR;
                w = viewPort.Width * scaleR;
                ImgRow1 = 0;
                ImgCol1 = (imageWidth - w) / 2.0;
            }
            else
            {
                h = viewPort.Height * scaleC;
                w = viewPort.Width * scaleC;

                ImgRow1 = (imageHeight - h) / 2.0;
                ImgCol1 = 0;

            }

            ImgRow2 = ImgRow1 + h - 1;
            ImgCol2 = ImgCol1 + w - 1;

            ZoomWndFactor = w / viewPort.Width;
            viewPort.HalconWindow.SetPart((int)ImgRow1, (int)ImgCol1, (int)ImgRow2, (int)ImgCol2);
        }


        /*************************************************************************/
        /*      			 Event handling for mouse	   	                     */
        /*************************************************************************/


        [DllImport("kernel32.dll",CallingConvention = CallingConvention.Winapi)]
        extern static int GetTickCount();
        int st = GetTickCount();
        private void mouseDown(object sender, HalconDotNet.HMouseEventArgs e)
        {
            Rectangle rt = imageWidth > 0 ? new Rectangle(0, 0, imageWidth/10, ImageHeight / 10) : new Rectangle(0, 0, 50, 50);
            Rectangle rtCenter = imageWidth > 0 ? new Rectangle(imageWidth/2-300, ImageHeight/2-300, 600, 600) : new Rectangle(WindowWidth/2-100, WindowHeight/2-100, 200, 200);

            if (rt.Contains(new Point((int)e.X,(int)e.Y)) /*|| rtCenter.Contains(new Point((int)e.X, (int)e.Y))*/)
            {
                int et = GetTickCount();
                long totaltime = et - st;
                if (totaltime > 500)
                {
                    st = et;

                    if (null != ImageDoubleClickEvent)
                    {

                        //Yoga.Common.Util.Notify("aaaa");
                        return;
                    }
                }
                else
                {
                    if (rt.Contains(new Point((int)e.X, (int)e.Y)))
                    {
                         if (null != ImageDoubleClickEvent)
                         ImageDoubleClickEvent(this, new MouseDbdownEventArgs(0));
                    }
                    //if (rtCenter.Contains(new Point((int)e.X, (int)e.Y)))
                    //{
                    //    if (null != ImageDoubleClickEvent)
                    //     ImageDoubleClickEvent(this, new MouseDbdownEventArgs(1));
                    //}
                    return;
                }
            }

            if (inMeasureLine)
            {
                return;
            }
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            mousePressed = true;
            int state;
            double x, y;
            try
            {
                viewPort.HalconWindow.GetMpositionSubPix(out y, out x, out state);
            }
            catch (HalconException)
            {
                return;
            }
            int activeROIidx = -1;

            if (roiManager != null && (showMode == ShowMode.IncludeROI))
            {
                activeROIidx = roiManager.MouseDownAction(x, y);
            }

            if (activeROIidx == -1)
            {
                startX = x;
                startY = y;
            }

        }

        /*******************************************************************/
        private void mouseUp(object sender, HalconDotNet.HMouseEventArgs e)
        {
            if (inMeasureLine)
            {
                return;
            }
            mousePressed = false;

            if (roiManager != null
                && (roiManager.ActiveRoiIdx != -1)
                && (showMode == ShowMode.IncludeROI))
            {
                roiManager.TiggerROINotifyEvent(new ViewEventArgs(ViewMessage.UpdateROI));
            }
        }

        /*******************************************************************/
        private void mouseMoved(object sender, HMouseEventArgs e)
        {
            //
            if (inMeasureLine)
            {
                return;
            }
            //if(!mousePressed)
            //{ return; }
            double motionX, motionY;
            if (HObjList.Count < 1 || HObjList[0].HObj == null || (HObjList[0].HObj is HImage) == false)
            {
                return;
            }

            double currX, currY;
            int state;
            try
            {
                viewPort.HalconWindow.GetMpositionSubPix(out currY, out currX, out state);
                HImage hv_image = HObjList[0].HObj as HImage;
                //Common.Util.Notify("1");
                string str_value = "";
                string str_position = "";
                bool _isXOut = true, _isYOut = true;
                int channel_count;
                string str_imgSize = string.Format("{0}*{1}", imageWidth, imageHeight );
                channel_count = hv_image.CountChannels();

                str_position = string.Format("|{0:F0}*{1:F0}", currX,currY );
                _isXOut = (currX < 0 || currX >= imageWidth);
                _isYOut = (currY < 0 || currY >= imageHeight);

                if (!_isXOut && !_isYOut)
                {
                    if ((int)channel_count == 1)
                    {
                        double grayVal;
                        grayVal = hv_image.GetGrayval((int)currY, (int)currX);
                        //str_value = String.Format("|{0}", grayVal);
                        str_value = "/" + grayVal.ToString("f3");


                    }
                    else if ((int)channel_count == 3)
                    {
                        double grayValRed, grayValGreen, grayValBlue;

                        HImage _RedChannel, _GreenChannel, _BlueChannel;

                        _RedChannel = hv_image.AccessChannel(1);
                        _GreenChannel = hv_image.AccessChannel(2);
                        _BlueChannel = hv_image.AccessChannel(3);

                        grayValRed = _RedChannel.GetGrayval((int)currY, (int)currX);
                        grayValGreen = _GreenChannel.GetGrayval((int)currY, (int)currX);
                        grayValBlue = _BlueChannel.GetGrayval((int)currY, (int)currX);
                        str_value = String.Format("| R:{0}, G:{1}, B:{2})", grayValRed, grayValGreen, grayValBlue);
                    }
                    else
                    {
                        str_value = "";
                    }
                }
                MousePosMessage = str_position + str_value;
                TriggerNotifyIconEvent(new ViewEventArgs(ViewMessage.MouseMove));
                if (!mousePressed)
                    return;
                if (roiManager != null &&
                    (roiManager.ActiveRoiIdx != -1) && (showMode == ShowMode.IncludeROI))
                {
                    roiManager.MouseMoveAction(currX, currY);
                }
                else
                {
                    //qDebug()<<"xx.D():"<<xx.;
                    motionX = ((currX - startX));
                    motionY = ((currY - startY));

                    if (((int)motionX != 0) || ((int)motionY != 0))
                    {
                        moveImage(motionX, motionY);
                        startX = currX - motionX;
                        startY = currY - motionY;
                    }
                }
            }
            catch (HOperatorException  ex)
            {
                string s = ex.Message;
                return;
            }
        }

        /// <summary>
        ///控件图像对象刷新
        /// </summary>
        public void Repaint()
        {
            repaint(viewPort.HalconWindow);
        }

        /// <summary>
        /// 重绘halcon窗口
        /// </summary>
        private void repaint(HWindow window)
        {
            int count = HObjList.Count;
            if (window.IsInitialized() == false)
            {
                return;
            }
            
            HObjectEntry entry;
            //关闭显示刷新
            HSystem.SetSystem("flush_graphic", "false");
            //窗体图像清空
            window.ClearWindow();
            mGC.stateOfSettings.Clear();
            try
            {
                for (int i = 0; i < count; i++)
                {
                    if (ResultShow == ResultShow.原图 && i > 0)
                    {
                        break;
                    }
                    entry = HObjList[i];

                    if (entry.HObj != null && entry.HObj.IsInitialized())
                    {
                        mGC.ApplyContext(window, entry.gContext);
                        window.DispObj(entry.HObj);
                    }
                    else if (entry.Message != null && isShowMessage)
                    {
                        entry.Message.DispMessage(window, "image", ((double)imageWidth / (double)(viewPort.Width)) / ZoomWndFactor);
                    }
                }
            }
            catch (HOperatorException)
            {; }
            int scale = (int)((double)(viewPort.Width) * ZoomWndFactor);

            if (roiManager != null && (showMode == ShowMode.IncludeROI))
                roiManager.PaintData(window, scale);

            HSystem.SetSystem("flush_graphic", "true");
            if (isShowCross)
            {
                //获取当前显示信息
                HTuple hv_Red = null, hv_Green = null, hv_Blue = null;
                int hv_lineWidth;

                window.GetRgb(out hv_Red, out hv_Green, out hv_Blue);

                hv_lineWidth = (int)window.GetLineWidth();
                string hv_Draw = window.GetDraw();
                window.SetLineWidth(1);//设置线宽
                window.SetLineStyle(new HTuple());
                window.SetColor("green");//十字架显示颜色
                double CrossCol = (double)imageWidth / 2.0, CrossRow = (double)imageHeight / 2.0;
                double borderWidth = (double)imageWidth / 50.0;
                CrossCol = (double)imageWidth / 2.0;
                CrossRow = (double)imageHeight / 2.0;
                //竖线1
                //window.DispLine(0, CrossCol, CrossRow - 50, CrossCol);

                //window.DispLine(CrossRow + 50, CrossCol, imageHeight, CrossCol);

                window.DispPolygon(new HTuple(0, CrossRow - 50), new HTuple(CrossCol, CrossCol));
                window.DispPolygon(new HTuple(CrossRow + 50, ImageHeight), new HTuple(CrossCol, CrossCol));


                //中心点
                window.DispPolygon(new HTuple(CrossRow - 2, CrossRow + 2), new HTuple(CrossCol, CrossCol));
                window.DispPolygon(new HTuple(CrossRow, CrossRow), new HTuple(CrossCol - 2, CrossCol + 2));

                //横线

                window.DispPolygon(new HTuple(CrossRow, CrossRow), new HTuple(0, CrossCol - 50));
                window.DispPolygon(new HTuple(CrossRow, CrossRow), new HTuple(CrossCol + 50, ImageWidth));


                //window.DispLine(CrossRow, 0, CrossRow, CrossCol - 50);
                //window.DispLine(CrossRow, CrossCol + 50, CrossRow, imageWidth);

                //恢复窗口显示信息
                window.SetRgb(hv_Red, hv_Green, hv_Blue);
                window.SetLineWidth(hv_lineWidth);
                window.SetDraw(hv_Draw);
            }
            else
            {
                //this.hWindowControl1.HalconWindow.SetWindowParam("background_color", "#696969");
                window.SetColor(backguoundColor);
                window.DispLine(-100.0, -100.0, -101.0, -101.0);
            }
        }



        /********************************************************************/
        /*                      GRAPHICSSTACK                               */
        /********************************************************************/

        public void AddIconicVar(HWndMessage message)
        {
            HObjectEntry entry;
            if (message == null)
            {
                return;
            }

            entry = new HObjectEntry(message);

            HObjList.Add(entry);

            if (HObjList.Count > MAX_NUM_OBJ_LIST)
                HObjList.RemoveAt(1);
        }
        /// <summary>
        /// Adds an iconic object to the graphics stack similar to the way
        /// it is defined for the HDevelop graphics stack.
        /// </summary>
        /// <param name="obj">Iconic object</param>
        public void AddIconicVar(HObject obj)
        {
            HObjectEntry entry;

            if (obj == null)
                return;
            //图片数据就更新长宽信息
            if (obj is HImage && obj.IsInitialized())
            {
                double r, c;
                int h, w, area;
                string s;

                area = ((HImage)obj).GetDomain().AreaCenter(out r, out c);
                ((HImage)obj).GetImagePointer1(out s, out w, out h);
                //面积=长*宽 表示确实是图片
                if (area == (w * h))
                {
                    ClearList();
                    resultShow = ResultShow.处理后;
                    if ((h != imageHeight) || (w != imageWidth))
                    {
                        imageHeight = h;
                        imageWidth = w;
                        ResetWindow();
                    }
                }//if
            }//if

            entry = new HObjectEntry(obj, mGC.CopyContextList());

            HObjList.Add(entry);

            if (HObjList.Count > MAX_NUM_OBJ_LIST)
                HObjList.RemoveAt(1);
        }


        /// <summary>
        /// Clears all entries from the graphics stack 
        /// </summary>
        public void ClearList()
        {
            HObjList.Clear();
        }

        /// <summary>
        /// Returns the number of items on the graphics stack
        /// </summary>
        public int getListCount()
        {
            return HObjList.Count;
        }

        public HImage getWndImage()
        {
            if (getListCount()>0)
            {
                if (HObjList[0].HObj is HImage)
                {
                    return new HImage(HObjList[0].HObj);
                }
                else
                {
                    return null;
                }
            }
            else return null;
        }
        /// <summary>
        /// Changes the current graphical context by setting the specified mode
        /// (constant starting by GC_*) to the specified value.
        /// </summary>
        /// <param name="mode">
        /// Constant that is provided by the class GraphicsContext
        /// and describes the mode that has to be changed, 
        /// e.g., GraphicsContext.GC_COLOR
        /// </param>
        /// <param name="val">
        /// Value, provided as a string, 
        /// the mode is to be changed to, e.g., "blue" 
        /// </param>
        public void ChangeGraphicSettings(string mode, string val)
        {
            switch (mode)
            {
                case GraphicsContext.GC_COLOR:
                    mGC.SetColorAttribute(val);
                    break;
                case GraphicsContext.GC_DRAWMODE:
                    mGC.SetDrawModeAttribute(val);
                    break;
                case GraphicsContext.GC_LUT:
                    mGC.SetLutAttribute(val);
                    break;
                case GraphicsContext.GC_PAINT:
                    mGC.SetPaintAttribute(val);
                    break;
                case GraphicsContext.GC_SHAPE:
                    mGC.SetShapeAttribute(val);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Changes the current graphical context by setting the specified mode
        /// (constant starting by GC_*) to the specified value.
        /// </summary>
        /// <param name="mode">
        /// Constant that is provided by the class GraphicsContext
        /// and describes the mode that has to be changed, 
        /// e.g., GraphicsContext.GC_LINEWIDTH
        /// </param>
        /// <param name="val">
        /// Value, provided as an integer, the mode is to be changed to, 
        /// e.g., 5 
        /// </param>
        public void ChangeGraphicSettings(string mode, int val)
        {
            switch (mode)
            {
                case GraphicsContext.GC_COLORED:
                    mGC.SetColoredAttribute(val);
                    break;
                case GraphicsContext.GC_LINEWIDTH:
                    mGC.SetLineWidthAttribute(val);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Changes the current graphical context by setting the specified mode
        /// (constant starting by GC_*) to the specified value.
        /// </summary>
        /// <param name="mode">
        /// Constant that is provided by the class GraphicsContext
        /// and describes the mode that has to be changed, 
        /// e.g.,  GraphicsContext.GC_LINESTYLE
        /// </param>
        /// <param name="val">
        /// Value, provided as an HTuple instance, the mode is 
        /// to be changed to, e.g., new HTuple(new int[]{2,2})
        /// </param>
        public void ChangeGraphicSettings(string mode, HTuple val)
        {
            switch (mode)
            {
                case GraphicsContext.GC_LINESTYLE:
                    mGC.SetLineStyleAttribute(val);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Clears all entries from the graphical context list
        /// </summary>
        public void clearGraphicContext()
        {
            mGC.Clear();
        }

        /// <summary>
        /// Returns a clone of the graphical context list (hashtable)
        /// </summary>
        public Hashtable getGraphicContext()
        {
            return mGC.CopyContextList();
        }
        public void SetBackgroundColor(string color)
        {
            backguoundColor = color;
            viewPort.HalconWindow.SetWindowParam("background_color", color);
            Repaint();
        }
    }//end of class
}//end of namespace
