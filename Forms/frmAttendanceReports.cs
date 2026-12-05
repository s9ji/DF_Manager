using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DF_Manager.Helpers;
using DF_Manager.Models;
using DF_Manager.Services;

namespace DF_Manager
{
    /// <summary>
    /// شاشة استعراض وتقارير حركات الحضور والانصراف ودورات الدوام التتابعية (FIFO)
    /// </summary>
    public partial class frmAttendanceReports : BaseDeviceForm
    {
        #region الحقول والخدمات

        private readonly AttendanceService _attendanceService = new AttendanceService();
        private List<RawLogRecord> _allRawLogs = new List<RawLogRecord>();
        private List<DailyAttendanceModel> _processedRecords = new List<DailyAttendanceModel>();

        // خط ثابت يُنشأ مرة واحدة فقط (تجنب تسريب موارد GDI أثناء تنسيق الخلايا)
        private Font _boldCellFont;

        #endregion

        #region البناء والتهيئة

        public frmAttendanceReports()
        {
            InitializeComponent();
        }

        private void frmAttendanceReports_Load(object sender, EventArgs e)
        {
            this.Text = "سجلات وتقارير الحضور والانصراف";
            if (lblFormTitle != null)
                lblFormTitle.Text = this.Text;

            // إخفاء شريط أدوات BaseForm لأن هذه الشاشة تستخدم شريط خيارات مخصص متكامل
            ShowToolbar = false;

            pnlReportBar.BringToFront();
            dgvMain.BringToFront();

            DateTime now = DateTime.Now;
            dtpFromDate.Value = new DateTime(now.Year, now.Month, 1);
            dtpToDate.Value = now;

            dtpFromDate.ValueChanged += (s, ev) => ApplyViewFilter();
            dtpToDate.ValueChanged += (s, ev) => ApplyViewFilter();

            cmbReportType.SelectedIndex = 0;

            // تعيين الأيقونات والنصوص
            this.Icon = DF_Manager.Helpers.IconHelper.GetAttendanceIcon();
            btnProcess.Image = DF_Manager.Helpers.IconHelper.GetRefreshIcon();
            btnProcess.ImageAlign = ContentAlignment.MiddleRight;
            btnProcess.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnImportLogs.Text = "استيراد حركات (DAT)";
            btnImportLogs.Image = DF_Manager.Helpers.IconHelper.GetImportDatIcon();
            btnImportLogs.ImageAlign = ContentAlignment.MiddleRight;
            btnImportLogs.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnExportLogs.Text = "تصدير حركات (DAT)";
            btnExportLogs.Image = DF_Manager.Helpers.IconHelper.GetExportDatIcon();
            btnExportLogs.ImageAlign = ContentAlignment.MiddleRight;
            btnExportLogs.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnExport.Text = "تصدير إلى Excel";
            btnExport.Image = DF_Manager.Helpers.IconHelper.GetExportExcelIcon();
            btnExport.ImageAlign = ContentAlignment.MiddleRight;
            btnExport.TextImageRelation = TextImageRelation.ImageBeforeText;

            dgvMain.ColumnHeaderMouseClick += dgvMain_ColumnHeaderMouseClick;

            SetupColumns();
        }

        #endregion

        #region إعداد أعمدة الجدول والتنسيق والفرز

        private string _currentSortColumn = "CheckInDateStr";
        private bool _isAscending = false;

        private void SetupColumns()
        {
            dgvMain.AutoGenerateColumns = false;
            dgvMain.Columns.Clear();
            dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMain.MultiSelect = false;

            if (cmbReportType.SelectedIndex == 0)
            {
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEnroll", HeaderText = "الرقم الوظيفي", DataPropertyName = "EnrollNumber", Width = 110 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "اسم الموظف", DataPropertyName = "EmployeeName", Width = 200 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colInDate", HeaderText = "تاريخ الحضور", DataPropertyName = "CheckInDateStr", Width = 115 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colInTime", HeaderText = "وقت الحضور", DataPropertyName = "CheckInTimeStr", Width = 115 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colOutDate", HeaderText = "تاريخ الانصراف", DataPropertyName = "CheckOutDateStr", Width = 115 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colOutTime", HeaderText = "وقت الانصراف", DataPropertyName = "CheckOutTimeStr", Width = 115 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDuration", HeaderText = "ساعات العمل", DataPropertyName = "WorkDuration", Width = 140 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDutyType", HeaderText = "نوع الدوام", DataPropertyName = "DutyType", Width = 140 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "حالة الدوام", DataPropertyName = "Status", Width = 130 });

                dgvMain.CellFormatting -= dgvMain_CellFormatting;
                dgvMain.CellFormatting += dgvMain_CellFormatting;
            }
            else
            {
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEnroll", HeaderText = "الرقم الوظيفي", DataPropertyName = "EnrollNumber", Width = 120 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "اسم الموظف", DataPropertyName = "EmployeeName", Width = 230 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "تاريخ البصمة", DataPropertyName = "PunchDateStr", Width = 130 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTime", HeaderText = "وقت البصمة", DataPropertyName = "PunchTimeStr", Width = 150 });
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colVerify", HeaderText = "طريقة التحقق", DataPropertyName = "VerifyMode", Width = 120 });
            }

            foreach (DataGridViewColumn col in dgvMain.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.Programmatic;
            }
        }

        private void dgvMain_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= dgvMain.Columns.Count) return;
            var col = dgvMain.Columns[e.ColumnIndex];
            if (col == null || string.IsNullOrEmpty(col.DataPropertyName)) return;

            string prop = col.DataPropertyName;

            if (_currentSortColumn == prop)
            {
                _isAscending = !_isAscending;
            }
            else
            {
                _currentSortColumn = prop;
                _isAscending = true;
            }

            ApplyViewFilter();
        }

        private void UpdateSortGlyph()
        {
            if (string.IsNullOrEmpty(_currentSortColumn)) return;
            foreach (DataGridViewColumn c in dgvMain.Columns)
            {
                if (string.Equals(c.DataPropertyName, _currentSortColumn, StringComparison.OrdinalIgnoreCase))
                {
                    c.HeaderCell.SortGlyphDirection = _isAscending ? SortOrder.Ascending : SortOrder.Descending;
                }
                else
                {
                    c.HeaderCell.SortGlyphDirection = SortOrder.None;
                }
            }
        }

        private List<DailyAttendanceModel> SortDailyRecords(List<DailyAttendanceModel> list, string property, bool ascending)
        {
            if (list == null || list.Count == 0) return list;

            switch (property)
            {
                case "EnrollNumber":
                    return ascending
                        ? list.OrderBy(x => long.TryParse(x.EnrollNumber, out long n) ? n : 0).ThenBy(x => x.EnrollNumber).ToList()
                        : list.OrderByDescending(x => long.TryParse(x.EnrollNumber, out long n) ? n : 0).ThenByDescending(x => x.EnrollNumber).ToList();

                case "EmployeeName":
                    return ascending ? list.OrderBy(x => x.EmployeeName ?? "").ToList() : list.OrderByDescending(x => x.EmployeeName ?? "").ToList();

                case "CheckInDateStr":
                case "CheckInTimeStr":
                    return ascending ? list.OrderBy(x => x.CheckInTime).ToList() : list.OrderByDescending(x => x.CheckInTime).ToList();

                case "CheckOutDateStr":
                case "CheckOutTimeStr":
                    return ascending
                        ? list.OrderBy(x => x.CheckOutTime ?? DateTime.MinValue).ToList()
                        : list.OrderByDescending(x => x.CheckOutTime ?? DateTime.MinValue).ToList();

                case "WorkDuration":
                case "TotalHours":
                    return ascending ? list.OrderBy(x => x.TotalHours).ToList() : list.OrderByDescending(x => x.TotalHours).ToList();

                case "DutyType":
                    return ascending ? list.OrderBy(x => x.DutyType ?? "").ToList() : list.OrderByDescending(x => x.DutyType ?? "").ToList();

                case "Status":
                    return ascending ? list.OrderBy(x => x.Status ?? "").ToList() : list.OrderByDescending(x => x.Status ?? "").ToList();

                default:
                    return list;
            }
        }

        private List<RawLogRecord> SortRawLogs(List<RawLogRecord> list, string property, bool ascending)
        {
            if (list == null || list.Count == 0) return list;

            switch (property)
            {
                case "EnrollNumber":
                    return ascending
                        ? list.OrderBy(x => long.TryParse(x.EnrollNumber, out long n) ? n : 0).ThenBy(x => x.EnrollNumber).ToList()
                        : list.OrderByDescending(x => long.TryParse(x.EnrollNumber, out long n) ? n : 0).ThenByDescending(x => x.EnrollNumber).ToList();

                case "EmployeeName":
                    return ascending ? list.OrderBy(x => x.EmployeeName ?? "").ToList() : list.OrderByDescending(x => x.EmployeeName ?? "").ToList();

                case "PunchDateStr":
                case "PunchTimeStr":
                case "PunchTime":
                    return ascending ? list.OrderBy(x => x.PunchTime).ToList() : list.OrderByDescending(x => x.PunchTime).ToList();

                case "VerifyMode":
                    return ascending ? list.OrderBy(x => x.VerifyMode).ToList() : list.OrderByDescending(x => x.VerifyMode).ToList();

                default:
                    return list;
            }
        }

        private void dgvMain_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (cmbReportType.SelectedIndex != 0 || e.RowIndex < 0 || e.RowIndex >= dgvMain.Rows.Count) return;
            var item = dgvMain.Rows[e.RowIndex].DataBoundItem as DailyAttendanceModel;
            if (item == null) return;

            if (dgvMain.Columns[e.ColumnIndex].Name == "colStatus")
            {
                if (_boldCellFont == null)
                    _boldCellFont = new Font(dgvMain.Font, FontStyle.Bold);

                if (item.CheckOutTime.HasValue)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);
                    e.CellStyle.Font = _boldCellFont;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(239, 68, 68);
                    e.CellStyle.Font = _boldCellFont;
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { _boldCellFont?.Dispose(); } catch { }
            _boldCellFont = null;
            base.OnFormClosed(e);
        }

        #endregion

        #region سحب ومعالجة الحركات وتطبيق الفلترة

        protected override void OnRefreshData()
        {
            btnProcess_Click(this, EventArgs.Empty);
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (!ConnectDevice())
            {
                ShowWarning("تعذر الاتصال بجهاز البصمة.\nيرجى التأكد من تشغيل الجهاز وتوصيله بالشبكة.");
                return;
            }

            SetBusy(true, "⏳ جاري سحب حركات البصمة وتطبيق خوارزمية التجميع...");
            _allRawLogs.Clear();
            _processedRecords.Clear();

            try
            {
                int duplicateThreshold = (int)nudDuplicateMinutes.Value;
                string error;

                bool ok = _attendanceService.FetchAndProcessAttendanceLogs(
                    zk, duplicateThreshold, out _allRawLogs, out _processedRecords, out error);

                if (!ok)
                {
                    ShowError("حدث خطأ أثناء قراءة ومعالجة الحركات:\n" + error);
                    return;
                }

                // ضبط نطاق تواريخ العرض تلقائياً ليغطي جميع الحركات المسحوبة من الجهاز
                if (_allRawLogs.Count > 0)
                {
                    var minDate = _allRawLogs.Min(l => l.PunchTime).Date;
                    var maxDate = _allRawLogs.Max(l => l.PunchTime).Date;
                    dtpFromDate.Value = minDate;
                    dtpToDate.Value = maxDate;
                }

                ApplyViewFilter();
                ShowSuccess($"تم سحب الحركات ومعالجتها بنجاح.\n\n" +
                            $"• إجمالي الحركات المسجلة: {_allRawLogs.Count}\n" +
                            $"• إجمالي فترات الدوام المحسوبة: {_processedRecords.Count}",
                            "اكتمال المعالجة");
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// استيراد حركات البصمة مباشرة من ملف خارجي وعرضها في التقرير
        /// </summary>
        private void btnImportLogs_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ملفات حركات البصمة (*.dat;*.txt;*.log;*.csv)|*.dat;*.txt;*.log;*.csv|كافة الملفات (*.*)|*.*";
                ofd.Title = "اختر ملف حركات البصمة لعرضها في الكشف";

                if (ofd.ShowDialog() != DialogResult.OK) return;

                SetBusy(true, "⏳ جاري قراءة ملف البصمات ومعالجة الحركات...");
                _allRawLogs.Clear();
                _processedRecords.Clear();

                try
                {
                    int duplicateThreshold = (int)nudDuplicateMinutes.Value;
                    string error;
                    bool isTemplateFile;

                    bool ok = _attendanceService.ImportAndProcessFromPunchFile(
                        ofd.FileName, duplicateThreshold, out _allRawLogs, out _processedRecords, out isTemplateFile, out error);

                    if (!ok)
                    {
                        ShowError("فشل قراءة حركات البصمة من الملف:\n" + error);
                        return;
                    }

                    // ضبط تواريخ العرض لتغطي نطاق الملف المستورد تلقائياً
                    if (_allRawLogs.Count > 0)
                    {
                        var minDate = _allRawLogs.Min(l => l.PunchTime).Date;
                        var maxDate = _allRawLogs.Max(l => l.PunchTime).Date;
                        dtpFromDate.Value = minDate;
                        dtpToDate.Value = maxDate;
                    }

                    ApplyViewFilter();

                    if (isTemplateFile)
                    {
                        ShowWarning("⚠️ تنبيه هام:\n" +
                                    "الملف المحدد هو ملف (قوالب بصمات الأصابع) المصدر من شاشة إدارة القوالب، وهو مخصص لنسخ بصمات الأصابع بين الأجهزة وليس سجلاً كاملاً لحركات الحضور والانصراف اليومية.\n\n" +
                                    $"• تم قراءة حركات آخر نشاط فقط ({_allRawLogs.Count} حركة).\n\n" +
                                    "💡 للحصول على كافة حركات وسجلات الدخول والخروج كاملة ومطابقة 100% للجهاز:\n" +
                                    "1. اضغط على 'سحب ومعالجة الحضور' لجلب الحركات من الجهاز.\n" +
                                    "2. اضغط على زر 'تصدير حركات (DAT)' لحفظ كامل الحركات في ملف.\n" +
                                    "3. يمكنك بعدها استيراد ذلك الملف في أي وقت وستظهر كافة الحركات بدقة متناهية.",
                                    "ملف قوالب بصمات");
                    }
                    else
                    {
                        ShowSuccess($"✅ تم استيراد حركات البصمة من الملف وعرضها في الكشف بنجاح.\n\n" +
                                    $"• إجمالي الحركات المقروءة: {_allRawLogs.Count}\n" +
                                    $"• إجمالي فترات الدوام المحسوبة: {_processedRecords.Count}",
                                    "اكتمال استيراد وعرض البصمات");
                    }
                }
                finally
                {
                    SetBusy(false);
                }
            }
        }

        private void ApplyViewFilter()
        {
            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1);
            string search = txtReportSearch.Text.Trim();

            if (cmbReportType.SelectedIndex == 0)
            {
                var filtered = _attendanceService.FilterDailyRecords(_processedRecords, fromDate, toDate, search);

                if (!string.IsNullOrEmpty(_currentSortColumn))
                {
                    filtered = SortDailyRecords(filtered, _currentSortColumn, _isAscending);
                }

                dgvMain.DataSource = null;
                dgvMain.DataSource = filtered;

                UpdateSortGlyph();

                double totalHours = filtered.Sum(t => t.TotalHours);
                if (lblRecordCount != null)
                    lblRecordCount.Text = $"📊 عدد السجلات: {filtered.Count} | إجمالي ساعات العمل: {totalHours:F1} ساعة";
            }
            else
            {
                var filteredRaw = _attendanceService.FilterRawLogs(_allRawLogs, fromDate, toDate, search);

                if (!string.IsNullOrEmpty(_currentSortColumn))
                {
                    filteredRaw = SortRawLogs(filteredRaw, _currentSortColumn, _isAscending);
                }

                dgvMain.DataSource = null;
                dgvMain.DataSource = filteredRaw;

                UpdateSortGlyph();

                if (lblRecordCount != null)
                    lblRecordCount.Text = $"📊 إجمالي الحركات الخام: {filteredRaw.Count}";
            }
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetupColumns();
            ApplyViewFilter();
        }

        private void txtReportSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyViewFilter();
        }

        #endregion

        #region تصدير حركات البصمة (DAT) وتصدير التقرير إلى Excel

        /// <summary>
        /// تصدير وحفظ كامل سجل حركات البصمة المقروءة في ملف DAT خارجي
        /// </summary>
        private void btnExportLogs_Click(object sender, EventArgs e)
        {
            if (_allRawLogs == null || _allRawLogs.Count == 0)
            {
                ShowWarning("لا توجد حركات بصمة معروضة لتصديرها.\nيرجى أولاً الضغط على 'سحب ومعالجة الحضور' لجلب الحركات من جهاز البصمة.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "ملف حركات البصمة DAT (*.dat)|*.dat|ملف نصي للحركات (*.txt)|*.txt";
                sfd.Title = "تصدير وحفظ جميع حركات البصمة في ملف DAT خارجي";
                sfd.FileName = $"سجل_حركات_البصمة_{DateTime.Now:yyyyMMdd_HHmm}.dat";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                string exportError;
                if (_attendanceService.ExportAttendanceLogsToFile(_allRawLogs, sfd.FileName, out exportError))
                {
                    ShowSuccess($"✅ تم تصدير وحفظ كامل حركات البصمة ({_allRawLogs.Count} حركة) بنجاح:\n{sfd.FileName}\n\nيمكنك الآن استيراد هذا الملف في أي وقت عبر زر 'استيراد حركات (DAT)' وستظهر جميع الحركات وأوقات الدخول والخروج مطابقة تماماً للجهاز.", "اكتمل التصدير بنجاح");
                }
                else
                {
                    ShowError("فشل تصدير ملف الحركات:\n" + exportError);
                }
            }
        }

        /// <summary>
        /// تصدير الجدول والتقرير المعروض إلى ملف Excel
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvMain.Rows.Count == 0)
            {
                ShowWarning("لا توجد بيانات معروضة في الجدول لتصديرها إلى إكسل.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                string defaultBase = cmbReportType.SelectedIndex == 0 ? "تقرير_الحضور_والانصراف" : "سجل_حركات_البصمة";
                sfd.FileName = $"{defaultBase}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
                sfd.Filter = "ملف إكسل (*.xlsx)|*.xlsx";
                sfd.Title = "تصدير التقرير إلى إكسل";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                string reportName = cmbReportType.SelectedIndex == 0 ? "تقرير_الحضور_والانصراف" : "سجل_حركات_البصمة";
                string sheetName = cmbReportType.SelectedIndex == 0 ? "الحضور والانصراف" : "سجل البصمات";
                string error;

                Cursor.Current = Cursors.WaitCursor;
                if (ExcelHelper.ExportGridToExcel(dgvMain, reportName, sheetName, out error, sfd.FileName))
                {
                    ShowSuccess("تم تصدير ملف الإكسل بنجاح بأعلى دقة وتنسيق.");
                }
                else if (!string.IsNullOrEmpty(error))
                {
                    ShowWarning(error, "خطأ في التصدير");
                }
                Cursor.Current = Cursors.Default;
            }
        }

        #endregion
    }
}
