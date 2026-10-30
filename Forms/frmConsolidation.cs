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
    /// شاشة فحص وتطهير ذاكرة جهاز البصمة من المستخدمين الخاملين وإدارة قوالب البصمات العشرة
    /// </summary>
    public partial class frmConsolidation : BaseDeviceForm
    {
        #region الحقول والخدمات

        private readonly ConsolidationService _consolidationService = new ConsolidationService();
        private List<DeviceEmployeeModel> _currentEmployeesList = new List<DeviceEmployeeModel>();
        private bool _selectAllToggle = false;
        private Font _gridBoldFont;

        // متغيرات الترتيب البرمجي عند النقر على رؤوس الأعمدة
        private string _currentSortColumn = "";
        private bool _isAscending = true;

        // عناصر التحكم في الفلترة والبحث
        private Panel _pnlFilterRow;
        private Panel _pnlActionRow;
        private CheckBox _chkShowAllUsers;
        private RadioButton _rdoDays;
        private NumericUpDown _nudDays;
        private Label _lblDaysText;
        private RadioButton _rdoDateRange;
        private Label _lblSearchBy;
        private ComboBox _cmbSearchColumn;

        // أزرار العمليات الإضافية
        private Button _btnSelectAll;
        private Button _btnImportExcel;
        private Button _btnUploadToDevice;
        private Button _btnExportBackup;
        private Button _btnDeleteSelected;

        #endregion

        #region البناء والتهيئة

        public frmConsolidation()
        {
            InitializeComponent();
            SetupCustomUI();
        }

        private void frmConsolidation_Load(object sender, EventArgs e)
        {
            this.Text = "تطهير الذاكرة وإدارة مستخدمي جهاز البصمة";
            if (lblFormTitle != null)
                lblFormTitle.Text = this.Text;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            dgvMain.ClearSelection();
            dgvMain.CurrentCell = null;
        }

        #endregion

        #region بناء واجهة المستخدم الحديثة (Modern UI Setup)

        private void SetupCustomUI()
        {
            // 1. إعادة هيكلة شريط الأدوات إلى صفين منظمين لمنع التداخل والازدحام
            pnlToolbar.Controls.Clear();
            pnlToolbar.Height = 94;
            pnlToolbar.Padding = new Padding(6, 4, 6, 4);
            pnlToolbar.BackColor = Color.FromArgb(248, 250, 252);

            // الصف العلوي: مخصص بالكامل لشروط الفلترة والبحث السريع
            _pnlFilterRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            pnlToolbar.Controls.Add(_pnlFilterRow);

            // الصف السفلي: مخصص بالكامل لكافة أزرار العمليات الـ 7
            _pnlActionRow = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            pnlToolbar.Controls.Add(_pnlActionRow);
            _pnlActionRow.BringToFront();

            flpActions.Parent = _pnlActionRow;
            flpActions.Dock = DockStyle.Fill;
            flpActions.WrapContents = false;
            flpActions.AutoScroll = true;
            flpActions.Controls.Clear();

            // بناء أدوات الصف العلوي والصف السفلي
            BuildFiltersAndSearch();
            BuildAllActionButtons();

            // 2. إعداد وتنسيق جدول البيانات DataGridView
            ConfigureDataGridView();
        }

        private void BuildFiltersAndSearch()
        {
            // فلاتر التواريخ والأيام (يمين الواجهة العربية)
            FlowLayoutPanel flpFilters = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Height = 40
            };
            _pnlFilterRow.Controls.Add(flpFilters);

            _chkShowAllUsers = new CheckBox
            {
                Text = "👥 عرض جميع المسجلين",
                AutoSize = true,
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 8, 8, 3),
                Checked = false
            };

            _rdoDays = new RadioButton
            {
                Text = "استبعاد النشطين: لم يبصم منذ:",
                AutoSize = true,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 8, 2, 3),
                Checked = true
            };

            _nudDays = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 3650,
                Value = 300,
                Width = 65,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                Margin = new Padding(2, 6, 2, 3)
            };

            _lblDaysText = new Label
            {
                Text = "يوم فأكثر",
                AutoSize = true,
                Font = new Font("Tahoma", 8.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Margin = new Padding(2, 9, 10, 3)
            };

            _rdoDateRange = new RadioButton
            {
                Text = "نطاق تاريخ آخر حركة:",
                AutoSize = true,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 8, 3, 3),
                Checked = false
            };

            dtpFrom.Width = 100;
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Value = DateTime.Now.Date.AddYears(-2);
            dtpFrom.Enabled = false;
            dtpFrom.Margin = new Padding(2, 6, 2, 3);

            Label lblSep = new Label { Text = "إلى", AutoSize = true, Margin = new Padding(2, 9, 2, 3) };

            dtpTo.Width = 100;
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Value = DateTime.Now.Date.AddDays(-300);
            dtpTo.Enabled = false;
            dtpTo.Margin = new Padding(2, 6, 4, 3);

            EventHandler toggleFilterState = (s, e) =>
            {
                bool showAll = _chkShowAllUsers.Checked;
                _rdoDays.Enabled = !showAll;
                _rdoDateRange.Enabled = !showAll;

                _nudDays.Enabled = !showAll && _rdoDays.Checked;
                dtpFrom.Enabled = !showAll && _rdoDateRange.Checked;
                dtpTo.Enabled = !showAll && _rdoDateRange.Checked;
            };

            _chkShowAllUsers.CheckedChanged += toggleFilterState;
            _rdoDays.CheckedChanged += toggleFilterState;
            _rdoDateRange.CheckedChanged += toggleFilterState;

            flpFilters.Controls.Add(_chkShowAllUsers);
            flpFilters.Controls.Add(_rdoDays);
            flpFilters.Controls.Add(_nudDays);
            flpFilters.Controls.Add(_lblDaysText);
            flpFilters.Controls.Add(_rdoDateRange);
            flpFilters.Controls.Add(dtpFrom);
            flpFilters.Controls.Add(lblSep);
            flpFilters.Controls.Add(dtpTo);

            // أدوات البحث المخصص بالأعمدة (يسار الواجهة العربية)
            FlowLayoutPanel flpSearch = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Height = 40
            };
            _pnlFilterRow.Controls.Add(flpSearch);

            _lblSearchBy = new Label
            {
                Text = "🔍 بحث في:",
                AutoSize = true,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Margin = new Padding(3, 9, 2, 3)
            };

            _cmbSearchColumn = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 160,
                Font = new Font("Tahoma", 8.5F),
                Margin = new Padding(2, 6, 3, 3)
            };
            _cmbSearchColumn.Items.AddRange(new object[]
            {
                "كافة الأعمدة الأساسية",
                "الرقم الوظيفي",
                "اسم المستخدم على الجهاز",
                "اسم الموظف في HR",
                "الصلاحية",
                "رقم البطاقة",
                "مدة عدم النشاط"
            });
            _cmbSearchColumn.SelectedIndex = 0;
            _cmbSearchColumn.SelectedIndexChanged += (s, e) => ApplyFilter();

            txtSearch.Width = 160;
            txtSearch.Font = new Font("Tahoma", 9F);
            txtSearch.Margin = new Padding(3, 6, 3, 3);
            txtSearch.TextChanged += (s, e) => ApplyFilter();

            flpSearch.Controls.Add(_lblSearchBy);
            flpSearch.Controls.Add(_cmbSearchColumn);
            flpSearch.Controls.Add(txtSearch);
        }

        private void BuildAllActionButtons()
        {
            // 1. زر فحص وقراءة الجهاز
            btnRefresh.Text = "🔄 فحص وقراءة الجهاز";
            btnRefresh.Size = new Size(150, 32);
            btnRefresh.BackColor = Color.FromArgb(16, 185, 129); // زمردي
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Margin = new Padding(3, 2, 3, 2);
            flpActions.Controls.Add(btnRefresh);

            // 2. زر تصدير Excel شامل
            btnExportExcel.Text = "📊 تصدير Excel شامل";
            btnExportExcel.Size = new Size(140, 32);
            btnExportExcel.BackColor = Color.FromArgb(13, 148, 136); // تيل
            btnExportExcel.ForeColor = Color.White;
            btnExportExcel.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.FlatAppearance.BorderSize = 0;
            btnExportExcel.Cursor = Cursors.Hand;
            btnExportExcel.Margin = new Padding(3, 2, 3, 2);
            flpActions.Controls.Add(btnExportExcel);

            // 3. زر استيراد من Excel
            _btnImportExcel = CreateActionButton("📥 استيراد من Excel", Color.FromArgb(14, 116, 144), 130);
            _btnImportExcel.Click += btnImportExcel_Click;
            flpActions.Controls.Add(_btnImportExcel);

            // 4. زر نقل قوالب البصمات إلى الجهاز
            _btnUploadToDevice = CreateActionButton("🚀 نقل البصمات للجهاز", Color.FromArgb(37, 99, 235), 155);
            _btnUploadToDevice.Click += btnUploadToDevice_Click;
            flpActions.Controls.Add(_btnUploadToDevice);

            // 5. زر تصدير حزمة (.dat)
            _btnExportBackup = CreateActionButton("💾 تصدير حزمة (.dat)", Color.FromArgb(79, 70, 229), 145);
            _btnExportBackup.Click += btnExportBackup_Click;
            flpActions.Controls.Add(_btnExportBackup);

            // 6. زر حذف وتطهير المحدد
            _btnDeleteSelected = CreateActionButton("🗑️ تطهير وحذف المحدد", Color.FromArgb(220, 38, 38), 140);
            _btnDeleteSelected.Click += (s, e) => OnDeleteSelected();
            flpActions.Controls.Add(_btnDeleteSelected);

            // 7. زر تحديد الكل
            _btnSelectAll = CreateActionButton("☑️ تحديد الكل", Color.FromArgb(71, 85, 105), 105);
            _btnSelectAll.Click += btnSelectAll_Click;
            flpActions.Controls.Add(_btnSelectAll);
        }

        private Button CreateActionButton(string text, Color backColor, int width)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(width, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = Color.White,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 2, 3, 2)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ConfigureDataGridView()
        {
            dgvMain.ReadOnly = false;
            dgvMain.AutoGenerateColumns = false;
            dgvMain.Columns.Clear();

            // لون تحديد رمادي ناعم
            dgvMain.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dgvMain.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvMain.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dgvMain.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);

            // عمود التحديد
            dgvMain.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colSelect",
                HeaderText = "تحديد",
                DataPropertyName = "IsSelected",
                Width = 50,
                ReadOnly = false,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            // أعمدة بيانات المستخدمين
            AddGridColumn("colEnroll", "الرقم الوظيفي", "EnrollNumber", 100);
            AddGridColumn("colDeviceName", "الاسم على الجهاز", "NameOnDevice", 150);
            AddGridColumn("colName", "الاسم في نظام HR", "EmployeeName", 190);
            AddGridColumn("colPrivilege", "الصلاحية", "PrivilegeText", 110);
            AddGridColumn("colPassword", "كلمة المرور", "Password", 85);
            AddGridColumn("colCard", "رقم البطاقة", "CardNumber", 115);
            AddGridColumn("colEnabled", "حالة الحساب", "IsEnabled", 85);

            // أعمدة النشاط والخمول
            AddGridColumn("colFpCount", "عدد البصمات", "FingerprintCount", 90);
            AddGridColumn("colLastPunch", "تاريخ آخر حركة", "LastPunchTime", 135);
            AddGridColumn("colStatus", "مدة عدم النشاط", "StatusText", 135);
            AddGridColumn("colExistsInHR", "المطابقة مع SQL", "ExistsInHR", 110);

            // قوالب البصمات العشرة (0 إلى 9)
            for (int i = 0; i < 10; i++)
            {
                AddGridColumn($"colFp_{i}", $"قالب بصمة {i}", $"FP_{i}", 105);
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

        #endregion

        #region العمليات الأساسية عبر طبقة الخدمات (Services Integration)

        /// <summary>
        /// 1. قراءة وفحص الجهاز وفق شروط فلترة الخمول أو نطاق التاريخ
        /// </summary>
        protected override void OnRefreshData()
        {
            if (!ConnectDevice())
            {
                ShowWarning("تعذر الاتصال بجهاز البصمة!\nيرجى مراجعة إعدادات الجهاز والتأكد من تشغيله وتوصيله بالشبكة.");
                return;
            }

            SetBusy(true, "⏳ جاري تهيئة الاتصال وقراءة السجلات...");
            _currentEmployeesList.Clear();
            _selectAllToggle = false;
            _btnSelectAll.Text = "☑️ تحديد الكل";

            var options = new ConsolidationFilterOptions
            {
                ShowAllUsers = _chkShowAllUsers.Checked,
                FilterByDays = _rdoDays.Checked,
                InactiveDays = (int)_nudDays.Value,
                FilterByDateRange = _rdoDateRange.Checked,
                DateFrom = dtpFrom.Value.Date,
                DateTo = dtpTo.Value.Date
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
                    ? $"تم جلب كافة مستخدمي الجهاز بنجاح!\n\n• إجمالي المعروض: {_currentEmployeesList.Count}\n• استغرقت العملية: {scanResult.ElapsedTime.TotalSeconds:F1} ثانية."
                    : $"اكتمل فرز المستخدمين غير النشطين بنجاح!\n\n• المعروض: {_currentEmployeesList.Count}\n• النشطون المستبعدون: {scanResult.ActiveExcludedCount}\n• استغرقت العملية: {scanResult.ElapsedTime.TotalSeconds:F1} ثانية.";

                ShowSuccess(msg, "اكتمل التحميل");
            }
            finally
            {
                SetBusy(false);
                UpdateRecordCount();
            }
        }

        /// <summary>
        /// 2. نقل قوالب البصمات إلى جهاز البصمة مع حماية المستخدمين الحاليين من الاستبدال
        /// </summary>
        private void btnUploadToDevice_Click(object sender, EventArgs e)
        {
            dgvMain.EndEdit();

            var selected = _currentEmployeesList.Where(x => x.IsSelected).ToList();
            if (selected.Count == 0)
            {
                ShowWarning("يرجى تحديد مستخدم واحد على الأقل عبر عمود (تحديد) لنقل قوالب بصماته إلى الجهاز.");
                return;
            }

            if (!ConnectDevice()) return;

            SetBusy(true, "⏳ جاري فحص ذاكرة الجهاز للتأكد من عدم وجود تعارض في الأرقام الوظيفية...");

            try
            {
                var conflictCheck = _consolidationService.CheckConflicts(zk, selected);

                if (conflictCheck.ConflictedUsers.Count > 0)
                {
                    string conflictListText = string.Join("\n", conflictCheck.ConflictedUsers.Take(12));
                    if (conflictCheck.ConflictedUsers.Count > 12)
                        conflictListText += $"\n... بالإضافة إلى {conflictCheck.ConflictedUsers.Count - 12} مستخدمين آخرين.";

                    string msg = $"⚠️ تنبيه تعارض: تم اكتشاف ({conflictCheck.ConflictedUsers.Count}) مستخدم مسجلين مسبقاً بنفس الأرقام على الجهاز!\n\n" +
                                 $"{conflictListText}\n\n" +
                                 $"تم إيقاف نقل هؤلاء المستخدمين لحماية بصماتهم الحالية ومنع استبدالها على هذا الجهاز.\n\n" +
                                 (conflictCheck.SafeToUpload.Count > 0
                                     ? $"هل تريد الاستمرار ونقل المستخدمين الجدد غير المتعارضين فقط وعددهم ({conflictCheck.SafeToUpload.Count})؟"
                                     : "لا توجد أي حسابات جديدة للنقل؛ كافة المحددين مسجلون مسبقاً في الجهاز.");

                    if (conflictCheck.SafeToUpload.Count == 0)
                    {
                        ShowWarning(msg, "تنبيه تعارض في أرقام المستخدمين");
                        return;
                    }

                    if (!Confirm(msg, "تعارض في أرقام المستخدمين")) return;
                }
                else
                {
                    if (!Confirm($"تأكيد نقل قوالب البصمات:\nسيتم الآن نقل بيانات ({conflictCheck.SafeToUpload.Count}) مستخدم جديد مع قوالب بصماتهم إلى الجهاز ({DeviceIP}:{DevicePort}).\n\nهل تريد المتابعة؟", "تأكيد النقل إلى الجهاز"))
                        return;
                }

                var uploadResult = _consolidationService.UploadEmployeesToDevice(zk, conflictCheck.SafeToUpload, (current, total, enroll) =>
                {
                    ShowProgress(current, total);
                    SetStatus($"🚀 جاري نقل بيانات المستخدم {enroll} إلى الجهاز... [{current}/{total}]");
                    Application.DoEvents();
                });

                if (!uploadResult.IsSuccess)
                {
                    ShowError("حدث خطأ أثناء كتابة البيانات للجهاز:\n" + uploadResult.ErrorMessage);
                    return;
                }

                ShowSuccess($"اكتملت عملية نقل قوالب البصمات بنجاح!\n\n" +
                            $"• تم نقل حسابات ({uploadResult.SuccessUsersCount}) مستخدم جديد إلى الجهاز.\n" +
                            $"• تم نقل ({uploadResult.TotalTemplatesUploaded}) قالب بصمة داخل ذاكرة الجهاز.\n" +
                            (conflictCheck.ConflictedUsers.Count > 0 ? $"• تم تخطي وحماية ({conflictCheck.ConflictedUsers.Count}) مستخدم مسجلين مسبقاً." : ""),
                            "نجاح نقل قوالب البصمات");
            }
            finally
            {
                SetBusy(false);
                HideProgress();
                UpdateRecordCount();
            }
        }

        /// <summary>
        /// 3. حذف وتطهير بيانات المستخدمين المحددين من الجهاز
        /// </summary>
        private void OnDeleteSelected()
        {
            dgvMain.EndEdit();

            var selected = _currentEmployeesList.Where(x => x.IsSelected).ToList();
            if (selected.Count == 0)
            {
                ShowWarning("يرجى تحديد مستخدم واحد على الأقل عبر عمود (تحديد) لحذف بياناته من الجهاز.");
                return;
            }

            if (!Confirm($"تحذير:\nهل أنت متأكد من حذف بيانات ({selected.Count}) مستخدم نهائياً مع بصماتهم من ذاكرة الجهاز؟\n(لن تتأثر سجلات الحركات التاريخية).", "تأكيد حذف بيانات المستخدمين"))
                return;

            if (!ConnectDevice()) return;

            SetBusy(true);

            try
            {
                List<string> deletedIds;
                int deletedCount = _consolidationService.DeleteEmployeesFromDevice(zk, selected, (current, total, enroll) =>
                {
                    ShowProgress(current, total);
                    SetStatus($"🗑️ جاري حذف بيانات المستخدم {enroll} من الجهاز... ({current}/{total})");
                    Application.DoEvents();
                }, out deletedIds);

                _currentEmployeesList.RemoveAll(x => deletedIds.Contains(x.EnrollNumber));
                ApplyFilter();

                ShowSuccess($"تم حذف بيانات ({deletedCount}) مستخدم بنجاح من الجهاز وتفريغ مساحتهم!", "نجاح حذف بيانات المستخدمين");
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
        protected override void ExportSelectedToExcel()
        {
            dgvMain.EndEdit();

            var selectedEmployees = _currentEmployeesList.Where(x => x.IsSelected).ToList();
            if (selectedEmployees.Count == 0)
            {
                ShowWarning("لم تقم بتحديد أي مستخدم لتصديره! يرجى تحديد المستخدمين المطلوبين عبر عمود (تحديد).");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "ملف إكسل شامل (*.xlsx)|*.xlsx";
                sfd.FileName = $"بيانات_مستخدمي_البصمة_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                SetBusy(true, "⏳ جاري إنشاء وتنسيق ملف الإكسل...");

                try
                {
                    _consolidationService.ExportConsolidationToExcel(selectedEmployees, sfd.FileName);
                    ShowSuccess($"تم تصدير ({selectedEmployees.Count}) مستخدم ببياناتهم وقوالب بصماتهم إلى Excel بنجاح!", "اكتمل التصدير");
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
        /// 5. استيراد المستخدمين وقوالب بصماتهم من ملف Excel
        /// </summary>
        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ملفات إكسل (*.xlsx)|*.xlsx";
                ofd.Title = "اختر ملف إكسل المصدر لقراءته واستيراده";

                if (ofd.ShowDialog() != DialogResult.OK) return;

                SetBusy(true, "⏳ جاري قراءة ملف الإكسل واستخراج قوالب البصمات...");

                try
                {
                    var imported = _consolidationService.ImportEmployeesFromExcel(ofd.FileName);

                    if (imported.Count == 0)
                    {
                        ShowWarning("ملف الإكسل فارغ أو لا يحتوي على سجلات مطابقة!");
                        return;
                    }

                    _currentEmployeesList = imported;
                    _selectAllToggle = false;
                    _btnSelectAll.Text = "☑️ تحديد الكل";

                    ApplyFilter();
                    ShowSuccess($"تم استيراد ({_currentEmployeesList.Count}) مستخدم بنجاح من ملف الإكسل مع قوالب بصماتهم!", "اكتمل الاستيراد");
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
        /// 6. تصدير قوالب البصمات كحزمة ملف نصي (.dat)
        /// </summary>
        private void btnExportBackup_Click(object sender, EventArgs e)
        {
            var selectedWithTemplates = _currentEmployeesList.Where(x => x.IsSelected && x.FingerprintCount > 0).ToList();
            if (selectedWithTemplates.Count == 0)
            {
                ShowWarning("لا يوجد مستخدمون محددون يملكون قوالب بصمات مسجلة لتصديرهم.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "ملف حزمة البصمات (*.dat)|*.dat";
                sfd.FileName = $"Templates_Backup_{DateTime.Now:yyyyMMdd}.dat";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _consolidationService.ExportTemplatesToDat(selectedWithTemplates, sfd.FileName);
                        ShowSuccess($"تم تصدير قوالب بصمات ({selectedWithTemplates.Count}) مستخدم بنجاح كحزمة .dat!", "تم التصدير");
                    }
                    catch (Exception ex)
                    {
                        ShowError("خطأ أثناء حفظ الحزمة:\n" + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// 7. تبديل تحديد أو إلغاء تحديد كافة السجلات المعروضة
        /// </summary>
        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            _selectAllToggle = !_selectAllToggle;
            _btnSelectAll.Text = _selectAllToggle ? "⬜ إلغاء تحديد الكل" : "☑️ تحديد الكل";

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

        #region محرك الفلترة والتنسيق المخصص للجدول

        private void ApplyFilter()
        {
            if (_currentEmployeesList == null) return;

            IEnumerable<DeviceEmployeeModel> query = _currentEmployeesList;

            string keyword = txtSearch != null ? txtSearch.Text.Trim() : "";
            string selectedColumn = _cmbSearchColumn?.SelectedItem?.ToString() ?? "كافة الأعمدة الأساسية";

            if (!string.IsNullOrEmpty(keyword))
            {
                switch (selectedColumn)
                {
                    case "الرقم الوظيفي":
                        query = query.Where(x => x.EnrollNumber != null && x.EnrollNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "اسم المستخدم على الجهاز":
                        query = query.Where(x => x.NameOnDevice != null && x.NameOnDevice.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "اسم الموظف في HR":
                        query = query.Where(x => x.EmployeeName != null && x.EmployeeName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "الصلاحية":
                        query = query.Where(x => x.PrivilegeText != null && x.PrivilegeText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "رقم البطاقة":
                        query = query.Where(x => x.CardNumber != null && x.CardNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    case "مدة عدم النشاط":
                        query = query.Where(x => x.StatusText != null && x.StatusText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                        break;
                    default: // كافة الأعمدة الأساسية
                        query = query.Where(x =>
                            (x.EnrollNumber != null && x.EnrollNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            (x.NameOnDevice != null && x.NameOnDevice.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            (x.EmployeeName != null && x.EmployeeName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            (x.PrivilegeText != null && x.PrivilegeText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                            (x.CardNumber != null && x.CardNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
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
                lblRecordCount.Text = $"📊 إجمالي المعروض: {filteredList.Count} | المحدد للإجراء: {selectedCount}";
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

        private void dgvMain_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvMain.Rows.Count) return;

            var rowItem = dgvMain.Rows[e.RowIndex].DataBoundItem as DeviceEmployeeModel;
            if (rowItem == null) return;

            if (rowItem.IsSelected)
            {
                e.CellStyle.BackColor = Color.FromArgb(241, 245, 249);
            }

            if (dgvMain.Columns[e.ColumnIndex].Name == "colStatus")
            {
                e.CellStyle.ForeColor = rowItem.IsActive ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);
                e.CellStyle.Font = _gridBoldFont;
            }

            if (dgvMain.Columns[e.ColumnIndex].Name == "colPrivilege")
            {
                if (rowItem.Privilege == 3)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                    e.CellStyle.Font = _gridBoldFont;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(71, 85, 105);
                }
            }

            if (dgvMain.Columns[e.ColumnIndex].Name == "colEnabled")
            {
                e.Value = rowItem.IsEnabled ? "مفعل" : "معطل";
                e.CellStyle.ForeColor = rowItem.IsEnabled ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);
                e.FormattingApplied = true;
            }

            if (dgvMain.Columns[e.ColumnIndex].Name == "colExistsInHR")
            {
                e.Value = rowItem.ExistsInHR ? "مطابق" : "غير مسجل في SQL";
                e.CellStyle.ForeColor = rowItem.ExistsInHR ? Color.FromArgb(2, 132, 199) : Color.Gray;
                e.FormattingApplied = true;
            }
        }

        #endregion
    }
}
