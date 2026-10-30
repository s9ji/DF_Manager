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
            dtpFilterTo.Value = today.AddDays(-300);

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
            btnImportDat.Image = DF_Manager.Helpers.IconHelper.GetImportDatIcon();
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
                FilterByDays = rdoDays.Checked,
                InactiveDays = (int)nudDays.Value,
                FilterByDateRange = rdoDateRange.Checked,
                DateFrom = dtpFilterFrom.Value.Date,
                DateTo = dtpFilterTo.Value.Date
            };

            try
            {
                var scanResult = _consolidationService.ScanDeviceEmployees(zk, options, status =>
                {
                    SetStatus(status);
                    Application.DoEvents();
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

            if (!ConnectDevice()) return;

            SetBusy(true, "⏳ جاري فحص ذاكرة الجهاز للتأكد من عدم وجود تعارض...");

            try
            {
                var conflictCheck = _consolidationService.CheckConflicts(zk, selected);

                if (conflictCheck.ConflictedUsers.Count > 0)
                {
                    string conflictListText = string.Join("\n", conflictCheck.ConflictedUsers.Take(8));
                    if (conflictCheck.ConflictedUsers.Count > 8)
                        conflictListText += $"\n... بالإضافة إلى {conflictCheck.ConflictedUsers.Count - 8} مستخدمين آخرين.";

                    string msg = $"يوجد ({conflictCheck.ConflictedUsers.Count}) مستخدم مسجلين مسبقاً على الجهاز بنفس الرقم:\n\n" +
                                 $"{conflictListText}\n\n" +
                                 (conflictCheck.SafeToUpload.Count > 0
                                     ? $"هل تريد الاستمرار وإرسال المستخدمين الجدد فقط وعددهم ({conflictCheck.SafeToUpload.Count})؟"
                                     : "كافة المستخدمين المحددين مسجلون مسبقاً في الجهاز.");

                    if (conflictCheck.SafeToUpload.Count == 0)
                    {
                        ShowWarning(msg, "تعارض في أرقام المستخدمين");
                        return;
                    }

                    if (!Confirm(msg, "تعارض في أرقام المستخدمين")) return;
                }
                else
                {
                    if (!Confirm($"سيتم إرسال بيانات ({conflictCheck.SafeToUpload.Count}) موظف مع قوالب بصماتهم إلى الجهاز.\nهل تريد الاستمرار؟", "تأكيد الإرسال"))
                        return;
                }

                var uploadResult = _consolidationService.UploadEmployeesToDevice(zk, conflictCheck.SafeToUpload, (current, total, enroll) =>
                {
                    ShowProgress(current, total);
                    SetStatus($"🚀 جاري إرسال المستخدم {enroll}... [{current}/{total}]");
                    Application.DoEvents();
                });

                if (!uploadResult.IsSuccess)
                {
                    ShowError("حدث خطأ أثناء كتابة البيانات للجهاز:\n" + uploadResult.ErrorMessage);
                    return;
                }

                ShowSuccess($"اكتملت العملية بنجاح.\n\n• تم إرسال ({uploadResult.SuccessUsersCount}) موظف.\n• تم إرسال ({uploadResult.TotalTemplatesUploaded}) قالب بصمة.");
            }
            finally
            {
                SetBusy(false);
                HideProgress();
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

            SetBusy(true);

            try
            {
                List<string> deletedIds;
                int deletedCount = _consolidationService.DeleteEmployeesFromDevice(zk, selected, (current, total, enroll) =>
                {
                    ShowProgress(current, total);
                    SetStatus($"🗑️ جاري حذف المستخدم {enroll}... ({current}/{total})");
                    Application.DoEvents();
                }, out deletedIds);

                _currentEmployeesList.RemoveAll(x => deletedIds.Contains(x.EnrollNumber));
                ApplyFilter();

                ShowSuccess($"تم حذف بيانات ({deletedCount}) موظف بنجاح من الجهاز.");
            }
            finally
            {
                SetBusy(false);
                HideProgress();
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
                ShowWarning("يرجى تحديد الموظفين المطلوب تصديرهم عبر عمود (تحديد).");
                return;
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
        /// 5. استيراد المستخدمين وقوالب بصماتهم من ملف Excel مع فحص ومنع تعارض الأرقام المسجلة مسبقاً
        /// </summary>
        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ملفات إكسل (*.xlsx)|*.xlsx";
                ofd.Title = "اختر ملف Excel لاستيراد البيانات منه";

                if (ofd.ShowDialog() != DialogResult.OK) return;

                SetBusy(true, "⏳ جاري قراءة ملف الإكسل والتحقق من عدم التعارض مع الجهاز...");

                try
                {
                    var imported = _consolidationService.ImportEmployeesFromExcel(ofd.FileName);

                    if (imported.Count == 0)
                    {
                        ShowWarning("ملف الإكسل فارغ أو لا يحتوي على سجلات مطابقة.");
                        return;
                    }

                    // التحقق من الأرقام الوظيفية المسجلة مسبقاً داخل جهاز البصمة لمنع أي تعارض
                    HashSet<string> existingEnrollNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    bool isConnected = ConnectDevice();

                    if (isConnected)
                    {
                        SetStatus("🔍 جاري التحقق من أرقام المستخدمين المسجلة في جهاز البصمة...");
                        existingEnrollNumbers = _consolidationService.GetDeviceExistingUsers(zk);
                    }
                    else
                    {
                        foreach (var emp in _currentEmployeesList)
                        {
                            if (!string.IsNullOrWhiteSpace(emp.EnrollNumber))
                                existingEnrollNumbers.Add(emp.EnrollNumber.Trim());
                        }
                    }

                    var conflicted = new List<DeviceEmployeeModel>();
                    var cleanToImport = new List<DeviceEmployeeModel>();

                    foreach (var emp in imported)
                    {
                        if (existingEnrollNumbers.Contains(emp.EnrollNumber.Trim()))
                        {
                            conflicted.Add(emp);
                        }
                        else
                        {
                            cleanToImport.Add(emp);
                        }
                    }

                    // إذا وُجدت أرقام مسجلة مسبقاً، نمنع استيرادها ونعرض رسالة مفصلة بالأرقام
                    if (conflicted.Count > 0)
                    {
                        var conflictedIds = conflicted.Select(x => x.EnrollNumber.Trim()).Distinct().OrderBy(x => x).ToList();
                        string idList = string.Join("، ", conflictedIds.Take(25));
                        if (conflictedIds.Count > 25)
                            idList += $"، بالإضافة إلى ({conflictedIds.Count - 25}) أرقام أخرى";

                        string alertMessage = $"⚠️ تم منع استيراد الأرقام الوظيفية التالية لوجودهم مسبقاً داخل جهاز البصمة (منعاً لحدوث أي تعارض وتكرار):\n\n" +
                                             $"الأرقام الممنوعة: {idList}\n\n";

                        if (cleanToImport.Count > 0)
                        {
                            alertMessage += $"تم استيراد باقي الموظفين الجدد وعددهم ({cleanToImport.Count}) بنجاح وعرضهم في الجدول.";
                            ShowWarning(alertMessage, "تنبيه منع تعارض الأرقام الوظيفية");

                            _currentEmployeesList = cleanToImport;
                            _selectAllToggle = false;
                            btnSelectAll.Text = "تحديد الكل";
                            ApplyFilter();
                        }
                        else
                        {
                            alertMessage += "كافة الأرقام الوظيفية الموجودة في ملف الإكسل مسجلة مسبقاً في الجهاز، ولن يتم استيراد أي موظف مكرر منعاً للتعارض.";
                            ShowWarning(alertMessage, "تم منع الاستيراد بالكامل للتعارض");
                            return;
                        }
                    }
                    else
                    {
                        _currentEmployeesList = cleanToImport;
                        _selectAllToggle = false;
                        btnSelectAll.Text = "تحديد الكل";
                        ApplyFilter();
                        ShowSuccess($"تم استيراد ({cleanToImport.Count}) موظف بنجاح من ملف الإكسل (لا توجد أي تعارضات مع الجهاز).");
                    }
                }
                catch (Exception ex)
                {
                    ShowError("فشل استيراد ملف الإكسل:\n" + ex.Message);
                }
                finally
                {
                    SetBusy(false);
                    UpdateRecordCount();
                }
            }
        }

        /// <summary>
        /// 6. تصدير وحفظ بيانات قوالب بصمات الجهاز كحزمة ملف نصي (.dat)
        /// </summary>
        private void btnExportDat_Click(object sender, EventArgs e)
        {
            var selectedWithTemplates = _currentEmployeesList.Where(x => x.IsSelected && x.FingerprintCount > 0).ToList();
            if (selectedWithTemplates.Count == 0)
            {
                ShowWarning("لا يوجد موظفون محددون يملكون قوالب بصمات مسجلة لتصديرهم.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "ملف بيانات البصمة (*.dat)|*.dat";
                sfd.Title = "تصدير وحفظ بيانات قوالب بصمات الجهاز في ملف DAT";
                sfd.FileName = $"Templates_Backup_{DateTime.Now:yyyyMMdd}.dat";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _consolidationService.ExportTemplatesToDat(selectedWithTemplates, sfd.FileName);
                        ShowSuccess($"تم حفظ وتصدير بيانات قوالب بصمات ({selectedWithTemplates.Count}) موظف إلى ملف DAT بنجاح.");
                    }
                    catch (Exception ex)
                    {
                        ShowError("خطأ أثناء حفظ الحزمة:\n" + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// 7. استيراد بيانات قوالب البصمات من ملف حزمة (.dat) مع فحص ومنع البصمات المكررة
        /// </summary>
        private void btnImportDat_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ملفات بيانات البصمة (*.dat)|*.dat";
                ofd.Title = "اختر ملف DAT لاستيراد بيانات قوالب بصمات الأصابع منه";

                if (ofd.ShowDialog() != DialogResult.OK) return;

                SetBusy(true, "⏳ جاري قراءة ملف DAT وفحص البصمات المسجلة في الجهاز...");

                try
                {
                    var imported = _consolidationService.ImportTemplatesFromDat(ofd.FileName);

                    if (imported.Count == 0)
                    {
                        ShowWarning("ملف DAT فارغ أو لا يحتوي على سجلات مطابقة.");
                        return;
                    }

                    // التحقق من البصمات المسجلة مسبقاً داخل الجهاز لمنع الازدواجية
                    Dictionary<string, HashSet<int>> deviceFingers = new Dictionary<string, HashSet<int>>(StringComparer.OrdinalIgnoreCase);
                    bool isConnected = ConnectDevice();

                    if (isConnected)
                    {
                        SetStatus("🔍 جاري فحص قوالب البصمات المسجلة مسبقاً في الجهاز...");
                        deviceFingers = _consolidationService.GetDeviceUsersWithFingerprints(zk);
                    }
                    else
                    {
                        foreach (var emp in _currentEmployeesList)
                        {
                            if (emp.FingerprintCount > 0 && !string.IsNullOrWhiteSpace(emp.EnrollNumber))
                            {
                                if (!deviceFingers.ContainsKey(emp.EnrollNumber.Trim()))
                                    deviceFingers[emp.EnrollNumber.Trim()] = new HashSet<int>();

                                if (emp.FingerprintTemplates != null)
                                {
                                    foreach (var f in emp.FingerprintTemplates.Keys)
                                        deviceFingers[emp.EnrollNumber.Trim()].Add(f);
                                }
                            }
                        }
                    }

                    var conflicted = new List<DeviceEmployeeModel>();
                    var cleanToImport = new List<DeviceEmployeeModel>();

                    foreach (var emp in imported)
                    {
                        string enroll = emp.EnrollNumber.Trim();
                        // إذا كانت بصمات هذا المستخدم موجودة مسبقاً داخل الجهاز
                        if (deviceFingers.ContainsKey(enroll) && deviceFingers[enroll].Count > 0)
                        {
                            conflicted.Add(emp);
                        }
                        else
                        {
                            // تعيين تاريخ وقت الحركة إذا لم يكن متوفراً ليعرض تاريخ ووقت الاستيراد
                            if (!emp.LastPunchTime.HasValue)
                                emp.LastPunchTime = DateTime.Now;

                            cleanToImport.Add(emp);
                        }
                    }

                    if (conflicted.Count > 0)
                    {
                        var conflictedIds = conflicted.Select(x => x.EnrollNumber.Trim()).Distinct().OrderBy(x => x).ToList();
                        string idList = string.Join("، ", conflictedIds.Take(25));
                        if (conflictedIds.Count > 25)
                            idList += $"، بالإضافة إلى ({conflictedIds.Count - 25}) أرقام أخرى";

                        string alertMessage = $"⚠️ تم منع استيراد قوالب بصمات الموظفين التاليين لوجود بصمات مسجلة لهم مسبقاً في الجهاز (منعاً للازدواجية والتعارض):\n\n" +
                                             $"الأرقام الوظيفية: {idList}\n\n";

                        if (cleanToImport.Count > 0)
                        {
                            alertMessage += $"تم استيراد بيانات بصمات الموظفين الجدد وعددهم ({cleanToImport.Count}) بنجاح وعرضهم في الجدول بكامل التفاصيل.";
                            ShowWarning(alertMessage, "تنبيه وجود بصمات مسبقة في الجهاز");

                            _currentEmployeesList = cleanToImport;
                            _selectAllToggle = false;
                            btnSelectAll.Text = "تحديد الكل";
                            ApplyFilter();
                        }
                        else
                        {
                            alertMessage += "كافة الموظفين في ملف DAT لديهم بصمات مسجلة مسبقاً في الجهاز، ولن يتم استيراد أي بصمة مكررة منعاً للتعارض.";
                            ShowWarning(alertMessage, "تم منع الاستيراد بالكامل لتكرار البصمات");
                            return;
                        }
                    }
                    else
                    {
                        _currentEmployeesList = cleanToImport;
                        _selectAllToggle = false;
                        btnSelectAll.Text = "تحديد الكل";
                        ApplyFilter();
                        ShowSuccess($"تم استيراد بيانات قوالب بصمات ({cleanToImport.Count}) موظف بنجاح من ملف DAT (لا توجد أي بصمات مكررة).");
                    }
                }
                catch (Exception ex)
                {
                    ShowError("فشل استيراد ملف DAT:\n" + ex.Message);
                }
                finally
                {
                    SetBusy(false);
                    UpdateRecordCount();
                }
            }
        }

        /// <summary>
        /// 7. تحديد أو إلغاء تحديد كافة السجلات المعروضة
        /// </summary>
        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            _selectAllToggle = !_selectAllToggle;
            btnSelectAll.Text = _selectAllToggle ? "إلغاء التحديد" : "تحديد الكل";

            var currentDisplayed = dgvMain.DataSource as List<DeviceEmployeeModel>;
            if (currentDisplayed != null)
            {
                foreach (var emp in currentDisplayed)
                {
                    emp.IsSelected = _selectAllToggle;
                }

                dgvMain.Refresh();
                UpdateRecordCount();
            }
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
    }
}
