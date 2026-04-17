using HalconDotNet;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Yoga.Tools
{
    public partial class frmToolSetting : Form
    {
        private int SettingIndex;
        private ToolsSettingUnit settingUnit;
        private DataGridView DgvTool =new DataGridView();
        private ContextMenuStrip       contextMenuStrip1;  //右键菜单控件
        private HImage hWndImg=null;
        // 窗体控件右键菜单内容
        ToolStripMenuItem add_item;
        ToolStripMenuItem register_item;

        ToolStripMenuItem move_item_up;
        ToolStripMenuItem move_item_down;
        ToolStripMenuItem delete_item;

        public frmToolSetting(ToolsSettingUnit settingUnit, HImage img, int settingidx)
        {
            InitializeComponent();
            hWndImg = img;
            add_item = new ToolStripMenuItem("添加工具");
            add_item.Click += new EventHandler((s, e) => AddItem());

            register_item = new ToolStripMenuItem("注册主窗口图像");
            register_item.Click += new EventHandler((s, e) => RegisterImgItem());

            move_item_up = new ToolStripMenuItem("上移");
            move_item_up.Click += new EventHandler((s, e) => MoveUpItem());
            move_item_down = new ToolStripMenuItem("下移");
            move_item_down.Click += new EventHandler((s, e) => MoveDownItem());

            delete_item = new ToolStripMenuItem("删除");
            delete_item.Click += new EventHandler((s, e) => DeleteItem());

            contextMenuStrip1 = new ContextMenuStrip();
            contextMenuStrip1.Items.Add(add_item);
            contextMenuStrip1.Items.Add(new ToolStripSeparator());
            contextMenuStrip1.Items.Add(register_item);
            contextMenuStrip1.Items.Add(new ToolStripSeparator());

            contextMenuStrip1.Items.Add(move_item_up);
            contextMenuStrip1.Items.Add(new ToolStripSeparator());
            contextMenuStrip1.Items.Add(move_item_down);
            contextMenuStrip1.Items.Add(new ToolStripSeparator());
            contextMenuStrip1.Items.Add(delete_item);
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DgvTool.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            DgvTool.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvTool.Dock = DockStyle.Fill;
            DgvTool.AllowUserToResizeRows = false;
            DgvTool.Location = new Point(0, 0);
            DgvTool.MultiSelect = true;
            DgvTool.RowHeadersVisible = false;
            DgvTool.RowTemplate.Height = 20;
            DgvTool.ColumnHeadersHeight = 20;
            DgvTool.SelectionMode = DataGridViewSelectionMode.CellSelect;
            DgvTool.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvTool.Size = new Size(16, 36);
            DgvTool.CellClick += new DataGridViewCellEventHandler(this.dgvTools_CellClick);
            DgvTool.CellMouseDoubleClick += new DataGridViewCellMouseEventHandler(this.dgvTools_CellMouseDoubleClick);
            DgvTool.DataError += new DataGridViewDataErrorEventHandler(this.dgvTools_DataError);
            DgvTool.ContextMenuStrip = this.contextMenuStrip1;

            SettingIndex = settingidx;
            if (null == settingUnit)
            {
                label1.Visible = true;
                label1.Location = new Point(10, 10);
                DgvTool.DataSource = ToolsFactory.GetToolBindingList(SettingIndex);
            }
            else
            {
                label1.Visible = false;
                InitSettingUnit(settingUnit);
                DgvTool.DataSource = ToolsFactory.GetToolBindingList(SettingIndex);
            }
        }

        private void InitSettingUnit(ToolsSettingUnit settingUnit)
        {
            this.settingUnit = settingUnit;
            Size size = settingUnit.Size;
            panel1.Location = new Point(0, 0);
            panel1.Size = new Size(size.Width , size.Height + 10);
            panel1.Dock = DockStyle.None;
            settingUnit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            panel1.Controls.Clear();
            panel1.Controls.Add(settingUnit);
        }


        private void frmToolSetting_Load(object sender, EventArgs e)
        {
            if(null!= settingUnit)
            {
                this.panelDgvTools.Controls.Add(DgvTool);
                //panelDgvTools.Location = new Point(panel1.Size.Width + 1, 5);
                panelDgvTools.Location = new Point(973, 5);
                int height = 30 + DgvTool.Rows.Count * 27;
                height = height > this.Height -25? this.Height - 25 : height;
                panelDgvTools.Size = new Size(DgvTool.ColumnCount * 47, height);
                settingUnit.ShowTranResult();
                
                InitDgvShow();
            }
            else
            {
                this.panelDgvTools.Controls.Add(DgvTool);
                panelDgvTools.Location = new Point(973,5);
                panelDgvTools.Size = new Size(DgvTool.ColumnCount * 50 + 7, 30 +1 * 27);
                //settingUnit.ShowTranResult();
                InitDgvShow();
            }
        }



        public void InitDgvShow()
        {
            int count = DgvTool.Columns.Count;
            int width = DgvTool.Width;
            int width0 = (int)(width / (count * 1.3));

            int width1 = (width - width0 * 3) / 4;

            //DgvTool.Columns[0].Width = 40;
            for (int i = 0; i < DgvTool.ColumnCount; i++)
            {
                DgvTool.Columns[i].Width = 46;
            }
            for (int i = 0; i < DgvTool.Rows.Count; i++)
            {
                DgvTool.Rows[i].Height = 20;
            }

            DgvTool.Refresh();
        }

        private void addItemEvent()
        {
            //if (DialogResult.OK == result)
            {
                label1.Visible = false;
                int height = 30 + DgvTool.Rows.Count * 20;//
                height = height > this.Height - 25 ? this.Height - 25 : height;

                panelDgvTools.Size = new Size(DgvTool.ColumnCount * 47, height);
                DgvTool.Refresh();
                //InitResultTablte();
            }
        }

        private void AddItem()
        {
            frmToolSelect select = new frmToolSelect(SettingIndex);
            select.Additem += addItemEvent;
            DialogResult result = select.ShowDialog();
        }

        private void DeleteItem()
        {
            if (DgvTool.Rows.Count < 1)
            {
                return;
            }

            int index = DgvTool.CurrentRow.Index;
            
            ToolsFactory.DeleteTool(SettingIndex, index);
            int height = 30 + DgvTool.Rows.Count * 27;//
            height = height > this.Height - 25 ? this.Height - 25 : height;
            panelDgvTools.Size = new Size(DgvTool.ColumnCount * 47, height);

            DgvTool.Refresh();
        }


        private void dgvTools_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DgvTool.Refresh();
        }

        private void dgvTools_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("表格数据异常,原因: " + e.Exception.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void dgvTools_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (DgvTool.CurrentRow == null)
            {
                return;
            }
            int rowIndex = DgvTool.CurrentRow.Index;
            int colIndex = DgvTool.CurrentCell.ColumnIndex;
            if (colIndex == 0)
            {
                return;
            }
            ToolBase tool = ToolsFactory.ToolsDic[SettingIndex][rowIndex];
            if (tool != null)
            {
                tool.ClearTestData();
                ToolsSettingUnit settingUnit = tool.GetSettingUnit() as ToolsSettingUnit;
                if (settingUnit != null)
                {
                    InitSettingUnit(settingUnit);
                    settingUnit.ShowTranResult();

                    this.panel1.Refresh();
                    //frmToolSetting toolSetting = new frmToolSetting(settingUnit, SettingIndex);
                    //toolSetting.ShowDialog();
                }

            }
        }



        private void SetWndImage()
        {
            foreach (var item in ToolsFactory.ToolsDic[SettingIndex])
            {
                //for (int i = 0; i < listSelect.Count; i++)
                //{
                //    if (item.Name == listSelect[i])
                //    {
                        //item.bUseMapImage = checkbox_mapimage.Checked;
                        //if (DialogResult.OK == MessageBox.Show("是否注册图像到" + item.Name, "提示", MessageBoxButtons.OKCancel))
                        //{
                            //item.SetTrainingImage(imgMaped);
                            
                        //}
                //    }
                //}
            }
        }

        private void RegisterImgItem()
        {
            if (null == hWndImg)
            {
                MessageBox.Show("窗口图像为空");
                return;
            }
            int index = DgvTool.CurrentRow.Index;
            ToolBase tool = ToolsFactory.ToolsDic[SettingIndex][index];
            if (null != tool )
            {
                tool.SetTrainingImage(hWndImg);
            }
        }

        private void MoveUpItem()
        {
            if (DgvTool.CurrentRow == null)
            {
                return;
            }
            int rowIndex = DgvTool.CurrentRow.Index;
            int colIndex = DgvTool.CurrentCell.ColumnIndex;
            if (rowIndex <= 0)
            {
                return;
            }

            ToolBase tool = ToolsFactory.ToolsDic[SettingIndex][rowIndex];
            if (tool != null)
            {
                ToolsFactory.ToolsDic[SettingIndex][rowIndex] = ToolsFactory.ToolsDic[SettingIndex][rowIndex - 1];
                ToolsFactory.ToolsDic[SettingIndex][rowIndex - 1] = tool;
            }
            DgvTool.Refresh();
        }
        private void MoveDownItem()
        {
            if (DgvTool.CurrentRow == null)
            {
                return;
            }
            int rowIndex = DgvTool.CurrentRow.Index;
            int colIndex = DgvTool.CurrentCell.ColumnIndex;
            if (rowIndex >= ToolsFactory.ToolsDic[SettingIndex].Count - 1)
            {
                return;
            }

            ToolBase tool = ToolsFactory.ToolsDic[SettingIndex][rowIndex];
            if (tool != null)
            {
                ToolsFactory.ToolsDic[SettingIndex][rowIndex] = ToolsFactory.ToolsDic[SettingIndex][rowIndex + 1];
                ToolsFactory.ToolsDic[SettingIndex][rowIndex + 1] = tool;
            }
            DgvTool.Refresh();
        }


        private void frmToolSetting_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (null!= settingUnit && settingUnit.Tool.SerializeCheck() == false)
            {
                DialogResult result = MessageBox.Show(settingUnit.Tool.ExceptionText + " 是否继续退出?",
                    "异常", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                if (result != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
                settingUnit.Clear();
            }
        }


    }

}
