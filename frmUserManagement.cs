using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DF_Manager
{
    public partial class frmUserManagement : BaseDeviceForm
    {
        public class UserGridModel
        {
            public string EnrollNumber { get; set; }
            public string Name { get; set; }
            public int Privilege { get; set; }
            public string PrivilegeText => Privilege == 3 ? "مشرف (Admin)" : "مستخدم عادي";
            public string Password { get; set; }
            public string CardNumber { get; set; }
            public bool IsEnabled { get; set; }
            public int FingerprintCount { get; set; }
            public string FingerprintStatus => FingerprintCount > 0 ? $"{FingerprintCount} بصمة" : "بدون بصمة";
        }

        private List<UserGridModel> usersList = new List<UserGridModel>();

        public frmUserManagement()
        {
            InitializeComponent();
        }

        private void frmUserManagement_Load(object sender, EventArgs e)
        {
            this.Text = "إدارة مستخدمي جهاز البصمة";
            if (lblFormTitle != null)
                lblFormTitle.Text = this.Text;

            // إخفاء حاوية الفلاتر والأيام الموروثة من النموذج الأساسي
            if (pnlControlsContainer != null)
                pnlControlsContainer.Visible = false;

            // ترتيب اللوحات ليكون الهيدر في القمة والمدخلات تحته مباشرة
            pnlHeader.SendToBack();
            pnlUserInputs.BringToFront();
            dgvMain.BringToFront();

            cmbPrivilege.SelectedIndex = 0;
            chkEnabled.Checked = true;

            SetupGridColumns();
            OnRefreshData();
        }

        private void SetupGridColumns()
        {
            dgvMain.AutoGenerateColumns = false;
            dgvMain.Columns.Clear();
            dgvMain.MultiSelect = false;
            dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEnroll", HeaderText = "الرقم الوظيفي", DataPropertyName = "EnrollNumber", Width = 110, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "اسم المستخدم على الجهاز", DataPropertyName = "Name", Width = 210, ReadOnly = true });

            // عمود حالة وعدد البصمات
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFpStatus", HeaderText = "حالة البصمة", DataPropertyName = "FingerprintStatus", Width = 115, ReadOnly = true });

            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrivilege", HeaderText = "الصلاحية", DataPropertyName = "PrivilegeText", Width = 120, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCard", HeaderText = "رقم البطاقة", DataPropertyName = "CardNumber", Width = 120, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPassword", HeaderText = "كلمة المرور", DataPropertyName = "Password", Width = 100, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEnabled", HeaderText = "حالة الحساب", Width = 100, ReadOnly = true });

            dgvMain.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvMain.Rows.Count) return;
                var item = dgvMain.Rows[e.RowIndex].DataBoundItem as UserGridModel;
                if (item == null) return;

                // تلوين حالة البصمة (أخضر إذا كانت مسجلة / رمادي إذا لم تبصم)
                if (dgvMain.Columns[e.ColumnIndex].Name == "colFpStatus")
                {
                    if (item.FingerprintCount > 0)
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);
                        e.CellStyle.Font = new Font(dgvMain.Font, FontStyle.Bold);
                    }
                    else
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                    }
                }

                if (dgvMain.Columns[e.ColumnIndex].Name == "colPrivilege")
                {
                    if (item.Privilege == 3)
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                        e.CellStyle.Font = new Font(dgvMain.Font, FontStyle.Bold);
                    }
                }

                if (dgvMain.Columns[e.ColumnIndex].Name == "colEnabled")
                {
                    e.Value = item.IsEnabled ? "مفعل" : "معطل";
                    e.CellStyle.ForeColor = item.IsEnabled ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = new Font(dgvMain.Font, FontStyle.Bold);
                    e.FormattingApplied = true;
                }
            };

            dgvMain.SelectionChanged += dgvMain_SelectionChanged;
        }

        // =========================================================================
        // 1. قراءة وتحديث قائمة المستخدمين مع عدد بصمات كل مستخدم
        // =========================================================================
        protected override void OnRefreshData()
        {
            if (!ConnectDevice())
            {
                MessageBox.Show("تعذر الاتصال بجهاز البصمة.\nيرجى التأكد من تشغيل الجهاز وتوصيله بالشبكة بشكل صحيح.",
                                "تنبيه الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            usersList.Clear();
            ClearInputFields();

            try
            {
                zk.EnableDevice(1, false);

                // قراءة الحسابات وقوالب البصمات إلى الذاكرة السريعة للـ PC
                zk.ReadAllUserID(1);
                zk.ReadAllTemplate(1);

                string enrollNum, name, password;
                int privilege;
                bool enabled;

                while (zk.SSR_GetAllUserInfo(1, out enrollNum, out name, out password, out privilege, out enabled))
                {
                    if (string.IsNullOrWhiteSpace(enrollNum)) continue;
                    enrollNum = enrollNum.Trim();

                    string card = "";
                    zk.GetStrCardNumber(out card);

                    // فحص عدد البصمات المسجلة لهذا المستخدم (من الإصبع 0 إلى 9)
                    int fpCount = 0;
                    for (int finger = 0; finger < 10; finger++)
                    {
                        string tmpData = "";
                        int tmpLength = 0;
                        if (zk.SSR_GetUserTmpStr(1, enrollNum, finger, out tmpData, out tmpLength))
                        {
                            if (!string.IsNullOrEmpty(tmpData))
                                fpCount++;
                        }
                    }

                    usersList.Add(new UserGridModel
                    {
                        EnrollNumber = enrollNum,
                        Name = name?.Trim() ?? "",
                        Privilege = privilege,
                        Password = password?.Trim() ?? "",
                        CardNumber = card?.Trim() ?? "",
                        IsEnabled = enabled,
                        FingerprintCount = fpCount
                    });
                }

                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء قراءة بيانات المستخدمين من جهاز البصمة:\n" + ex.Message,
                                "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                zk.EnableDevice(1, true);
                DisconnectDevice();
                UpdateStatusBadge(true);
                Cursor.Current = Cursors.Default;
            }
        }

        // =========================================================================
        // 2. إضافة مستخدم جديد إلى جهاز البصمة
        // =========================================================================
        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            string enroll = txtEnrollNumber.Text.Trim();
            string name = txtName.Text.Trim();
            string pwd = txtPassword.Text.Trim();
            string card = txtCardNumber.Text.Trim();
            int privilege = cmbPrivilege.SelectedIndex == 1 ? 3 : 0;
            bool isEnabled = chkEnabled.Checked;

            if (string.IsNullOrEmpty(enroll))
            {
                MessageBox.Show("يرجى إدخال الرقم الوظيفي أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEnrollNumber.Focus();
                return;
            }

            // التحقق من عدم تكرار الرقم
            if (usersList.Any(u => u.EnrollNumber.Equals(enroll, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"المستخدم صاحب الرقم [{enroll}] مسجل مسبقاً في جهاز البصمة.\nإذا كنت تريد تعديل بياناته، يرجى الضغط على زر 'تعديل البيانات'.",
                                "المستخدم موجود مسبقاً", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ConnectDevice()) return;

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                zk.EnableDevice(1, false);

                bool userSet = zk.SSR_SetUserInfo(1, enroll, name, pwd, privilege, isEnabled);

                if (!string.IsNullOrEmpty(card))
                {
                    zk.SetStrCardNumber(card);
                }

                zk.RefreshData(1);
                zk.Beep(1);

                if (userSet)
                {
                    MessageBox.Show("تمت إضافة الموظف بنجاح إلى جهاز البصمة.\nيمكنك الآن تسجيل بصمة إصبعه بالضغط على زر 'تسجيل البصمة'.",
                                    "اكتمال الإضافة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OnRefreshData();
                }
                else
                {
                    MessageBox.Show("تعذر حفظ بيانات المستخدم في جهاز البصمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء إضافة المستخدم:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                zk.EnableDevice(1, true);
                DisconnectDevice();
                UpdateStatusBadge(true);
                Cursor.Current = Cursors.Default;
            }
        }

        // =========================================================================
        // 3. تعديل بيانات مستخدم موجود (بدون المساس بالبصمات)
        // =========================================================================
        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            string enroll = txtEnrollNumber.Text.Trim();
            string name = txtName.Text.Trim();
            string pwd = txtPassword.Text.Trim();
            string card = txtCardNumber.Text.Trim();
            int privilege = cmbPrivilege.SelectedIndex == 1 ? 3 : 0;
            bool isEnabled = chkEnabled.Checked;

            if (string.IsNullOrEmpty(enroll))
            {
                MessageBox.Show("يرجى تحديد مستخدم من الجدول أو كتابة رقمه الوظيفي لتعديله.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!usersList.Any(u => u.EnrollNumber.Equals(enroll, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"الرقم الوظيفي [{enroll}] غير مسجل في الجهاز حالياً.\nلإضافته كمستخدم جديد، يرجى الضغط على زر 'إضافة جديد'.",
                                "المستخدم غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ConnectDevice()) return;

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                zk.EnableDevice(1, false);

                bool userSet = zk.SSR_SetUserInfo(1, enroll, name, pwd, privilege, isEnabled);

                if (!string.IsNullOrEmpty(card))
                {
                    zk.SetStrCardNumber(card);
                }

                zk.RefreshData(1);
                zk.Beep(1);

                if (userSet)
                {
                    MessageBox.Show("تم تعديل وتحديث بيانات المستخدم في جهاز البصمة بنجاح.",
                                    "تم التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OnRefreshData();
                }
                else
                {
                    MessageBox.Show("تعذر تعديل بيانات المستخدم في جهاز البصمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تعديل المستخدم:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                zk.EnableDevice(1, true);
                DisconnectDevice();
                UpdateStatusBadge(true);
                Cursor.Current = Cursors.Default;
            }
        }

        // =========================================================================
        // 4. تسجيل بصمة الإصبع (مع التحقق الصارم من وجود المستخدم أولاً)
        // =========================================================================
        private void btnEnrollFinger_Click(object sender, EventArgs e)
        {
            string enroll = txtEnrollNumber.Text.Trim();
            string name = txtName.Text.Trim();

            if (string.IsNullOrEmpty(enroll))
            {
                MessageBox.Show("يرجى اختيار موظف من الجدول أو كتابة رقمه الوظيفي أولاً لبدء تسجيل بصمته.",
                                "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEnrollNumber.Focus();
                return;
            }

            // التحقق من وجود المستخدم في جهاز البصمة أولاً لمنع اللخبطة
            bool userExists = usersList.Any(u => u.EnrollNumber.Equals(enroll, StringComparison.OrdinalIgnoreCase));
            if (!userExists)
            {
                MessageBox.Show(
                    $"المستخدم صاحب الرقم [{enroll}] غير موجود على جهاز البصمة حتى الآن.\n\n" +
                    "يرجى الضغط على زر 'إضافة جديد' لحفظ بيانات الموظف في الجهاز أولاً، ثم البدء بتسجيل بصمة إصبعه.",
                    "تنبيه - المستخدم غير موجود", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // فتح شاشة تحديد الإصبع المنبثقة
            using (frmSelectFinger dlg = new frmSelectFinger(enroll, name))
            {
                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                int fingerIndex = dlg.SelectedFingerIndex;
                string fingerName = dlg.SelectedFingerName;

                if (!ConnectDevice()) return;

                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    // فك قفل الجهاز وشاشته ليتمكن الموظف من استخدام الحساس
                    zk.EnableDevice(1, true);

                    // أمر بدء التسجيل عن بُعد
                    bool started = zk.StartEnrollEx(enroll, fingerIndex, 1);

                    if (started)
                    {
                        MessageBox.Show(
                            $"انتقل جهاز البصمة الآن إلى شاشة التسجيل لإصبع ({fingerName}).\n\n" +
                            "يرجى من الموظف وضع إصبعه على حساس جهاز البصمة 3 مرات متتالية لاكتمال التسجيل.",
                            "جهاز البصمة جاهز للتسجيل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("تعذر تحويل جهاز البصمة إلى وضع التسجيل، يرجى التأكد من أن شاشة الجهاز الرئيسية غير مشغولة بالقوائم.",
                                        "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء إرسال أمر البصمة:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    DisconnectDevice();
                    UpdateStatusBadge(true);
                    Cursor.Current = Cursors.Default;

                    // تحديث الجدول تلقائياً ليظهر عدد البصمات الجديد فوراً
                    OnRefreshData();
                }
            }
        }

        // =========================================================================
        // 5. حذف مستخدم من جهاز البصمة
        // =========================================================================
        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvMain.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار مستخدم من الجدول لحذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedUser = dgvMain.CurrentRow.DataBoundItem as UserGridModel;
            if (selectedUser == null) return;

            DialogResult confirm = MessageBox.Show(
                $"هل أنت متأكد من رغبتك في حذف المستخدم صاحب الرقم الوظيفي [{selectedUser.EnrollNumber}] نهائياً مع كافة بصماته من جهاز البصمة؟",
                "تأكيد حذف المستخدم", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            if (!ConnectDevice()) return;

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                zk.EnableDevice(1, false);

                if (zk.SSR_DeleteEnrollData(1, selectedUser.EnrollNumber, 12))
                {
                    zk.RefreshData(1);
                    MessageBox.Show("تم حذف المستخدم وبصماته من جهاز البصمة بنجاح.",
                                    "اكتمال الحذف", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OnRefreshData();
                }
                else
                {
                    MessageBox.Show("تعذر حذف المستخدم من جهاز البصمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تنفيذ الحذف:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                zk.EnableDevice(1, true);
                DisconnectDevice();
                UpdateStatusBadge(true);
                Cursor.Current = Cursors.Default;
            }
        }

        // =========================================================================
        // 6. إلغاء صلاحية المشرف (فك قفل جهاز البصمة)
        // =========================================================================
        private void btnClearAdmin_Click(object sender, EventArgs e)
        {
            if (dgvMain.CurrentRow == null)
            {
                MessageBox.Show("يرجى اختيار المشرف المطلوب إلغاء صلاحيته من الجدول.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedUser = dgvMain.CurrentRow.DataBoundItem as UserGridModel;
            if (selectedUser == null) return;

            if (selectedUser.Privilege == 0)
            {
                MessageBox.Show("المستخدم المحدد بالفعل صاحب صلاحية مستخدم عادي.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"هل ترغب في إلغاء صلاحية الإدارة عن المستخدم [{selectedUser.EnrollNumber}] وتحويله إلى مستخدم عادي في جهاز البصمة؟",
                "تأكيد تعديل الصلاحية", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            if (!ConnectDevice()) return;

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                zk.EnableDevice(1, false);

                bool ok = zk.SSR_SetUserInfo(1, selectedUser.EnrollNumber, selectedUser.Name, selectedUser.Password, 0, selectedUser.IsEnabled);
                zk.RefreshData(1);

                if (ok)
                {
                    MessageBox.Show("تم إلغاء صلاحية المشرف بنجاح وأصبح الحساب مستخدماً عادياً.",
                                    "تمت العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OnRefreshData();
                }
            }
            finally
            {
                zk.EnableDevice(1, true);
                DisconnectDevice();
                UpdateStatusBadge(true);
                Cursor.Current = Cursors.Default;
            }
        }

        // =========================================================================
        // 7. التحديد، البحث، وتفريغ الحقول
        // =========================================================================
        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMain.CurrentRow != null)
            {
                var user = dgvMain.CurrentRow.DataBoundItem as UserGridModel;
                if (user != null)
                {
                    txtEnrollNumber.Text = user.EnrollNumber;
                    txtName.Text = user.Name;
                    txtPassword.Text = user.Password;
                    txtCardNumber.Text = user.CardNumber;
                    cmbPrivilege.SelectedIndex = user.Privilege == 3 ? 1 : 0;
                    chkEnabled.Checked = user.IsEnabled;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            txtEnrollNumber.Clear();
            txtName.Clear();
            txtPassword.Clear();
            txtCardNumber.Clear();
            cmbPrivilege.SelectedIndex = 0;
            chkEnabled.Checked = true;
            txtEnrollNumber.Focus();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string keyword = txtSearch.Text.Trim();
            var filtered = string.IsNullOrEmpty(keyword)
                ? usersList
                : usersList.Where(u => u.EnrollNumber.Contains(keyword) || u.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            dgvMain.DataSource = null;
            dgvMain.DataSource = filtered;
            lblTotalCount.Text = $"إجمالي المستخدمين في الجهاز: {usersList.Count} | المعروض حالياً: {filtered.Count}";
            if (lblRecordCount != null)
                lblRecordCount.Text = $"إجمالي المستخدمين: {filtered.Count}";
        }
    }
}