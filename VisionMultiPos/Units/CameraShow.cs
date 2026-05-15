using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yoga.Camera;
using Yoga.ImageControl;
using Yoga.Tools;

namespace Yoga.Units
{
   public  class CameraShow
    {
        public HWndUnit HWndUnit;
        public DataGridView DgvTool;
        public int SettingIndex;
        private ContextMenuStrip /**/        contextMenuStrip1;  //右键菜单控件
        // 窗体控件右键菜单内容
        ToolStripMenuItem move_item_up;
        ToolStripMenuItem move_item_down;
        ToolStripMenuItem delete_item;

        public event EventHandler<MouseDbdownEventArgs> ImageDoubleClickEvent;

        public void Init(int settingIndex)
        {
            SettingIndex = settingIndex;
            HWndUnit = new HWndUnit();

            move_item_up = new ToolStripMenuItem("上移");
            move_item_up.Click += new EventHandler((s, e) => MoveUpItem());
            move_item_down = new ToolStripMenuItem("下移");
            move_item_down.Click += new EventHandler((s, e) => MoveDownItem());

            delete_item = new ToolStripMenuItem("删除");
            delete_item.Click += new EventHandler((s, e) => DeleteItem());

            contextMenuStrip1 = new ContextMenuStrip();
            contextMenuStrip1.Items.Add(move_item_up);
            contextMenuStrip1.Items.Add(new ToolStripSeparator());

            contextMenuStrip1.Items.Add(move_item_down);
            contextMenuStrip1.Items.Add(new ToolStripSeparator());
            contextMenuStrip1.Items.Add(delete_item);


            HWndUnit.Dock = System.Windows.Forms.DockStyle.Fill;
            HWndUnit.Name = settingIndex.ToString();
            HWndUnit.CameraMessage = string.Format("相机{0}",settingIndex);
            HWndUnit.HWndCtrl.SetBackgroundColor("#99B4D1");//"999999"
            HWndUnit.HWndCtrl.ImageDoubleClickEvent += ImgeDbClickEvent;

            DgvTool = new DataGridView();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.DgvTool.AllowUserToAddRows = false;
            this.DgvTool.AllowUserToResizeColumns = false;
            this.DgvTool.AllowUserToResizeRows = false;
            this.DgvTool.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DgvTool.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.DgvTool.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvTool.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvTool.Location = new System.Drawing.Point(3, 117);
            this.DgvTool.MultiSelect = true;
            this.DgvTool.Name = settingIndex.ToString();
            this.DgvTool.RowHeadersVisible = false;
            this.DgvTool.RowTemplate.Height = 27;
            this.DgvTool.ColumnHeadersHeight = 80;
            
            //this.DgvTool.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.DgvTool.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.DgvTool.Size = new System.Drawing.Size(468, 362);
            this.DgvTool.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTools_CellClick);
            this.DgvTool.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvTools_CellMouseDoubleClick);
            this.DgvTool.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvTools_DataError);
            this.DgvTool.ContextMenuStrip = this.contextMenuStrip1;

        }
        public void InitDgvShow()
        {
            DgvTool.Refresh();
            //DgvTool.Columns["ToolName"].HeaderCell.Value = "名称";
            //DgvTool.Columns["Result"].HeaderCell.Value = "结果值";
            //DgvTool.Columns["Enable"].HeaderCell.Value = "有效";
            //DgvTool.Columns["TargetText"].HeaderCell.Value = "标准";
            //DgvTool.Columns["Min"].HeaderCell.Value = "最小";
            //DgvTool.Columns["Max"].HeaderCell.Value = "最大";
            //DgvTool.Columns["IsOk"].HeaderCell.Value = "结果";

            //DgvTool.Columns["IsOk"].ToolTipText = "运行结果,此列不能修改";
            int count = DgvTool.Columns.Count;
            int width = DgvTool.Width;
            int width0 = (int)(width / (count * 1.3));

            //DgvTool.Columns["Enable"].Width = width0;
            //DgvTool.Columns["Min"].Width = width0;
            //DgvTool.Columns["Max"].Width = width0;

            int width1 = (width - width0 * 3) / 4;
            //DgvTool.Columns["ToolName"].Width = width1;
            //DgvTool.Columns["Result"].Width = width1;
            //DgvTool.Columns["TargetText"].Width = width1;
            //DgvTool.Columns["IsOk"].Width = width1;
            for (int i = 0; i < DgvTool.ColumnCount; i++)
            {
                DgvTool.Columns[i].Width = 40;
            }
            for (int i = 0; i < DgvTool.Rows.Count; i++)
            {
                DgvTool.Rows[i].Height = 27;
            }
            DgvTool.Refresh();
        }

        
        public void ImgeDbClickEvent(object sender, MouseDbdownEventArgs e)
        {

            if (StatusManger.Instance.IsLogin)//
            {
                if ((sender == HWndUnit.HWndCtrl) &&  (0 == e.dbIdx) )
                {

                    foreach (var item in CameraManger.CameraDic.Values)
                    {
                        if (item.IsContinuousShot )
                        {
                            item.ContinuousShotStop();//
                        }
                    }

                    if (ToolsFactory.ToolsDic[SettingIndex].Count > 0)
                    {
                        //int rowIndex = DgvTool.CurrentRow.Index;
                        ToolBase tool = ToolsFactory.ToolsDic[SettingIndex][0];
                        if (tool != null)
                        {
                            tool.ClearTestData();
                            ToolsSettingUnit settingUnit = tool.GetSettingUnit() as ToolsSettingUnit;
                            if (settingUnit != null)
                            {
                                frmToolSetting toolSetting = new frmToolSetting(settingUnit, HWndUnit.HWndCtrl.getWndImage(), SettingIndex);
                                toolSetting.ShowDialog();
                            }
                        }
                    }
                    else
                    {
                        //HImage img = HWndUnit.HWndCtrl.getWndImage();
                        frmToolSetting toolSetting = new frmToolSetting(null, HWndUnit.HWndCtrl.getWndImage(), SettingIndex);
                        toolSetting.ShowDialog();
                    }
                }
            }

            if ((sender == HWndUnit.HWndCtrl) && (1 == e.dbIdx))
            {
                ImageDoubleClickEvent(sender, e);
            }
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
                if (settingUnit!=null)
                {
                    frmToolSetting toolSetting = new frmToolSetting(settingUnit,null,SettingIndex);
                    toolSetting.ShowDialog();
                }
               
            }
        }

        private void dgvTools_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DgvTool.Refresh();
        }

        public List<string> dgvToos_GetSelect()
        {
            List<string> listSelectItem = new List<string>();
            object obj = DgvTool.DataSource;
            for (int i = 0; i < this.DgvTool.SelectedRows.Count; i++)//遍历所有选中的行
            {
               string s= DgvTool.SelectedRows[i].Cells[0].EditedFormattedValue.ToString();
               listSelectItem.Add(s);
            }
            
            return listSelectItem;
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

        private void DeleteItem()
        {


        }



    }
}
