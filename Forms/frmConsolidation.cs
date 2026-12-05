using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DF_Manager.Models;
using DF_Manager.Services;

namespace DF_Manager
{
    /// <summary>
    /// شاشة إدارة وفحص قوالب البصمات والمستخدمين المسجلين في جهاز البصمة
    /// </summary>
    public partial class frmConsolidation : BaseDeviceForm
    {
        #region الحقول والخدمات

        private readonly ConsolidationService _consolidationService = new ConsolidationService();
        private List<DeviceEmployeeModel> _currentEmployeesList = new List<DeviceEmployeeModel>();
        private bool _selectAllToggle = false;
        private Font _gridBoldFont;

        // متغيرات الترتيب عند النقر على رؤوس الأعمدة
        private string _currentSortColumn = "";
        private bool _isAscending = true;

        #endregion

        #region البناء والتهيئة

        public frmConsolidation()
        {
            InitializeComponent();
        }

        private void frmConsolidation_Load(object sender, EventArgs e)
        {
            this.Text = "إدارة قوالب البصمات والمستخدمين";
            if (lblFormTitle != null)
                lblFormTitle.Text = this.Text;

            // إخفاء شريط أدوات BaseForm لأن هذه الشاشة تستخدم شريط خيارات مخصص متكامل
            ShowToolbar = false;

            pnlConsolidationBar.BringToFront();
            dgvMain.BringToFront();

            DateTime today = DateTime.Now.Date;
            dtpFilterFrom.Value = today.AddYears(-2);
            dtpFilterTo.Value = today;

            if (cmbSearchColumn.Items.Count > 0)
                cmbSearchColumn.SelectedIndex = 0;

            // تعيين الأيقونات الفخمة للشاشة وكافة الأزرار
            this.Icon = DF_Manager.Helpers.IconHelper.GetConsolidationIcon();
            btnFetchData.Image = DF_Manager.Helpers.IconHelper.GetRefreshIcon();
            btnSelectAll.Image = DF_Manager.Helpers.IconHelper.GetSelectAllIcon();
            btnUploadToDevice.Image = DF_Manager.Helpers.IconHelper.GetUploadIcon();
            btnExportToExcel.Image = DF_Manager.Helpers.IconHelper.GetExportExcelIcon();
            btnImportExcel.Image = DF_Manager.Helpers.IconHelper.GetImportExcelIcon();
            btnExportDat.Image = DF_Manager.Helpers.IconHelper.GetExportDatIcon();
            btnClearAttendanceLogs.Image = DF_Manager.Helpers.IconHelper.GetClearIcon();
            btnDeleteSelected.Image = DF_Manager.Helpers.IconHelper.GetDeleteIcon();

            ConfigureDataGridView();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            dgvMain.ClearSelection();
            dgvMain.CurrentCell = null;
        }

        #endregion

        #region إعداد أعمدة الجدول والتنسيق المرئي

        private void ConfigureDataGridView()
        {
            dgvMain.ReadOnly = false;
            dgvMain.AutoGenerateColumns = false;
            dgvMain.Columns.Clear();

            // ضبط حدود وألوان الخلايا لتكون واضحة ومفصولة تماماً
            dgvMain.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvMain.GridColor = Color.FromArgb(203, 213, 225); // Slate 300
            dgvMain.RowTemplate.Height = 32;
            dgvMain.ColumnHeadersHeight = 36;

            // عمود التحديد
            dgvMain.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colSelect",
                HeaderText = "تحديد",
                DataPropertyName = "IsSelected",
                Width = 55,
                ReadOnly = false,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            // أعمدة بيانات المستخدمين الأساسية
            AddGridColumn("colEnroll", "الرقم الوظيفي", "EnrollNumber", 105);
            AddGridColumn("colDeviceName", "الاسم على الجهاز", "NameOnDevice", 150);
            AddGridColumn("colName", "الاسم في نظام HR", "EmployeeName", 185);

            // أعمدة البصمات والحركات في المقدمة لمعرفة معلومات البصمات والتواريخ بوضوح
            AddGridColumn("colFpCount", "عدد البصمات", "FingerprintCount", 95);
            AddGridColumn("colFpSummary", "معلومات البصمات", "FingerprintSummary", 175);
            AddGridColumn("colLastPunch", "تاريخ ووقت الحركة", "LastPunchTime", 150);
            AddGridColumn("colStatus", "حالة السجل / المصدر", "StatusText", 130);

            AddGridColumn("colPrivilege", "الصلاحية", "PrivilegeText", 105);
            AddGridColumn("colEnabled", "حالة الحساب", "IsEnabled", 85);
            AddGridColumn("colCard", "رقم البطاقة", "CardNumber", 105);
            AddGridColumn("colPassword", "كلمة المرور", "Password", 85);
            AddGridColumn("colExistsInHR", "المطابقة مع SQL", "ExistsInHR", 110);

            // قوالب البصمات العشرة (0 إلى 9)
            for (int i = 0; i < 10; i++)
            {
                AddGridColumn($"colFp_{i}", $"بصمة {i}", $"FP_{i}", 90);
            }

            _gridBoldFont = new Font(dgvMain.Font, FontStyle.Bold);
            dgvMain.CellFormatting += dgvMain_CellFormatting;
            dgvMain.ColumnHeaderMouseClick += dgvMain_ColumnHeaderMouseClick;

            dgvMain.DataBindingComplete += (s, e) =>
            {
                dgvMain.ClearSelection();
                dgvMain.CurrentCell = null;
            };

            dgvMain.DataError += (s, e) => { e.ThrowException = false; };

            dgvMain.CellContentClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvMain.Columns[e.ColumnIndex].Name == "colSelect")
                {
                    dgvMain.CommitEdit(DataGridViewDataErrorContexts.Commit);
                    UpdateRecordCount();
                }
            };
        }

        private void AddGridColumn(string name, string header, string property, int width)
        {
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = property,
                Width = width,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Programmatic
            });
        }

        private void dgvMain_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvMain.Rows.Count) return;

            string colName = dgvMain.Columns[e.ColumnIndex].Name;

            // تنسيق أعمدة قوالب البصمات (0-9)
            if (colName.StartsWith("colFp_"))
            {
                if (e.Value != null && !string.IsNullOrEmpty(e.Value.ToString()))
                {
                    e.Value = "مسجلة";
                    e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);
                    e.CellStyle.Font = _gridBoldFont;
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else
                {
                    e.Value = "-";
                    e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                e.FormattingApplied = true;
                return;
            }

            // تلوين عمود مطابقة قاعدة بيانات HR
            if (colName == "colExistsInHR")
            {
                if (e.Value is bool exists)
                {
                    e.Value = exists ? "نعم" : "غير موجود";
                    e.CellStyle.ForeColor = exists ? Color.FromArgb(16, 185, 129) : Color.FromArgb(239, 68, 68);
                    e.CellStyle.Font = _gridBoldFont;
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    e.FormattingApplied = true;
                }
                return;
            }

            // تلوين حالة الحساب (مفعل / معطل)
            if (colName == "colEnabled")
            {
                if (e.Value is bool en)
                {
                    e.Value = en ? "مفعل" : "معطل";
                    e.CellStyle.ForeColor = en ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = _gridBoldFont;
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    e.FormattingApplied = true;
                }
                return;
            }

            // تمييز المشرفين باللون الأحمر
            if (colName == "colPrivilege" && e.Value != null && e.Value.ToString().Contains("مشرف"))
            {
                e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                e.CellStyle.Font = _gridBoldFont;
                return;
            }

            // تلوين وإيضاح إجمالي عدد البصمات المسجلة
            if (colName == "colFpCount" && e.Value is int count)
            {
                if (count > 0)
                {
                    e.Value = count == 1 ? "بصمة واحدة (1)" : (count == 2 ? "بصمتان (2)" : $"{count} بصمات");
                    e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);
                    e.CellStyle.Font = _gridBoldFont;
                }
                else
                {
                    e.Value = "لا توجد بصمات";
                    e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                }
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                e.FormattingApplied = true;
                return;
            }

            // تلوين وتنسيق ملخص وتفاصيل البصمات المستوردة
            if (colName == "colFpSummary" && e.Value != null)
            {
                string summary = e.Value.ToString();
                if (!summary.Contains("لا توجد"))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(13, 148, 136); // Teal
                    e.CellStyle.Font = _gridBoldFont;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                }
                e.FormattingApplied = true;
                return;
            }

            // تنسيق تاريخ آخر حركة بصمة
            if (colName == "colLastPunch")
            {
                if (e.Value == null || (e.Value is DateTime dt && dt == DateTime.MinValue))
                {
                    e.Value = "لا توجد حركات";
                    e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                    e.FormattingApplied = true;
                }
                else if (e.Value is DateTime validDate)
                {
                    e.Value = validDate.ToString("yyyy-MM-dd  hh:mm tt");
                    e.FormattingApplied = true;
                }
            }
        }

        #endregion

        #region العمليات الأساسية عبر طبقة الخدمات (Services)

        /// <summary>
        /// 1. قراءة وفحص الجهاز وفق معايير الخمول المحددة
        /// </summary>
        private void btnFetchData_Click(object sender, EventArgs e)
        {
            OnRefreshData();
        }

        protected override void OnRefreshData()
        {
            if (!ConnectDevice())
            {
                ShowWarning("تعذر الاتصال بجهاز البصمة. يرجى التأكد من تشغيل الجهاز وتوصيله بالشبكة.");
                return;
            }

            SetBusy(true, "⏳ جاري قراءة بيانات وبصمات المستخدمين من الجهاز...");
            _currentEmployeesList.Clear();
            _selectAllToggle = false;
            btnSelectAll.Text = "تحديد الكل";

            var options = new ConsolidationFilterOptions
            {
                ShowAllUsers = chkShowAllUsers.Checked,
                FilterByDays = !chkShowAllUsers.Checked && rdoDays.Checked,
                InactiveDays = (int)nudDays.Value,
                FilterByDateRange = !chkShowAllUsers.Checked && rdoDateRange.Checked,
                DateFrom = dtpFilterFrom.Value.Date,
                DateTo = dtpFilterTo.Value.Date
            };

            try
            {
                var scanResult = _consolidationService.ScanDeviceEmployees(zk, options, status =>
                {
                    SetStatus(status);
                });

                if (!scanResult.IsSuccess)
                {
                    ShowError("حدث خطأ أثناء فحص الجهاز:\n" + scanResult.ErrorMessage);
                    return;
                }

                _currentEmployeesList = scanResult.Employees;
                ApplyFilter();

                string msg = options.ShowAllUsers
                    ? $"تم جلب كافة مستخدمي الجهاز بنجاح ({_currentEmployeesList.Count} مستخدم)."
                    : $"تم جلب المستخدمين بنجاح ({_currentEmployeesList.Count} مستخدم | النشطون المستبعدون: {scanResult.ActiveExcludedCount}).";

                // تحذير غير حاسم: تعذر قراءة أسماء الموظفين من قاعدة البيانات
                if (!string.IsNullOrWhiteSpace(scanResult.DatabaseWarning))
                {
                    msg += "\n\n⚠️ تنبيه: تعذّر جلب أسماء الموظفين من قاعدة بيانات نظام الموارد البشرية،\n" +
                           "وتم عرض الأسماء المسجلة على الجهاز فقط.\n" +
                           "تفاصيل الخطأ: " + scanResult.DatabaseWarning;
                }

                ShowSuccess(msg);
            }
            finally
            {
                SetBusy(false);
                UpdateRecordCount();
            }
        }

        /// <summary>
        /// 2. نقل قوالب البصمات إلى جهاز البصمة مع حماية المسجلين مسبقاً
        /// </summary>
        private void btnUploadToDevice_Click(object sender, EventArgs e)
        {
            dgvMain.EndEdit();

            var selected = _currentEmployeesList.Where(x => x.IsSelected).ToList();
            if (selected.Count == 0)
            {
                ShowWarning("يرجى تحديد مستخدم واحد على الأقل عبر عمود (تحديد) لنقله إلى الجهاز.");
                return;
            }

            string msg = $"سيتم إرسال بيانات وقوالب بصمات الأصابع لـ ({selected.Count}) موظف إلى جهاز البصمة.\n\n" +
                         "• سيتم حفظ وتحديث بيانات المستخدمين وقوالب بصماتهم في ذاكرة الجهاز.\n\n" +
                         "هل تريد الاستمرار؟";

            if (!Confirm(msg, "تأكيد إرسال البيانات وقوالب البصمات للجهاز")) return;

            if (!ConnectDevice()) return;

            // ---------------------------------------------------------------
            // 1) فحص الأرقام الوظيفية الموجودة مسبقاً على الجهاز قبل النقل
            // ---------------------------------------------------------------
            List<DeviceEmployeeModel> conflicted;
            List<DeviceEmployeeModel> toUpload;

            SetBusy(true, "🔍 جاري فحص الأرقام الوظيفية الموجودة مسبقاً على الجهاز...");
            try
            {
                var existing = _consolidationService.GetDeviceExistingUsers(zk);
                conflicted = selected.Where(x => existing.Contains(x.EnrollNumber ?? string.Empty)).ToList();
                toUpload = selected.Where(x => !existing.Contains(x.EnrollNumber ?? string.Empty)).ToList();
            }
            catch (Exception ex)
            {
                ShowError("تعذّر فحص بيانات المستخدمين الحالية على الجهاز:\n" + ex.Message);
                return;
            }
            finally
            {
                SetBusy(false);
            }

            HashSet<string> replaceTemplatesFor = null;

            if (conflicted.Count > 0)
            {
                string details = string.Join("\n", conflicted.Take(10).Select(x =>
                    $"• [{x.EnrollNumber}] {(string.IsNullOrWhiteSpace(x.NameOnDevice) ? x.EmployeeName : x.NameOnDevice)}"));

                if (conflicted.Count > 10)
                    details += $"\n... و{conflicted.Count - 10} آخرين.";

                string question =
                    $"⚠️ يوجد ({conflicted.Count}) موظف من المحددين مسجّل مسبقاً على الجهاز:\n\n{details}\n\n" +
                    "اختر طريقة المعالجة:\n\n" +
                    "• (نعم) تحديث بياناتهم واستبدال بصماتهم القديمة بالبصمات الجديدة.\n" +
                    "• (لا) تجاهلهم والاكتفاء بإرسال غير المسجلين فقط.\n" +
                    "• (إلغاء) التراجع عن العملية بالكامل.";

                DialogResult choice = MessageBox.Show(this, question, "تعارض في الأرقام الوظيفية",
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);

                if (choice == DialogResult.Cancel) return;

                if (choice == DialogResult.Yes)
                {
                    // تحديث الموجودين: حذف بصماتهم القديمة أولاً لمنع اختلاط القوالب
                    replaceTemplatesFor = new HashSet<string>(
                        conflicted.Select(x => (x.EnrollNumber ?? string.Empty).Trim()),
                        StringComparer.OrdinalIgnoreCase);
                }
                else
                {
                    // تجاهل الموجودين على الجهاز والاكتفاء بغير المسجلين
                    replaceTemplatesFor = null;
                    toUpload = selected.Where(x => !conflicted.Contains(x)).ToList();

                    if (toUpload.Count == 0)
                    {
                        ShowWarning("كل الموظفين المحددين مسجّلون مسبقاً على الجهاز، ولم يتم اختيار أي إجراء للتحديث.\nلم يتم إرسال أي بيانات.");
                        return;
                    }
                }
            }

            // تعطيل الأزرار أثناء العملية لمنع الضغط المزدوج
            SetActionButtonsEnabled(false);
            SetBusy(true, "🚀 جاري إرسال البيانات وقوالب البصمات إلى جهاز البصمة بسرعة فائقة...");

            try
            {
                // الـ SDK هو COM/STA يجب تشغيله على UI Thread مباشرة
                // تحديث الواجهة محدود بـ 120ms داخل الـ Service تلقائياً
                var uploadResult = _consolidationService.UploadEmployeesToDevice(zk, toUpload, (current, total, enroll) =>
                {
                    ShowProgress(current, total);
                    SetStatus($"🚀 جاري إرسال المستخدم {enroll}... [{current}/{total}]");
                }, replaceTemplatesFor);

                if (!uploadResult.IsSuccess)
                {
                    ShowError("حدث خطأ أثناء كتابة البيانات للجهاز:\n" + uploadResult.ErrorMessage);
                    return;
                }

                string summary = $"اكتملت العملية بنجاح.\n\n• تم إرسال وحفظ بيانات ({uploadResult.SuccessUsersCount}) موظف.\n• تم رفع وحفظ ({uploadResult.TotalTemplatesUploaded}) قالب بصمة في الجهاز.";

                if (conflicted.Count > 0 && replaceTemplatesFor != null)
                    summary += $"\n\n🔄 تم استبدال البصمات القديمة لـ ({conflicted.Count}) موظف كان مسجلاً مسبقاً.";

                if (uploadResult.FailedUsers.Count > 0)
                {
                    summary += $"\n\n⚠️ تعذّر حفظ ({uploadResult.FailedUsers.Count}) موظف:";
                    summary += "\n" + string.Join("\n", uploadResult.FailedUsers.Take(10));
                    if (uploadResult.FailedUsers.Count > 10)
                        summary += $"\n... و{uploadResult.FailedUsers.Count - 10} آخرين.";
                }

                ShowSuccess(summary);
            }
            finally
            {
                SetBusy(false);
                HideProgress();
                SetActionButtonsEnabled(true);
                UpdateRecordCount();
            }
        }

        /// <summary>
        /// 3. حذف بيانات المستخدمين المحددين من الجهاز
        /// </summary>
        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            dgvMain.EndEdit();

            var selected = _currentEmployeesList.Where(x => x.IsSelected).ToList();
            if (selected.Count == 0)
            {
                ShowWarning("يرجى تحديد مستخدم واحد على الأقل عبر عمود (تحديد) لحذفه من الجهاز.");
                return;
            }

            if (!Confirm($"هل أنت متأكد من حذف الموظفين المحددين وعددهم ({selected.Count}) من ذاكرة جهاز البصمة نهائياً؟\n(ملاحظة: سجلات الحركات التاريخية لن تتأثر).", "تأكيد حذف المحدد من الجهاز"))
                return;

            if (!ConnectDevice()) return;

            // تعطيل الأزرار أثناء العملية لمنع الضغط المزدوج
            SetActionButtonsEnabled(false);
            SetBusy(true, "🗑️ جاري حذف المستخدمين المحددين من جهاز البصمة بسرعة...");

            try
            {
                // الـ SDK هو COM/STA يجب تشغيله على UI Thread مباشرة
                // تحديث الواجهة محدود بـ 120ms داخل الـ Service تلقائياً
                List<string> deletedIds, failedIds;
                int deletedCount = _consolidationService.DeleteEmployeesFromDevice(zk, selected, (current, total, enroll) =>
                {
                    ShowProgress(current, total);
                    SetStatus($"🗑️ جاري حذف المستخدم {enroll}... ({current}/{total})");
                }, out deletedIds, out failedIds);

                var deletedSet = new HashSet<string>(deletedIds, StringComparer.OrdinalIgnoreCase);
                _currentEmployeesList.RemoveAll(x => deletedSet.Contains(x.EnrollNumber));
                ApplyFilter();

                if (failedIds.Count > 0)
                {
                    string failedList = string.Join("\n", failedIds.Take(10));
                    if (failedIds.Count > 10) failedList += $"\n... و{failedIds.Count - 10} آخرين.";
                    ShowWarning($"تم حذف ({deletedCount}) موظف من أصل ({selected.Count}).\n\n⚠️ تعذّر حذف ({failedIds.Count}) مستخدم:\n{failedList}");
                }
                else
                {
                    ShowSuccess($"تم حذف بيانات ({deletedCount}) موظف بنجاح من الجهاز.");
                }
            }
            finally
            {
                SetBusy(false);
                HideProgress();
                SetActionButtonsEnabled(true);
            }
        }

        /// <summary>
        /// 4. تصدير المستخدمين المحددين مع بصماتهم العشرة إلى Excel
        /// </summary>
        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            ExportSelectedToExcel();
        }

        protected override void ExportSelectedToExcel()
        {
            dgvMain.EndEdit();

            var selectedEmployees = _currentEmployeesList.Where(x => x.IsSelected).ToList();
            if (selectedEmployees.Count == 0)
            {
                if (_currentEmployeesList.Count > 0)
                {
                    if (Confirm($"لم يتم تحديد موظفين عبر مربع الاختيار.\nهل تريد تصدير بيانات وقوالب كافة الموظفين المعروضين وعددهم ({_currentEmployeesList.Count}) إلى ملف Excel؟", "تصدير كافة الموظفين"))
                    {
                        selectedEmployees = _currentEmployeesList.ToList();
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    ShowWarning("لا توجد بيانات موظفين أو قوالب بصمات معروضة لتصديرها.");
                    return;
                }
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "ملف إكسل (*.xlsx)|*.xlsx";
                sfd.FileName = $"بيانات_مستخدمي_البصمة_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                SetBusy(true, "⏳ جاري تصدير ملف الإكسل...");

                try
                {
                    _consolidationService.ExportConsolidationToExcel(selectedEmployees, sfd.FileName);
                    ShowSuccess($"تم تصدير ({selectedEmployees.Count}) موظف مع قوالب بصماتهم إلى Excel بنجاح.");
                }
                catch (Exception ex)
                {
                    ShowError("فشل تصدير الملف:\n" + ex.Message);
                }
                finally
                {
                    SetBusy(false);
                    UpdateRecordCount();
                }
            }
        }

        /// <summary>
        /// 5. استيراد المستخدمين وقوالب بصماتهم من ملف Excel أو DAT
        /// </summary>
        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ملفات قوالب البصمات (Excel و DAT)|*.xlsx;*.dat|ملفات إكسل (*.xlsx)|*.xlsx|ملفات حزم البصمات (*.dat)|*.dat";
                ofd.Title = "اختر ملف Excel أو DAT لاستيراد قوالب البصمات منه";

                if (ofd.ShowDialog() != DialogResult.OK) return;

                SetBusy(true, "⏳ جاري قراءة ملف البصمات...");

                try
                {
                    string ext = System.IO.Path.GetExtension(ofd.FileName).ToLower();
                    List<DeviceEmployeeModel> imported;
                    if (ext == ".dat")
                    {
                        imported = _consolidationService.ImportTemplatesFromDat(ofd.FileName);
                    }
                    else
                    {
                        imported = _consolidationService.ImportEmployeesFromExcel(ofd.FileName);
                    }

                    if (imported == null || imported.Count == 0)
                    {
                        ShowWarning("الملف المحدد فارغ أو لا يحتوي على سجلات وقوالب بصمات صالحة.");
                        return;
                    }

                    // استيراد كافة الموظفين مباشرة دون استبعاد
                    _currentEmployeesList = imported;
                    foreach (var emp in _currentEmployeesList)
                    {
                        emp.IsSelected = true;
                    }
                    _selectAllToggle = true;
                    btnSelectAll.Text = "إلغاء التحديد";
                    ApplyFilter();

                    int totalTemplates = imported.Sum(x => x.FingerprintCount);
                    ShowSuccess($"✅ تم استيراد بيانات وقوالب ({imported.Count}) موظف بنجاح بإجمالي ({totalTemplates}) قالب بصمة وعرضهم في الجدول.\n\n• تم تحديد جميع الموظفين تلقائياً، يمكنك الآن الضغط على زر 'إرسال للجهاز' لنقلهم إلى جهاز البصمة فوراً.");
                }
                catch (Exception ex)
                {
                    ShowError("فشل استيراد الملف:\n" + ex.Message);
                }
                finally
                {
                    SetBusy(false);
                    UpdateRecordCount();
                }
            }
        }

        private void btnExportDat_Click(object sender, EventArgs e)
        {
            dgvMain.EndEdit();

            var employees = _currentEmployeesList.Where(employee => employee.IsSelected).ToList();
            if (employees.Count == 0)
            {
                if (_currentEmployeesList.Count == 0)
                {
                    ShowWarning("يرجى جلب بيانات الموظفين من الجهاز أولاً.");
                    return;
                }

                if (!Confirm($"لم يتم تحديد موظفين. هل تريد تصدير حركات الدخول لكافة الموظفين الذين تم جلبهم وعددهم ({_currentEmployeesList.Count})؟",
                    "تصدير حركات الدخول"))
                    return;

                employees = _currentEmployeesList;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "ملف حركات الدخول (*.dat)|*.dat";
                dialog.Title = "تصدير حركات الدخول";
                dialog.FileName = $"Attendance_CheckIn_{DateTime.Now:yyyyMMdd_HHmm}.dat";

                if (dialog.ShowDialog() != DialogResult.OK || !ConnectDevice())
                    return;

                var employeeNumbers = new HashSet<string>(
                    employees.Select(employee => employee.EnrollNumber), StringComparer.OrdinalIgnoreCase);
                var attendanceService = new AttendanceService();
                SetBusy(true, "جاري قراءة حركات الدخول من الجهاز...");

                try
                {
                    if (!attendanceService.FetchAndProcessAttendanceLogs(zk, 0, out var logs, out _, out var error,
                        checkInOnly: true))
                    {
                        ShowError("تعذرت قراءة حركات الدخول:\n" + error);
                        return;
                    }

                    var selectedLogs = logs.Where(log => employeeNumbers.Contains(log.EnrollNumber)).ToList();
                    if (selectedLogs.Count == 0)
                    {
                        ShowWarning("لا توجد حركات دخول للموظفين المطلوب تصدير حركاتهم.");
                        return;
                    }

                    if (attendanceService.ExportAttendanceLogsToFile(selectedLogs, dialog.FileName, out error))
                        ShowSuccess($"تم تصدير {selectedLogs.Count} حركة دخول إلى ملف DAT.");
                    else
                        ShowError("تعذر حفظ ملف حركات الدخول:\n" + error);
                }
                finally
                {
                    SetBusy(false);
                    UpdateRecordCount();
                }
            }
        }

        /// <summary>
        /// 7. مسح وحذف كافة سجلات وحركات بصمات الدخول والخروج من ذاكرة جهاز البصمة وتصفيرها
        /// </summary>
        private void btnClearAttendanceLogs_Click(object sender, EventArgs e)
        {
            if (!Confirm("⚠️ تحذير هـام:\n\nهل أنت متأكد من حذف ومسح كافة حركات وبصمات الدخول والخروج (سجلات الحضور والانصراف) من ذاكرة جهاز البصمة؟\n\n(ملاحظة: حسابات الموظفين وقوالب بصمات الأصابع لن تتأثر، سيتم فقط تصفير ومسح سجلات الحركات التاريخية).", "تأكيد مسح حركات الدخول والخروج"))
                return;

            if (!ConnectDevice())
            {
                if (Confirm("جهاز البصمة غير متصل حالياً.\nهل تريد تصفير وإخفاء حركات الدخول والخروج من الشاشة المعروضة فقط؟", "تصفير من الشاشة"))
                {
                    foreach (var emp in _currentEmployeesList)
                    {
                        emp.LastPunchTime = null;
                        emp.PunchCountInPeriod = 0;
                        if (emp.StatusText != null && emp.StatusText.Contains("DAT"))
                            emp.StatusText = "تم مسح حركات الدخول والخروج";
                    }
                    ApplyFilter();
                    ShowSuccess("تم تصفير حركات الدخول والخروج من الشاشة.");
                }
                return;
            }

            SetBusy(true, "⏳ جاري مسح وتصفير حركات بصمات الدخول والخروج من ذاكرة الجهاز...");

            try
            {
                string error;
                bool ok = _consolidationService.ClearDeviceAttendanceLogs(zk, out error);

                if (ok)
                {
                    foreach (var emp in _currentEmployeesList)
                    {
                        emp.LastPunchTime = null;
                        emp.PunchCountInPeriod = 0;
                        if (emp.StatusText != null && emp.StatusText.Contains("DAT"))
                            emp.StatusText = "تم مسح حركات الدخول والخروج";
                    }
                    ApplyFilter();
                    ShowSuccess("✅ تم مسح وتصفير كافة سجلات وحركات بصمات الدخول والخروج من ذاكرة جهاز البصمة بنجاح.");
                }
                else
                {
                    ShowError("فشل مسح حركات البصمة من الجهاز:\n" + error);
                }
            }
            finally
            {
                SetBusy(false);
                UpdateRecordCount();
            }
        }

        /// <summary>
        /// 7. تحديد أو إلغاء تحديد كافة السجلات المعروضة
        /// </summary>
        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            // نحدد فقط السجلات المعروضة حالياً (بعد تطبيق البحث والتصفية)
            var currentDisplayed = dgvMain.DataSource as List<DeviceEmployeeModel>;
            if (currentDisplayed == null || currentDisplayed.Count == 0)
            {
                ShowWarning("لا توجد سجلات معروضة لتحديدها.");
                return;
            }

            _selectAllToggle = !_selectAllToggle;
            btnSelectAll.Text = _selectAllToggle ? "إلغاء التحديد" : "تحديد الكل";

            foreach (var emp in currentDisplayed)
            {
                emp.IsSelected = _selectAllToggle;
            }

            // إعادة الربط لإظهار التغيير في مربعات الاختيار
            dgvMain.EndEdit();
            ApplyFilter();
        }

        #endregion

        #region محرك الفلترة والتصفية والبحث

        private void FilterControl_Changed(object sender, EventArgs e)
        {
            bool showAll = chkShowAllUsers.Checked;
            rdoDays.Enabled = !showAll;
            nudDays.Enabled = !showAll && rdoDays.Checked;
            rdoDateRange.Enabled = !showAll;
            dtpFilterFrom.Enabled = !showAll && rdoDateRange.Checked;
            dtpFilterTo.Enabled = !showAll && rdoDateRange.Checked;
        }

        private void txtSearchFilter_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void cmbSearchColumn_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_currentEmployeesList == null) return;

            IEnumerable<DeviceEmployeeModel> query = _currentEmployeesList;

            string keyword = txtSearchFilter.Text.Trim();
            string selectedColumn = cmbSearchColumn.SelectedItem?.ToString() ?? "كافة الأعمدة";

            if (!string.IsNullOrEmpty(keyword))
            {
                switch (selectedColumn)
                {
                    case "الرقم الوظيفي":
                        query = query.Where(x => x.EnrollNumber != null && x.EnrollNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "الاسم على الجهاز":
                        query = query.Where(x => x.NameOnDevice != null && x.NameOnDevice.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "الاسم في HR":
                        query = query.Where(x => x.EmployeeName != null && x.EmployeeName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "الصلاحية":
                        query = query.Where(x => x.PrivilegeText != null && x.PrivilegeText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "رقم البطاقة":
                        query = query.Where(x => x.CardNumber != null && x.CardNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "عدد البصمات":
                        if (int.TryParse(keyword, out int targetCount))
                            query = query.Where(x => x.FingerprintCount == targetCount);
                        else if (keyword.Contains("لا") || keyword.Contains("بدون"))
                            query = query.Where(x => x.FingerprintCount == 0);
                        else if (keyword.Contains("يوجد") || keyword.Contains("مسجل"))
                            query = query.Where(x => x.FingerprintCount > 0);
                        else
                            query = query.Where(x => x.FingerprintCount.ToString().Contains(keyword));
                        break;
                    case "مدة عدم النشاط":
                        query = query.Where(x => x.StatusText != null && x.StatusText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    default: // كافة الأعمدة
                        query = query.Where(x =>
                            (x.EnrollNumber != null && x.EnrollNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            (x.NameOnDevice != null && x.NameOnDevice.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            (x.EmployeeName != null && x.EmployeeName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            (x.PrivilegeText != null && x.PrivilegeText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            (x.CardNumber != null && x.CardNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            (x.FingerprintCount.ToString().Contains(keyword)) ||
                            (x.StatusText != null && x.StatusText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                        );
                        break;
                }
            }

            var filteredList = query.ToList();

            dgvMain.DataSource = null;
            dgvMain.DataSource = filteredList;

            dgvMain.ClearSelection();
            dgvMain.CurrentCell = null;

            int selectedCount = _currentEmployeesList.Count(x => x.IsSelected);
            if (lblRecordCount != null)
                lblRecordCount.Text = $"📊 المعروض: {filteredList.Count} | المحدد: {selectedCount}";
        }

        private void dgvMain_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= dgvMain.Columns.Count) return;
            var col = dgvMain.Columns[e.ColumnIndex];
            if (col == null || col.Name == "colSelect" || string.IsNullOrEmpty(col.DataPropertyName)) return;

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

            if (_currentEmployeesList != null && _currentEmployeesList.Count > 0)
            {
                switch (prop)
                {
                    case "EnrollNumber":
                        _currentEmployeesList = _isAscending
                            ? _currentEmployeesList.OrderBy(x => long.TryParse(x.EnrollNumber, out long n) ? n : 0).ThenBy(x => x.EnrollNumber).ToList()
                            : _currentEmployeesList.OrderByDescending(x => long.TryParse(x.EnrollNumber, out long n) ? n : 0).ThenByDescending(x => x.EnrollNumber).ToList();
                        break;
                    case "NameOnDevice":
                        _currentEmployeesList = _isAscending ? _currentEmployeesList.OrderBy(x => x.NameOnDevice ?? "").ToList() : _currentEmployeesList.OrderByDescending(x => x.NameOnDevice ?? "").ToList();
                        break;
                    case "EmployeeName":
                        _currentEmployeesList = _isAscending ? _currentEmployeesList.OrderBy(x => x.EmployeeName ?? "").ToList() : _currentEmployeesList.OrderByDescending(x => x.EmployeeName ?? "").ToList();
                        break;
                    case "PrivilegeText":
                    case "Privilege":
                        _currentEmployeesList = _isAscending ? _currentEmployeesList.OrderBy(x => x.Privilege).ToList() : _currentEmployeesList.OrderByDescending(x => x.Privilege).ToList();
                        break;
                    case "IsEnabled":
                        _currentEmployeesList = _isAscending ? _currentEmployeesList.OrderBy(x => x.IsEnabled).ToList() : _currentEmployeesList.OrderByDescending(x => x.IsEnabled).ToList();
                        break;
                    case "FingerprintCount":
                        _currentEmployeesList = _isAscending ? _currentEmployeesList.OrderBy(x => x.FingerprintCount).ToList() : _currentEmployeesList.OrderByDescending(x => x.FingerprintCount).ToList();
                        break;
                    case "LastPunchTime":
                        _currentEmployeesList = _isAscending ? _currentEmployeesList.OrderBy(x => x.LastPunchTime ?? DateTime.MinValue).ToList() : _currentEmployeesList.OrderByDescending(x => x.LastPunchTime ?? DateTime.MinValue).ToList();
                        break;
                    case "StatusText":
                        _currentEmployeesList = _isAscending ? _currentEmployeesList.OrderBy(x => x.StatusText ?? "").ToList() : _currentEmployeesList.OrderByDescending(x => x.StatusText ?? "").ToList();
                        break;
                    case "ExistsInHR":
                        _currentEmployeesList = _isAscending ? _currentEmployeesList.OrderBy(x => x.ExistsInHR).ToList() : _currentEmployeesList.OrderByDescending(x => x.ExistsInHR).ToList();
                        break;
                    case "CardNumber":
                        _currentEmployeesList = _isAscending ? _currentEmployeesList.OrderBy(x => x.CardNumber ?? "").ToList() : _currentEmployeesList.OrderByDescending(x => x.CardNumber ?? "").ToList();
                        break;
                }

                ApplyFilter();

                foreach (DataGridViewColumn c in dgvMain.Columns) c.HeaderCell.SortGlyphDirection = SortOrder.None;
                col.HeaderCell.SortGlyphDirection = _isAscending ? SortOrder.Ascending : SortOrder.Descending;
            }
        }

        #endregion

        #region تعطيل وتفعيل الأزرار الرئيسية أثناء العمليات الثقيلة

        /// <summary>
        /// تعطيل أو تفعيل أزرار الإجراءات الرئيسية لمنع الضغط المزدوج أثناء التنفيذ
        /// </summary>
        private void SetActionButtonsEnabled(bool enabled)
        {
            btnUploadToDevice.Enabled = enabled;
            btnDeleteSelected.Enabled = enabled;
            btnFetchData.Enabled = enabled;
            btnSelectAll.Enabled = enabled;
            btnExportToExcel.Enabled = enabled;
            btnImportExcel.Enabled = enabled;
            btnExportDat.Enabled = enabled;
            btnClearAttendanceLogs.Enabled = enabled;
        }

        #endregion
    }
}
