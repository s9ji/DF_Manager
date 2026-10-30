using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace DF_Manager
{
    public partial class frmConsolidation : BaseDeviceForm
    {
        private List<DeviceEmployeeModel> currentEmployeesList = new List<DeviceEmployeeModel>();
        private bool selectAllToggle = false;
        private Font gridBoldFont;

        // عناصر التحكم
        private CheckBox chkShowAllUsers;
        private Button btnSelectAll;
        private Button btnImportExcel;
        private Button btnUploadToDevice;
        private Button btnExportBackup;

        public frmConsolidation()
        {
            InitializeComponent();
            SetupCustomUI();
        }

        private void frmConsolidation_Load(object sender, EventArgs e)
        {
            // المسمى الجديد للشاشة
            this.Text = "إدارة بيانات المستخدمين والبصمات";
            if (lblFormTitle != null)
                lblFormTitle.Text = this.Text;

            PopulateSearchColumns();
        }

        private void SetupCustomUI()
        {
            dgvMain.ReadOnly = false;
            dgvMain.AutoGenerateColumns = false;
            dgvMain.Columns.Clear();

            // عمود التحديد
            dgvMain.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colSelect",
                HeaderText = "تحديد",
                DataPropertyName = "IsSelected",
                Width = 50,
                ReadOnly = false
            });

            // أعمدة بيانات المستخدمين بالمسميات المعتمدة
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEnroll", HeaderText = "الرقم الوظيفي", DataPropertyName = "EnrollNumber", Width = 95, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDeviceName", HeaderText = "اسم المستخدم على الجهاز", DataPropertyName = "NameOnDevice", Width = 150, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "اسم الموظف في نظام الموارد البشرية", DataPropertyName = "EmployeeName", Width = 190, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrivilege", HeaderText = "الصلاحية", DataPropertyName = "PrivilegeText", Width = 110, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPassword", HeaderText = "كلمة المرور", DataPropertyName = "Password", Width = 85, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCard", HeaderText = "رقم البطاقة", DataPropertyName = "CardNumber", Width = 115, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEnabled", HeaderText = "حالة الحساب", DataPropertyName = "IsEnabled", Width = 85, ReadOnly = true });

            // أعمدة النشاط
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFpCount", HeaderText = "عدد البصمات", DataPropertyName = "FingerprintCount", Width = 85, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colLastPunch", HeaderText = "تاريخ آخر حركة", DataPropertyName = "LastPunchTime", Width = 130, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "مدة عدم النشاط", DataPropertyName = "StatusText", Width = 135, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colExistsInHR", HeaderText = "المطابقة مع SQL", Width = 110, ReadOnly = true });

            // أعمدة قوالب البصمات العشرة
            for (int i = 0; i < 10; i++)
            {
                dgvMain.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = $"colFp_{i}",
                    HeaderText = $"قالب بصمة {i}",
                    DataPropertyName = $"FP_{i}",
                    Width = 110,
                    ReadOnly = true
                });
            }

            gridBoldFont = new Font(dgvMain.Font, FontStyle.Bold);
            dgvMain.CellFormatting += dgvMain_CellFormatting;

            dgvMain.CellContentClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvMain.Columns[e.ColumnIndex].Name == "colSelect")
                {
                    dgvMain.CommitEdit(DataGridViewDataErrorContexts.Commit);
                    UpdateRecordCount();
                }
            };

            // خيار عرض كافة المستخدمين
            chkShowAllUsers = new CheckBox
            {
                Text = "👥 عرض كافة المستخدمين",
                AutoSize = true,
                ForeColor = Color.FromArgb(15, 23, 42),
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(6, 6, 8, 3),
                Checked = false
            };
            chkShowAllUsers.CheckedChanged += (s, e) =>
            {
                bool showAll = chkShowAllUsers.Checked;
                rdoDays.Enabled = !showAll;
                rdoDateRange.Enabled = !showAll;
                nudDays.Enabled = !showAll && rdoDays.Checked;
                dtpFrom.Enabled = !showAll && !rdoDays.Checked;
                dtpTo.Enabled = !showAll && !rdoDays.Checked;
            };
            flpActions.Controls.Add(chkShowAllUsers);

            // أزرار العمليات بالمسميات الجديدة
            btnSelectAll = new Button
            {
                Text = "☑️ تحديد الكل",
                Size = new Size(110, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 3, 5, 3)
            };
            btnSelectAll.FlatAppearance.BorderSize = 0;
            btnSelectAll.Click += btnSelectAll_Click;
            flpActions.Controls.Add(btnSelectAll);

            btnImportExcel = new Button
            {
                Text = "📥 استيراد من Excel",
                Size = new Size(140, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(14, 116, 144),
                ForeColor = Color.White,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 3, 5, 3)
            };
            btnImportExcel.FlatAppearance.BorderSize = 0;
            btnImportExcel.Click += btnImportExcel_Click;
            flpActions.Controls.Add(btnImportExcel);

            btnUploadToDevice = new Button
            {
                Text = "🚀 نقل قوالب البصمات إلى الجهاز",
                Size = new Size(205, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(124, 58, 237),
                ForeColor = Color.White,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 3, 5, 3)
            };
            btnUploadToDevice.FlatAppearance.BorderSize = 0;
            btnUploadToDevice.Click += btnUploadToDevice_Click;
            flpActions.Controls.Add(btnUploadToDevice);

            btnExportBackup = new Button
            {
                Text = "💾 تصدير حزمة (.dat)",
                Size = new Size(145, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 3, 5, 3)
            };
            btnExportBackup.FlatAppearance.BorderSize = 0;
            btnExportBackup.Click += btnExportBackup_Click;
            flpActions.Controls.Add(btnExportBackup);
        }

        // =========================================================================
        // 1. قراءة وفحص الجهاز
        // =========================================================================
        protected override void OnRefreshData()
        {
            if (!ConnectDevice())
            {
                MessageBox.Show("تعذر فتح اتصال مع جهاز البصمة!\nيرجى مراجعة إعدادات الجهاز.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            System.Diagnostics.Stopwatch totalTimer = System.Diagnostics.Stopwatch.StartNew();

            Cursor.Current = Cursors.WaitCursor;
            currentEmployeesList.Clear();
            selectAllToggle = false;
            btnSelectAll.Text = "☑️ تحديد الكل";

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblRecordCount.Text = "⏳ جاري تهيئة الاتصال السريع مع الجهاز...";
            Application.DoEvents();

            string dbError = "";
            Dictionary<string, string> hrLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var lookupResult = DbHelper.GetEmployeesLookup(out dbError);
                if (lookupResult != null) hrLookup = lookupResult;
            }
            catch { }

            try
            {
                zk.EnableDevice(1, false);

                bool showAll = chkShowAllUsers.Checked;
                Dictionary<string, DateTime> lastPunchByEmp = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, int> punchCountByEmp = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                if (!showAll)
                {
                    lblRecordCount.Text = "⏳ جاري قراءة الحركات لفرز المستخدمين غير النشطين...";
                    Application.DoEvents();

                    zk.ReadGeneralLogData(1);
                    string logEnrollNumber;
                    int verifyMode, inOutMode, year, month, day, hour, minute, second, workcode = 0;

                    while (zk.SSR_GetGeneralLogData(1, out logEnrollNumber, out verifyMode, out inOutMode,
                                                    out year, out month, out day, out hour, out minute, out second, ref workcode))
                    {
                        logEnrollNumber = logEnrollNumber.Trim();
                        DateTime punchDate = new DateTime(year, month, day, hour, minute, second);

                        DateTime previousPunch;
                        if (lastPunchByEmp.TryGetValue(logEnrollNumber, out previousPunch))
                        {
                            if (punchDate > previousPunch)
                                lastPunchByEmp[logEnrollNumber] = punchDate;

                            punchCountByEmp[logEnrollNumber]++;
                        }
                        else
                        {
                            lastPunchByEmp.Add(logEnrollNumber, punchDate);
                            punchCountByEmp.Add(logEnrollNumber, 1);
                        }
                    }
                }

                lblRecordCount.Text = "⏳ جاري سحب بيانات المستخدمين وقوالب البصمات من الجهاز...";
                Application.DoEvents();

                zk.ReadAllUserID(1);
                zk.ReadAllTemplate(1);

                string enrollNum, nameOnDevice, password;
                int privilege;
                bool enabled;

                DateTime today = DateTime.Now.Date;
                DateTime cutoffDate = today.AddDays(-(double)nudDays.Value);
                DateTime rangeStart = dtpFrom.Value.Date;
                DateTime rangeEnd = dtpTo.Value.Date;

                int totalScanned = 0;
                int activeExcludedCount = 0;

                while (zk.SSR_GetAllUserInfo(1, out enrollNum, out nameOnDevice, out password, out privilege, out enabled))
                {
                    totalScanned++;
                    if (string.IsNullOrWhiteSpace(enrollNum)) continue;
                    enrollNum = enrollNum.Trim();

                    DateTime punchValue;
                    DateTime? lastPunch = lastPunchByEmp.TryGetValue(enrollNum, out punchValue) ? punchValue : (DateTime?)null;

                    int punchCount;
                    if (!punchCountByEmp.TryGetValue(enrollNum, out punchCount)) punchCount = 0;

                    bool isCandidate = false;
                    string statusDisplay = "";

                    if (showAll)
                    {
                        isCandidate = true;
                        statusDisplay = "حساب مسجل";
                    }
                    else if (IsDaysMode)
                    {
                        if (lastPunch == null)
                        {
                            isCandidate = true;
                            statusDisplay = "لم يبصم إطلاقاً";
                        }
                        else if (lastPunch.Value.Date <= cutoffDate)
                        {
                            isCandidate = true;
                            int daysInactive = (today - lastPunch.Value.Date).Days;
                            statusDisplay = $"غير نشط منذ {daysInactive} يوم";
                        }
                        else
                        {
                            activeExcludedCount++;
                            continue;
                        }
                    }
                    else
                    {
                        if (lastPunch != null && lastPunch.Value.Date >= rangeStart && lastPunch.Value.Date <= rangeEnd)
                        {
                            isCandidate = true;
                            statusDisplay = $"آخر حركة: {lastPunch.Value:yyyy/MM/dd}";
                        }
                        else
                        {
                            continue;
                        }
                    }

                    if (!isCandidate) continue;

                    string cardNumber = "";
                    zk.GetStrCardNumber(out cardNumber);

                    string officialName = "غير مسجل بنظام الموارد البشرية";
                    bool existsInHr = false;

                    string hrName;
                    if (hrLookup.TryGetValue(enrollNum, out hrName))
                    {
                        officialName = hrName;
                        existsInHr = true;
                    }

                    int fpCount = 0;
                    Dictionary<int, string> userTemplates = new Dictionary<int, string>();

                    for (int finger = 0; finger < 10; finger++)
                    {
                        string tmpData = "";
                        int tmpLength = 0;

                        if (zk.SSR_GetUserTmpStr(1, enrollNum, finger, out tmpData, out tmpLength))
                        {
                            if (!string.IsNullOrEmpty(tmpData))
                            {
                                fpCount++;
                                userTemplates[finger] = tmpData;
                            }
                        }
                    }

                    currentEmployeesList.Add(new DeviceEmployeeModel
                    {
                        IsSelected = false,
                        EnrollNumber = enrollNum,
                        NameOnDevice = nameOnDevice?.Trim() ?? "",
                        EmployeeName = officialName,
                        Privilege = privilege,
                        Password = password,
                        IsEnabled = enabled,
                        CardNumber = cardNumber,
                        ExistsInHR = existsInHr,
                        FingerprintCount = fpCount,
                        PunchCountInPeriod = punchCount,
                        LastPunchTime = lastPunch,
                        IsActive = (lastPunch != null && (today - lastPunch.Value.Date).Days < 30),
                        StatusText = statusDisplay,
                        FingerprintTemplates = userTemplates
                    });
                }

                totalTimer.Stop();
                ApplyFilter();

                string msg = showAll
                    ? $"تم جلب كافة مستخدمي الجهاز بنجاح!\n\n• إجمالي المعروض: {currentEmployeesList.Count}\n• استغرقت العملية: {totalTimer.ElapsedMilliseconds / 1000.0:F1} ثانية."
                    : $"اكتمل فرز المستخدمين غير النشطين بنجاح!\n\n• المعروض: {currentEmployeesList.Count}\n• النشطون المستبعدون: {activeExcludedCount}\n• استغرقت العملية: {totalTimer.ElapsedMilliseconds / 1000.0:F1} ثانية.";

                MessageBox.Show(msg, "اكتمل التحميل", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء فحص الجهاز:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                zk.EnableDevice(1, true);
                DisconnectDevice();
                UpdateStatusBadge(true);
                progressBar.Visible = false;
                Cursor.Current = Cursors.Default;
            }
        }

        // =========================================================================
        // 2. استيراد البيانات من Excel (قراءة أول ورقة مباشرة لتجنب أخطاء الأسماء)
        // =========================================================================
        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ملفات إكسل (*.xlsx)|*.xlsx";
                ofd.Title = "اختر ملف إكسل المصدر لقراءته واستيراده";

                if (ofd.ShowDialog() != DialogResult.OK) return;

                Cursor.Current = Cursors.WaitCursor;
                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Marquee;
                lblRecordCount.Text = "⏳ جاري قراءة ملف الإكسل...";
                Application.DoEvents();

                try
                {
                    using (var workbook = new XLWorkbook(ofd.FileName))
                    {
                        // جلب أول ورقة عمل في الملف مهما كان اسمها لمنع أي خطأ
                        var ws = workbook.Worksheets.FirstOrDefault();
                        if (ws == null)
                        {
                            MessageBox.Show("ملف الإكسل المختار فارغ ولا يحتوي على أي صفحات!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var rows = ws.RangeUsed().RowsUsed().Skip(1).ToList();

                        currentEmployeesList.Clear();
                        selectAllToggle = false;
                        btnSelectAll.Text = "☑️ تحديد الكل";

                        foreach (var row in rows)
                        {
                            string enroll = row.Cell(1).GetString().Trim();
                            if (string.IsNullOrEmpty(enroll)) continue;

                            string devName = row.Cell(2).GetString().Trim();
                            string hrName = row.Cell(3).GetString().Trim();

                            int privilege = 0;
                            int.TryParse(row.Cell(4).GetString().Trim(), out privilege);

                            string pwd = row.Cell(6).GetString().Trim();
                            string card = row.Cell(7).GetString().Trim();
                            string enabledStr = row.Cell(8).GetString().Trim();
                            bool isEnabled = (enabledStr != "معطل");

                            Dictionary<int, string> templates = new Dictionary<int, string>();
                            int fpCount = 0;

                            for (int finger = 0; finger < 10; finger++)
                            {
                                string tmp = row.Cell(12 + finger).GetString().Trim();
                                if (!string.IsNullOrEmpty(tmp))
                                {
                                    templates[finger] = tmp;
                                    fpCount++;
                                }
                            }

                            currentEmployeesList.Add(new DeviceEmployeeModel
                            {
                                IsSelected = false,
                                EnrollNumber = enroll,
                                NameOnDevice = devName,
                                EmployeeName = hrName,
                                Privilege = privilege,
                                Password = pwd,
                                CardNumber = card,
                                IsEnabled = isEnabled,
                                FingerprintCount = fpCount,
                                StatusText = "مستورد من Excel",
                                FingerprintTemplates = templates
                            });
                        }

                        ApplyFilter();
                        PopulateSearchColumns();
                        MessageBox.Show($"تم استيراد ({currentEmployeesList.Count}) مستخدم بنجاح من ملف الإكسل!", "اكتمل الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("فشل استيراد ملف الإكسل:\n" + ex.Message, "خطأ الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    progressBar.Visible = false;
                    Cursor.Current = Cursors.Default;
                    UpdateRecordCount();
                }
            }
        }

        // =========================================================================
        // 3. نقل قوالب البصمات إلى الجهاز
        // =========================================================================
        private void btnUploadToDevice_Click(object sender, EventArgs e)
        {
            dgvMain.EndEdit();

            var selected = currentEmployeesList.Where(x => x.IsSelected).ToList();
            if (selected.Count == 0)
            {
                MessageBox.Show("يرجى تحديد مستخدم واحد على الأقل عبر عمود (تحديد) لنقل قوالب بصماته إلى الجهاز.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ConnectDevice())
            {
                MessageBox.Show("فشل الاتصال بجهاز البصمة المستهدف!\nتأكد من عنوان الـ IP وحالة الشبكة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            lblRecordCount.Text = "⏳ جاري فحص ذاكرة الجهاز للتأكد من عدم وجود تعارض في الأرقام الوظيفية...";
            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            Application.DoEvents();

            try
            {
                HashSet<string> existingEnrollNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                zk.ReadAllUserID(1);
                string chkEnroll, chkDevName, chkPwd;
                int chkPriv;
                bool chkEnabled;

                while (zk.SSR_GetAllUserInfo(1, out chkEnroll, out chkDevName, out chkPwd, out chkPriv, out chkEnabled))
                {
                    if (!string.IsNullOrEmpty(chkEnroll))
                    {
                        existingEnrollNumbers.Add(chkEnroll.Trim());
                    }
                }

                List<DeviceEmployeeModel> safeToUpload = new List<DeviceEmployeeModel>();
                List<string> conflictedUsersInfo = new List<string>();

                foreach (var emp in selected)
                {
                    if (existingEnrollNumbers.Contains(emp.EnrollNumber))
                    {
                        string displayName = !string.IsNullOrEmpty(emp.NameOnDevice) ? emp.NameOnDevice : (!string.IsNullOrEmpty(emp.EmployeeName) ? emp.EmployeeName : "بدون اسم");
                        conflictedUsersInfo.Add($"• الرقم الوظيفي: [{emp.EnrollNumber}] - {displayName}");
                    }
                    else
                    {
                        safeToUpload.Add(emp);
                    }
                }

                if (conflictedUsersInfo.Count > 0)
                {
                    string conflictListText = string.Join("\n", conflictedUsersInfo.Take(12));
                    if (conflictedUsersInfo.Count > 12)
                        conflictListText += $"\n... بالإضافة إلى {conflictedUsersInfo.Count - 12} مستخدمين آخرين.";

                    string msg = $"⚠️ تنبيه تعارض: تم اكتشاف ({conflictedUsersInfo.Count}) مستخدم مسجلين مسبقاً بنفس الأرقام على الجهاز!\n\n" +
                                 $"{conflictListText}\n\n" +
                                 $"تم إيقاف نقل هؤلاء المستخدمين لحماية بصماتهم الحالية ومنع استبدالها على هذا الجهاز.\n\n" +
                                 (safeToUpload.Count > 0
                                     ? $"هل تريد الاستمرار ونقل المستخدمين الجدد غير المتعارضين فقط وعددهم ({safeToUpload.Count})؟"
                                     : "لا توجد أي حسابات جديدة للنقل؛ كافة المحددين مسجلون مسبقاً في الجهاز.");

                    if (safeToUpload.Count == 0)
                    {
                        MessageBox.Show(msg, "تنبيه تعارض في أرقام المستخدمين", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DialogResult proceed = MessageBox.Show(msg, "تعارض في أرقام المستخدمين", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (proceed != DialogResult.Yes) return;
                }
                else
                {
                    DialogResult confirm = MessageBox.Show(
                        $"تأكيد نقل قوالب البصمات:\nسيتم الآن نقل بيانات ({safeToUpload.Count}) مستخدم جديد مع قوالب بصماتهم إلى الجهاز ({DeviceIP}:{DevicePort}).\n\nهل تريد المتابعة؟",
                        "تأكيد النقل إلى الجهاز", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes) return;
                }

                zk.EnableDevice(1, false);
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Maximum = safeToUpload.Count;
                progressBar.Value = 0;

                int successUsers = 0;
                int totalFpUploaded = 0;

                for (int i = 0; i < safeToUpload.Count; i++)
                {
                    var emp = safeToUpload[i];
                    progressBar.Value = i + 1;
                    lblRecordCount.Text = $"🚀 جاري نقل بيانات المستخدم {emp.EnrollNumber} إلى الجهاز... [{i + 1}/{safeToUpload.Count}]";
                    Application.DoEvents();

                    string targetDeviceName = !string.IsNullOrWhiteSpace(emp.NameOnDevice) ? emp.NameOnDevice.Trim() : "";

                    bool userSetOk = zk.SSR_SetUserInfo(1, emp.EnrollNumber, targetDeviceName, emp.Password ?? "", emp.Privilege, emp.IsEnabled);

                    if (!string.IsNullOrEmpty(emp.CardNumber))
                    {
                        zk.SetStrCardNumber(emp.CardNumber);
                    }

                    int userFpUploaded = 0;
                    foreach (var fp in emp.FingerprintTemplates)
                    {
                        if (zk.SSR_SetUserTmpStr(1, emp.EnrollNumber, fp.Key, fp.Value))
                        {
                            userFpUploaded++;
                            totalFpUploaded++;
                        }
                    }

                    if (userSetOk) successUsers++;
                }

                zk.RefreshData(1);
                zk.Beep(1);

                MessageBox.Show($"اكتملت عملية نقل قوالب البصمات بنجاح!\n\n" +
                                $"• تم نقل حسابات ({successUsers}) مستخدم جديد إلى الجهاز.\n" +
                                $"• تم نقل ({totalFpUploaded}) قالب بصمة داخل ذاكرة الجهاز.\n" +
                                (conflictedUsersInfo.Count > 0 ? $"• تم تخطي وحماية ({conflictedUsersInfo.Count}) مستخدم مسجلين مسبقاً." : ""),
                                "نجاح نقل قوالب البصمات", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء كتابة البيانات للجهاز:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                zk.EnableDevice(1, true);
                DisconnectDevice();
                UpdateStatusBadge(true);
                progressBar.Visible = false;
                Cursor.Current = Cursors.Default;
                UpdateRecordCount();
            }
        }

        // =========================================================================
        // 4. تصدير المحدد إلى Excel (اسم الورقة مختصر وأقل من 31 حرفاً)
        // =========================================================================
        protected override void ExportSelectedToExcel()
        {
            dgvMain.EndEdit();

            var selectedEmployees = currentEmployeesList.Where(x => x.IsSelected).ToList();
            if (selectedEmployees.Count == 0)
            {
                MessageBox.Show("لم تقم بتحديد أي مستخدم لتصديره! يرجى تحديد المستخدمين المطلوبين عبر عمود (تحديد).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "ملف إكسل شامل (*.xlsx)|*.xlsx",
                FileName = $"بيانات_مستخدمي_البصمة_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            Cursor.Current = Cursors.WaitCursor;
            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblRecordCount.Text = "⏳ جاري إنشاء وتنسيق ملف الإكسل...";
            Application.DoEvents();

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    // اسم ورقة آمن ومختصر لا يتجاوز 31 حرفاً
                    var wsUsers = workbook.Worksheets.Add("المستخدمين والبصمات");
                    wsUsers.RightToLeft = true;

                    string[] headers = new string[]
                    {
                        "الرقم الوظيفي",
                        "اسم المستخدم على الجهاز",
                        "اسم الموظف في نظام الموارد البشرية",
                        "كود الصلاحية",
                        "نوع الصلاحية",
                        "كلمة المرور",
                        "رقم البطاقة",
                        "حالة التفعيل",
                        "عدد البصمات",
                        "تاريخ آخر حركة",
                        "مدة عدم النشاط",
                        "قالب بصمة 0", "قالب بصمة 1", "قالب بصمة 2", "قالب بصمة 3", "قالب بصمة 4",
                        "قالب بصمة 5", "قالب بصمة 6", "قالب بصمة 7", "قالب بصمة 8", "قالب بصمة 9"
                    };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        var cell = wsUsers.Cell(1, i + 1);
                        cell.Value = headers[i];
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 41, 59);
                        cell.Style.Font.FontColor = XLColor.White;
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }

                    int rowIdx = 2;
                    foreach (var emp in selectedEmployees)
                    {
                        wsUsers.Cell(rowIdx, 1).SetValue(emp.EnrollNumber);
                        wsUsers.Cell(rowIdx, 2).SetValue(emp.NameOnDevice ?? "");
                        wsUsers.Cell(rowIdx, 3).SetValue(emp.EmployeeName ?? "");
                        wsUsers.Cell(rowIdx, 4).SetValue(emp.Privilege);
                        wsUsers.Cell(rowIdx, 5).SetValue(emp.PrivilegeText);
                        wsUsers.Cell(rowIdx, 6).SetValue(emp.Password ?? "");
                        wsUsers.Cell(rowIdx, 7).SetValue(emp.CardNumber ?? "");
                        wsUsers.Cell(rowIdx, 8).SetValue(emp.IsEnabled ? "مفعل" : "معطل");
                        wsUsers.Cell(rowIdx, 9).SetValue(emp.FingerprintCount);
                        wsUsers.Cell(rowIdx, 10).SetValue(emp.LastPunchTime.HasValue ? emp.LastPunchTime.Value.ToString("yyyy/MM/dd HH:mm") : "لا يوجد");
                        wsUsers.Cell(rowIdx, 11).SetValue(emp.StatusText ?? "");

                        for (int finger = 0; finger < 10; finger++)
                        {
                            string template = emp.FingerprintTemplates.ContainsKey(finger) ? emp.FingerprintTemplates[finger] : "";
                            wsUsers.Cell(rowIdx, 12 + finger).SetValue(template);
                        }

                        rowIdx++;
                    }

                    wsUsers.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    wsUsers.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    workbook.SaveAs(sfd.FileName);
                }

                MessageBox.Show($"تم تصدير ({selectedEmployees.Count}) مستخدم ببياناتهم وبصماتهم إلى Excel بنجاح!", "اكتمل التصدير", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تصدير الملف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar.Visible = false;
                Cursor.Current = Cursors.Default;
                UpdateRecordCount();
            }
        }

        // =========================================================================
        // 5. الفلترة والتنسيق وحذف بيانات المستخدمين
        // =========================================================================
        protected override void OnSearchFilterRequested(string keyword, string targetColumn)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (currentEmployeesList == null) return;

            IEnumerable<DeviceEmployeeModel> query = currentEmployeesList;

            string keyword = txtSearch.Text.Trim();
            string selectedHeader = cmbSearchColumn.SelectedItem?.ToString() ?? "لا يوجد";

            if (selectedHeader != "لا يوجد" && !string.IsNullOrEmpty(keyword))
            {
                if (selectedHeader == "الرقم الوظيفي")
                    query = query.Where(x => x.EnrollNumber != null && x.EnrollNumber.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                else if (selectedHeader == "اسم المستخدم على الجهاز")
                    query = query.Where(x => x.NameOnDevice != null && x.NameOnDevice.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                else if (selectedHeader == "اسم الموظف في نظام الموارد البشرية")
                    query = query.Where(x => x.EmployeeName != null && x.EmployeeName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                else if (selectedHeader == "الصلاحية")
                    query = query.Where(x => x.PrivilegeText != null && x.PrivilegeText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
                else if (selectedHeader == "عدد البصمات")
                    query = query.Where(x => x.FingerprintCount.ToString() == keyword);
                else if (selectedHeader == "مدة عدم النشاط")
                    query = query.Where(x => x.StatusText != null && x.StatusText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            var filteredList = query.ToList();

            dgvMain.DataSource = null;
            dgvMain.DataSource = filteredList;

            int selectedCount = currentEmployeesList.Count(x => x.IsSelected);
            lblRecordCount.Text = $"📊 إجمالي المعروض: {filteredList.Count} | المحدد للإجراء: {selectedCount}";
        }

        private void dgvMain_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvMain.Rows.Count) return;

            var rowItem = dgvMain.Rows[e.RowIndex].DataBoundItem as DeviceEmployeeModel;
            if (rowItem == null) return;

            if (dgvMain.Columns[e.ColumnIndex].Name == "colStatus")
            {
                e.CellStyle.ForeColor = rowItem.IsActive ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);
                e.CellStyle.Font = gridBoldFont;
            }

            if (dgvMain.Columns[e.ColumnIndex].Name == "colPrivilege")
            {
                if (rowItem.Privilege == 3)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                    e.CellStyle.Font = gridBoldFont;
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

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            selectAllToggle = !selectAllToggle;
            btnSelectAll.Text = selectAllToggle ? "⬜ إلغاء تحديد الكل" : "☑️ تحديد الكل";

            var currentDisplayed = dgvMain.DataSource as List<DeviceEmployeeModel>;
            if (currentDisplayed != null)
            {
                foreach (var emp in currentDisplayed)
                {
                    emp.IsSelected = selectAllToggle;
                }

                dgvMain.Refresh();
                UpdateRecordCount();
            }
        }

        // =========================================================================
        // حذف بيانات المستخدمين من الجهاز
        // =========================================================================
        protected override void OnDeleteSelected()
        {
            dgvMain.EndEdit();

            var selected = currentEmployeesList.Where(x => x.IsSelected).ToList();
            if (selected.Count == 0)
            {
                MessageBox.Show("يرجى تحديد مستخدم واحد على الأقل عبر عمود (تحديد) لحذف بياناته من الجهاز.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"تحذير:\nهل أنت متأكد من حذف بيانات ({selected.Count}) مستخدم نهائياً مع بصماتهم من ذاكرة الجهاز؟\n(لن تتأثر سجلات الحركات التاريخية).",
                "تأكيد حذف بيانات المستخدمين", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            if (!ConnectDevice()) return;

            Cursor.Current = Cursors.WaitCursor;
            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Maximum = selected.Count;
            progressBar.Value = 0;

            try
            {
                zk.EnableDevice(1, false);

                int deletedCount = 0;
                List<string> deletedIds = new List<string>();

                for (int i = 0; i < selected.Count; i++)
                {
                    var emp = selected[i];
                    progressBar.Value = i + 1;
                    lblRecordCount.Text = $"🗑️ جاري حذف بيانات المستخدم {emp.EnrollNumber} من الجهاز... ({i + 1}/{selected.Count})";
                    Application.DoEvents();

                    if (zk.SSR_DeleteEnrollData(1, emp.EnrollNumber, 12))
                    {
                        deletedCount++;
                        deletedIds.Add(emp.EnrollNumber);
                    }
                }

                zk.RefreshData(1);

                currentEmployeesList.RemoveAll(x => deletedIds.Contains(x.EnrollNumber));

                ApplyFilter();
                MessageBox.Show($"تم حذف بيانات ({deletedCount}) مستخدم بنجاح من الجهاز وتفريغ مساحتهم!", "نجاح حذف بيانات المستخدمين", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                zk.EnableDevice(1, true);
                DisconnectDevice();
                UpdateStatusBadge(true);
                progressBar.Visible = false;
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnExportBackup_Click(object sender, EventArgs e)
        {
            var selectedWithTemplates = currentEmployeesList.Where(x => x.IsSelected && x.FingerprintCount > 0).ToList();
            if (selectedWithTemplates.Count == 0)
            {
                MessageBox.Show("لا يوجد مستخدمون محددون يملكون قوالب بصمات مسجلة لتصديرهم.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        using (StreamWriter sw = new StreamWriter(sfd.FileName, false))
                        {
                            foreach (var emp in selectedWithTemplates)
                            {
                                foreach (var fp in emp.FingerprintTemplates)
                                {
                                    sw.WriteLine($"{emp.EnrollNumber}|{fp.Key}|{fp.Value}");
                                }
                            }
                        }

                        MessageBox.Show($"تم تصدير قوالب بصمات ({selectedWithTemplates.Count}) مستخدم بنجاح كملف حزمة .dat!", "تم التصدير", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("خطأ أثناء حفظ الحزمة:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}