using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DF_Manager
{
    public partial class frmAttendanceReports : BaseDeviceForm
    {
        // 1. نموذج سجل البصمة الخام
        public class RawLogRecord
        {
            public string EnrollNumber { get; set; }
            public string EmployeeName { get; set; }
            public DateTime PunchTime { get; set; }
            public string PunchDateStr => PunchTime.ToString("yyyy/MM/dd");
            public string PunchTimeStr => PunchTime.ToString("hh:mm:ss tt");
            public int VerifyMode { get; set; }
        }

        // 2. نموذج دورة الحضور والانصراف المجمعة (دخول / خروج)
        public class DailyAttendanceModel
        {
            public string EnrollNumber { get; set; }
            public string EmployeeName { get; set; }
            public DateTime CheckInTime { get; set; }
            public DateTime? CheckOutTime { get; set; }

            public string CheckInDateStr => CheckInTime.ToString("yyyy/MM/dd");
            public string CheckInTimeStr => CheckInTime.ToString("hh:mm tt");

            public string CheckOutDateStr => CheckOutTime.HasValue ? CheckOutTime.Value.ToString("yyyy/MM/dd") : "---";
            public string CheckOutTimeStr => CheckOutTime.HasValue ? CheckOutTime.Value.ToString("hh:mm tt") : "---";

            public string WorkDuration
            {
                get
                {
                    if (!CheckOutTime.HasValue) return "دوام مفتوح";
                    TimeSpan span = CheckOutTime.Value - CheckInTime;
                    int totalHours = (int)span.TotalHours;
                    return $"{totalHours} ساعة و {span.Minutes} دقيقة";
                }
            }

            public double TotalHours => CheckOutTime.HasValue ? (CheckOutTime.Value - CheckInTime).TotalHours : 0;
            public string DutyType => !CheckOutTime.HasValue ? "مفتوح" : (CheckOutTime.Value.Date == CheckInTime.Date ? "دوام اعتيادي" : "دوام عابر لليوم التالي");
            public string Status => CheckOutTime.HasValue ? "مكتمل" : "بدون بصمة انصراف";
        }

        private List<RawLogRecord> allRawLogs = new List<RawLogRecord>();
        private List<DailyAttendanceModel> processedRecords = new List<DailyAttendanceModel>();
        private Dictionary<string, string> employeeNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public frmAttendanceReports()
        {
            InitializeComponent();
        }

        private void frmAttendanceReports_Load(object sender, EventArgs e)
        {
            this.Text = "سجلات وتقارير الحضور والانصراف";
            if (lblFormTitle != null)
                lblFormTitle.Text = this.Text;

            if (pnlControlsContainer != null)
                pnlControlsContainer.Visible = false;

            pnlHeader.SendToBack();
            pnlReportBar.BringToFront();
            dgvMain.BringToFront();

            DateTime now = DateTime.Now;
            dtpFromDate.Value = new DateTime(now.Year, now.Month, 1);
            dtpToDate.Value = now;

            cmbReportType.SelectedIndex = 0;
            SetupColumns();
        }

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
        }

        private void dgvMain_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (cmbReportType.SelectedIndex != 0 || e.RowIndex < 0 || e.RowIndex >= dgvMain.Rows.Count) return;
            var item = dgvMain.Rows[e.RowIndex].DataBoundItem as DailyAttendanceModel;
            if (item == null) return;

            if (dgvMain.Columns[e.ColumnIndex].Name == "colStatus")
            {
                if (item.CheckOutTime.HasValue)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);
                    e.CellStyle.Font = new Font(dgvMain.Font, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(239, 68, 68);
                    e.CellStyle.Font = new Font(dgvMain.Font, FontStyle.Bold);
                }
            }
        }

        protected override void OnRefreshData()
        {
            btnProcess_Click(this, EventArgs.Empty);
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (!ConnectDevice())
            {
                MessageBox.Show("تعذر الاتصال بجهاز البصمة.\nيرجى التأكد من تشغيل الجهاز وتوصيله بالشبكة.", "تنبيه الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            allRawLogs.Clear();
            processedRecords.Clear();
            employeeNames.Clear();

            try
            {
                // جلب الأسماء من قاعدة بيانات SQL Server
                string dbError = string.Empty;
                employeeNames = DbHelper.GetEmployeesLookup(out dbError);

                zk.EnableDevice(1, false);

                // فحص الأسماء المخزنة في جهاز البصمة كخيار احتياطي
                zk.ReadAllUserID(1);
                string devNum, devName, devPwd;
                int devPriv;
                bool devEn;
                while (zk.SSR_GetAllUserInfo(1, out devNum, out devName, out devPwd, out devPriv, out devEn))
                {
                    if (!string.IsNullOrWhiteSpace(devNum))
                    {
                        string cleanNum = devNum.Trim();
                        if (!employeeNames.ContainsKey(cleanNum))
                        {
                            employeeNames[cleanNum] = !string.IsNullOrWhiteSpace(devName) ? devName.Trim() : $"موظف [{cleanNum}]";
                        }
                    }
                }

                // سحب حركات البصمة
                if (zk.ReadGeneralLogData(1))
                {
                    string enrollNumber;
                    int verifyMode, inOutMode, year, month, day, hour, minute, second, workCode = 0;

                    while (zk.SSR_GetGeneralLogData(1, out enrollNumber, out verifyMode, out inOutMode, out year, out month, out day, out hour, out minute, out second, ref workCode))
                    {
                        if (string.IsNullOrWhiteSpace(enrollNumber)) continue;
                        enrollNumber = enrollNumber.Trim();

                        DateTime punchTime;
                        try
                        {
                            punchTime = new DateTime(year, month, day, hour, minute, second);
                        }
                        catch
                        {
                            continue;
                        }

                        string empName = employeeNames.ContainsKey(enrollNumber) ? employeeNames[enrollNumber] : $"موظف [{enrollNumber}]";

                        allRawLogs.Add(new RawLogRecord
                        {
                            EnrollNumber = enrollNumber,
                            EmployeeName = empName,
                            PunchTime = punchTime,
                            VerifyMode = verifyMode
                        });
                    }
                }

                // تطبيق الفرز والتجميع التتابعي
                int duplicateThreshold = (int)nudDuplicateMinutes.Value;
                var groupedByEmp = allRawLogs.GroupBy(l => l.EnrollNumber);

                foreach (var empGroup in groupedByEmp)
                {
                    var sortedPunches = empGroup.OrderBy(p => p.PunchTime).ToList();

                    // استبعاد الحركات المكررة خلال عدد الدقائق المحدد
                    var cleanPunches = new List<RawLogRecord>();
                    foreach (var punch in sortedPunches)
                    {
                        if (cleanPunches.Count == 0)
                        {
                            cleanPunches.Add(punch);
                        }
                        else
                        {
                            var last = cleanPunches[cleanPunches.Count - 1];
                            if ((punch.PunchTime - last.PunchTime).TotalMinutes >= duplicateThreshold)
                            {
                                cleanPunches.Add(punch);
                            }
                        }
                    }

                    // ربط كل حركتين كـ (حضور ───← انصراف)
                    for (int i = 0; i < cleanPunches.Count; i += 2)
                    {
                        var checkIn = cleanPunches[i];
                        RawLogRecord checkOut = (i + 1 < cleanPunches.Count) ? cleanPunches[i + 1] : null;

                        processedRecords.Add(new DailyAttendanceModel
                        {
                            EnrollNumber = checkIn.EnrollNumber,
                            EmployeeName = checkIn.EmployeeName,
                            CheckInTime = checkIn.PunchTime,
                            CheckOutTime = checkOut?.PunchTime
                        });
                    }
                }

                ApplyViewFilter();
                MessageBox.Show($"تم سحب الحركات ومعالجتها بنجاح.\n\n" +
                                $"• إجمالي الحركات المسجلة: {allRawLogs.Count}\n" +
                                $"• إجمالي فترات الدوام المحسوبة: {processedRecords.Count}",
                                "اكتمال المعالجة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء قراءة ومعالجة الحركات:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                zk.EnableDevice(1, true);
                DisconnectDevice();
                UpdateStatusBadge(true);
                Cursor.Current = Cursors.Default;
            }
        }

        private void ApplyViewFilter()
        {
            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1);
            string search = txtSearch.Text.Trim();

            if (cmbReportType.SelectedIndex == 0)
            {
                var filtered = processedRecords.Where(t =>
                    ((t.CheckInTime >= fromDate && t.CheckInTime <= toDate) ||
                     (t.CheckOutTime.HasValue && t.CheckOutTime.Value >= fromDate && t.CheckOutTime.Value <= toDate)) &&
                    (string.IsNullOrEmpty(search) || t.EnrollNumber.Contains(search) || t.EmployeeName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                ).OrderByDescending(t => t.CheckInTime).ToList();

                dgvMain.DataSource = null;
                dgvMain.DataSource = filtered;

                double totalHours = filtered.Sum(t => t.TotalHours);
                if (lblRecordCount != null)
                    lblRecordCount.Text = $"عدد السجلات: {filtered.Count} | إجمالي ساعات العمل: {totalHours:F1} ساعة";
            }
            else
            {
                var filteredRaw = allRawLogs.Where(l =>
                    l.PunchTime >= fromDate && l.PunchTime <= toDate &&
                    (string.IsNullOrEmpty(search) || l.EnrollNumber.Contains(search) || l.EmployeeName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                ).OrderByDescending(l => l.PunchTime).ToList();

                dgvMain.DataSource = null;
                dgvMain.DataSource = filteredRaw;

                if (lblRecordCount != null)
                    lblRecordCount.Text = $"إجمالي الحركات الخام: {filteredRaw.Count}";
            }
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetupColumns();
            ApplyViewFilter();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyViewFilter();
        }

        // =========================================================================
        // تصدير نقي ومباشر كجدول Excel حقيقي ونظيف بدون أي وسوم تشويه
        // =========================================================================

        // =========================================================================
        // تصدير مباشر إلى ملف Excel أصلي (.xlsx) بدون أي رسائل تحذيرية نهائياً
        // =========================================================================
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvMain.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات معروضة في الجدول لتصديرها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                string reportName = cmbReportType.SelectedIndex == 0 ? "تقرير_الحضور_والانصراف" : "سجل_حركات_البصمة";
                sfd.Filter = "ملف إكسل (*.xlsx)|*.xlsx";
                sfd.FileName = $"{reportName}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    try
                    {
                        ExportToNativeExcel(sfd.FileName);
                        MessageBox.Show("تم تصدير ملف الإكسل بنجاح.", "نجاح التصدير", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("حدث خطأ أثناء تصدير الملف:\n" + ex.Message, "خطأ في التصدير", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        Cursor.Current = Cursors.Default;
                    }
                }
            }
        }

        private void ExportToNativeExcel(string filePath)
        {
            Type excelType = Type.GetTypeFromProgID("Excel.Application");
            if (excelType == null)
            {
                MessageBox.Show("برنامج Microsoft Excel غير مثبت على هذا الجهاز لإتمام التصدير.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dynamic excelApp = Activator.CreateInstance(excelType);
            try
            {
                excelApp.Visible = false;
                excelApp.DisplayAlerts = false;

                dynamic workbook = excelApp.Workbooks.Add();
                dynamic worksheet = workbook.ActiveSheet;

                // 1. ضبط اتجاه الشيت من اليمين إلى اليسار (عربي)
                worksheet.DisplayRightToLeft = true;

                var visibleCols = dgvMain.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();

                // 2. كتابة عناوين الأعمدة
                for (int col = 0; col < visibleCols.Count; col++)
                {
                    worksheet.Cells[1, col + 1] = visibleCols[col].HeaderText;
                }

                // 3. تنسيق الهيدر (خلفية كحلية، خط أبيض عريض، توسيط، ارتفاع مناسب)
                dynamic headerRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, visibleCols.Count]];
                headerRange.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(44, 62, 80));
                headerRange.Font.Color = ColorTranslator.ToOle(Color.White);
                headerRange.Font.Bold = true;
                headerRange.Font.Name = "Tahoma";
                headerRange.Font.Size = 10;
                headerRange.HorizontalAlignment = -4108; // xlCenter
                headerRange.VerticalAlignment = -4108;   // xlCenter
                headerRange.RowHeight = 28;

                // 4. كتابة صفوف البيانات دفعة واحدة عبر مصفوفة لتسريع الأداء
                int rowCount = dgvMain.Rows.Count;
                if (rowCount > 0)
                {
                    object[,] data = new object[rowCount, visibleCols.Count];

                    for (int r = 0; r < rowCount; r++)
                    {
                        DataGridViewRow row = dgvMain.Rows[r];
                        if (row.IsNewRow) continue;

                        for (int c = 0; c < visibleCols.Count; c++)
                        {
                            data[r, c] = row.Cells[visibleCols[c].Index].Value?.ToString() ?? "";
                        }
                    }

                    dynamic dataRange = worksheet.Range[worksheet.Cells[2, 1], worksheet.Cells[rowCount + 1, visibleCols.Count]];
                    dataRange.NumberFormat = "@"; // حفظ القيم كنصوص لحماية الأرقام الوظيفية والتواريخ
                    dataRange.Value2 = data;
                    dataRange.Font.Name = "Tahoma";
                    dataRange.Font.Size = 9.5;
                    dataRange.HorizontalAlignment = -4108;
                    dataRange.VerticalAlignment = -4108;

                    // تطبيق حدود الجدول (Borders)
                    dataRange.Borders.LineStyle = 1;
                    dataRange.Borders.Color = ColorTranslator.ToOle(Color.FromArgb(203, 213, 225));
                }

                headerRange.Borders.LineStyle = 1;
                headerRange.Borders.Color = ColorTranslator.ToOle(Color.FromArgb(148, 163, 184));

                // محاذاة العرض التلقائي للأعمدة
                worksheet.Columns.AutoFit();

                // 5. الحفظ كملف Excel حقيقي رسمي (.xlsx)
                // الكود 51 يمثل تنسيق مصنف Excel القياسي (xlOpenXMLWorkbook)
                workbook.SaveAs(filePath, 51);
                workbook.Close();
            }
            finally
            {
                excelApp.Quit();
                System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
            }
        }
        private string EscapeXml(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            return input.Replace("&", "&amp;")
                        .Replace("<", "&lt;")
                        .Replace(">", "&gt;")
                        .Replace("\"", "&quot;")
                        .Replace("'", "&apos;");
        }
    }
}