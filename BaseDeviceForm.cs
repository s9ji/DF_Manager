using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using zkemkeeper;

namespace DF_Manager
{
    public partial class BaseDeviceForm : Form
    {
        protected CZKEMClass zk = new CZKEMClass();

        public string DeviceIP => ConfigHelper.GetIP();
        public int DevicePort => ConfigHelper.GetPortInt();

        // هل المستخدم يختار الفلترة بعدد الأيام؟
        public bool IsDaysMode => rdoDays.Checked;

        // تاريخ عتبة الخمول (تاريخ اليوم - عدد الأيام)
        public DateTime InactiveCutoffDate => DateTime.Now.Date.AddDays(-(double)nudDays.Value);

        public BaseDeviceForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (lblFormTitle != null)
                lblFormTitle.Text = this.Text;

            // تواريخ افتراضية
            dtpFrom.Value = DateTime.Now.Date.AddYears(-1);
            dtpTo.Value = DateTime.Now.Date.AddDays(-(double)nudDays.Value);

            PopulateSearchColumns();
        }

        // فحص الاتصال تلقائياً فور ظهور الشاشة للمستخدم
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            AutoCheckDeviceConnection();
        }

        #region الاتصال التلقائي وإدارة الشارة الذكية

        /// <summary>
        /// فحص الاتصال بالجهاز تلقائياً عند فتح الشاشة وتلوين الشارة بالأخضر
        /// </summary>
        public void AutoCheckDeviceConnection()
        {
            lblConnectionStatus.Text = "جاري التحقق من الاتصال...";
            lblConnectionStatus.ForeColor = Color.Orange;
            pnlBadge.BackColor = Color.FromArgb(45, 35, 15);
            Application.DoEvents();

            bool isConnected = zk.Connect_Net(DeviceIP, DevicePort);
            UpdateStatusBadge(isConnected);

            if (isConnected)
            {
                // فصل القناة المؤقتة ليبقى المنفذ متاحاً للعمليات
                zk.Disconnect();
            }
        }

        public void UpdateStatusBadge(bool isConnected)
        {
            if (isConnected)
            {
                pnlBadge.BackColor = Color.FromArgb(16, 44, 42);
                lblConnectionStatus.ForeColor = Color.FromArgb(52, 211, 153);
                lblConnectionStatus.Text = $"🟢 متصل: {DeviceIP}:{DevicePort}";
            }
            else
            {
                pnlBadge.BackColor = Color.FromArgb(50, 20, 20);
                lblConnectionStatus.ForeColor = Color.FromArgb(248, 113, 113);
                lblConnectionStatus.Text = $"🔴 غير متصل ({DeviceIP}:{DevicePort})";
            }
        }

        protected bool ConnectDevice()
        {
            bool ok = zk.Connect_Net(DeviceIP, DevicePort);
            UpdateStatusBadge(ok);
            return ok;
        }

        protected void DisconnectDevice()
        {
            try
            {
                zk.Disconnect();
            }
            catch { }
        }

        private void btnTestConnect_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (ConnectDevice())
            {
                zk.Beep(1);
                DisconnectDevice();
                UpdateStatusBadge(true);
                MessageBox.Show($"تم الاتصال بجهاز البصمة بنجاح!\nالعنوان: {DeviceIP}:{DevicePort}", "تأكيد الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                int errorCode = 0;
                zk.GetLastError(ref errorCode);
                UpdateStatusBadge(false);
                MessageBox.Show($"تعذر الاتصال بالجهاز ({DeviceIP}:{DevicePort})!\nرمز الخطأ: {errorCode}\nتأكد من توصيل الكابل ومطابقة الـ IP.", "فشل الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Cursor.Current = Cursors.Default;
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (frmSettings frm = new frmSettings())
            {
                frm.ShowDialog();
            }
            AutoCheckDeviceConnection();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region التبديل بين الأيام ونطاق التاريخ

        private void rdoFilter_CheckedChanged(object sender, EventArgs e)
        {
            bool byDays = rdoDays.Checked;
            nudDays.Enabled = byDays;
            dtpFrom.Enabled = !byDays;
            dtpTo.Enabled = !byDays;
        }

        #endregion

        #region محرك البحث بالأعمدة وتحديث شريط الحالة

        public void PopulateSearchColumns()
        {
            if (cmbSearchColumn == null || dgvMain == null) return;

            cmbSearchColumn.Items.Clear();
            cmbSearchColumn.Items.Add("لا يوجد");

            foreach (DataGridViewColumn col in dgvMain.Columns)
            {
                if (col.Visible && !string.IsNullOrWhiteSpace(col.HeaderText) && !(col is DataGridViewCheckBoxColumn))
                {
                    cmbSearchColumn.Items.Add(col.HeaderText);
                }
            }

            cmbSearchColumn.SelectedIndex = 0;
            txtSearch.Enabled = false;
        }

        private void cmbSearchColumn_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool hasColumn = cmbSearchColumn.SelectedIndex > 0;
            txtSearch.Enabled = hasColumn;

            if (!hasColumn)
            {
                txtSearch.Clear();
            }

            ApplyFilterLogic();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilterLogic();
        }

        private void ApplyFilterLogic()
        {
            string keyword = txtSearch.Text.Trim();
            string selectedHeader = cmbSearchColumn.SelectedItem?.ToString() ?? "لا يوجد";

            OnSearchFilterRequested(keyword, selectedHeader);

            if (dgvMain.DataSource == null)
            {
                CurrencyManager cm = (CurrencyManager)BindingContext[dgvMain.Rows];
                cm.SuspendBinding();

                foreach (DataGridViewRow row in dgvMain.Rows)
                {
                    if (selectedHeader == "لا يوجد" || string.IsNullOrEmpty(keyword))
                    {
                        row.Visible = true;
                        continue;
                    }

                    var targetCol = dgvMain.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => c.HeaderText == selectedHeader);
                    if (targetCol != null && row.Cells[targetCol.Index].Value != null)
                    {
                        row.Visible = row.Cells[targetCol.Index].Value.ToString().IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
                    }
                    else
                    {
                        row.Visible = false;
                    }
                }

                cm.ResumeBinding();
                UpdateRecordCount();
            }
        }

        public void UpdateRecordCount()
        {
            int total = dgvMain.Rows.Count;
            int selected = 0;

            if (dgvMain.Columns.Contains("colSelect") || dgvMain.Columns.Contains("colCheck"))
            {
                string checkColName = dgvMain.Columns.Contains("colSelect") ? "colSelect" : "colCheck";
                selected = dgvMain.Rows.Cast<DataGridViewRow>().Count(r => Convert.ToBoolean(r.Cells[checkColName].Value) == true);
            }
            else
            {
                selected = dgvMain.SelectedRows.Count;
            }

            lblRecordCount.Text = $"📊 إجمالي السجلات: {total} | المحدد: {selected}";
        }

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            UpdateRecordCount();
        }

        #endregion

        #region الأزرار المشتركة والتصدير

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            OnRefreshData();
            PopulateSearchColumns();
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            OnDeleteSelected();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportSelectedToExcel();
        }

        protected virtual void OnRefreshData() { }
        protected virtual void OnDeleteSelected() { }
        protected virtual void OnSearchFilterRequested(string keyword, string targetColumn) { }

        protected virtual void ExportSelectedToExcel()
        {
            if (dgvMain.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات داخل الجدول لتصديرها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string checkColName = dgvMain.Columns.Contains("colSelect") ? "colSelect" : (dgvMain.Columns.Contains("colCheck") ? "colCheck" : null);

            var rowsToExport = dgvMain.Rows.Cast<DataGridViewRow>()
                .Where(r => r.Visible && (checkColName != null ? Convert.ToBoolean(r.Cells[checkColName].Value) == true : r.Selected))
                .ToList();

            if (rowsToExport.Count == 0)
            {
                var askExportAll = MessageBox.Show("لم تقم بتحديد أي صف لتصديره عبر عمود (تحديد)!\nهل تريد تصدير كافة السجلات المعروضة في الجدول حالياً؟", "تصدير البيانات", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (askExportAll == DialogResult.Yes)
                {
                    rowsToExport = dgvMain.Rows.Cast<DataGridViewRow>().Where(r => r.Visible).ToList();
                }
                else
                {
                    return;
                }
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "ملف إكسل مقروء (*.xlsx)|*.xlsx",
                FileName = $"كشف_المحددين_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("البيانات المحددة");
                    ws.RightToLeft = true;

                    int colIndex = 1;
                    for (int i = 0; i < dgvMain.Columns.Count; i++)
                    {
                        if (dgvMain.Columns[i].Visible && !(dgvMain.Columns[i] is DataGridViewCheckBoxColumn))
                        {
                            var cell = ws.Cell(1, colIndex);
                            cell.Value = dgvMain.Columns[i].HeaderText;
                            cell.Style.Font.Bold = true;
                            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 41, 59);
                            cell.Style.Font.FontColor = XLColor.White;
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            colIndex++;
                        }
                    }

                    for (int r = 0; r < rowsToExport.Count; r++)
                    {
                        colIndex = 1;
                        for (int c = 0; c < dgvMain.Columns.Count; c++)
                        {
                            if (dgvMain.Columns[c].Visible && !(dgvMain.Columns[c] is DataGridViewCheckBoxColumn))
                            {
                                ws.Cell(r + 2, colIndex).Value = rowsToExport[r].Cells[c].Value?.ToString() ?? "";
                                colIndex++;
                            }
                        }
                    }

                    ws.Columns().AdjustToContents();
                    ws.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    workbook.SaveAs(sfd.FileName);
                }

                MessageBox.Show($"تم تصدير ({rowsToExport.Count}) سجل بنجاح إلى ملف Excel!", "اكتمل التصدير", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل تصدير الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}