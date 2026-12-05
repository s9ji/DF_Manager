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
    /// شاشة إدارة حسابات مستخدمي جهاز البصمة (إضافة، تعديل، حذف، صلاحيات، وتسجيل بصمات)
    /// </summary>
    public partial class frmUserManagement : BaseDeviceForm
    {
        #region الحقول والخدمات

        private readonly UserManagementService _userService = new UserManagementService();
        private List<UserGridModel> _usersList = new List<UserGridModel>();

        // نافذة انتظار انتهاء تسجيل البصمة على الحساس
        private FingerprintWaitForm _enrollWaitForm;
        private string _enrollPendingNumber;

        #endregion

        #region البناء والتهيئة

        public frmUserManagement()
        {
            InitializeComponent();
        }

        private void frmUserManagement_Load(object sender, EventArgs e)
        {
            this.Text = "إدارة مستخدمي جهاز البصمة";
            if (lblFormTitle != null)
                lblFormTitle.Text = this.Text;

            // إخفاء شريط أدوات BaseForm لأن هذه الشاشة تستخدم لوحة مدخلات مخصصة
            ShowToolbar = false;

            // إخفاء كلمة المرور بصرياً في حقل الإدخال (تبقى القيمة الحقيقية متاحة للبرنامج)
            txtPassword.UseSystemPasswordChar = true;

            // الاستماع لنتيجة تسجيل البصمة القادمة من الجهاز
            SubscribeEnrollEvents();

            pnlUserInputs.BringToFront();
            dgvMain.BringToFront();

            cmbPrivilege.SelectedIndex = 0;
            chkEnabled.Checked = true;

            // تعيين الأيقونات
            this.Icon = DF_Manager.Helpers.IconHelper.GetUserManagementIcon();
            btnSaveUser.Image = DF_Manager.Helpers.IconHelper.GetAddIcon();
            btnSaveUser.ImageAlign = ContentAlignment.MiddleRight;
            btnSaveUser.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnUpdateUser.Image = DF_Manager.Helpers.IconHelper.GetEditIcon();
            btnUpdateUser.ImageAlign = ContentAlignment.MiddleRight;
            btnUpdateUser.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnClear.Image = DF_Manager.Helpers.IconHelper.GetClearIcon();
            btnClear.ImageAlign = ContentAlignment.MiddleRight;
            btnClear.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnEnrollFinger.Image = DF_Manager.Helpers.IconHelper.GetEnrollFingerIcon();
            btnEnrollFinger.ImageAlign = ContentAlignment.MiddleRight;
            btnEnrollFinger.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnDeleteUser.Image = DF_Manager.Helpers.IconHelper.GetDeleteIcon();
            btnDeleteUser.ImageAlign = ContentAlignment.MiddleRight;
            btnDeleteUser.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnClearAdmin.Image = DF_Manager.Helpers.IconHelper.GetAdminUnlockIcon();
            btnClearAdmin.ImageAlign = ContentAlignment.MiddleRight;
            btnClearAdmin.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnLoadUsers.Image = DF_Manager.Helpers.IconHelper.GetRefreshIcon();
            btnLoadUsers.ImageAlign = ContentAlignment.MiddleRight;
            btnLoadUsers.TextImageRelation = TextImageRelation.ImageBeforeText;

            SetupGridColumns();
            // تفتح الشاشة نظيفة وسريعة بدون تجميد أو تحميل إجباري عند الفتح
            lblTotalCount.Text = "📊 اضغط على 'عرض الكل' لتحميل مستخدمي الجهاز";
        }

        #endregion

        #region إعداد أعمدة الجدول والتنسيق المرئي

        private void SetupGridColumns()
        {
            dgvMain.AutoGenerateColumns = false;
            dgvMain.Columns.Clear();
            dgvMain.MultiSelect = false;
            dgvMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEnroll", HeaderText = "الرقم الوظيفي", DataPropertyName = "EnrollNumber", Width = 110, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "اسم المستخدم على الجهاز", DataPropertyName = "Name", Width = 210, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFpStatus", HeaderText = "حالة البصمة", DataPropertyName = "FingerprintStatus", Width = 115, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPrivilege", HeaderText = "الصلاحية", DataPropertyName = "PrivilegeText", Width = 120, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCard", HeaderText = "رقم البطاقة", DataPropertyName = "CardNumber", Width = 120, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPassword", HeaderText = "كلمة المرور", DataPropertyName = "Password", Width = 100, ReadOnly = true });
            dgvMain.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEnabled", HeaderText = "حالة الحساب", DataPropertyName = "EnabledText", Width = 100, ReadOnly = true });

            dgvMain.DataError += (s, e) => { e.ThrowException = false; };

            dgvMain.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvMain.Rows.Count || e.ColumnIndex < 0 || e.ColumnIndex >= dgvMain.Columns.Count) return;
                var item = dgvMain.Rows[e.RowIndex].DataBoundItem as UserGridModel;
                if (item == null) return;

                string colName = dgvMain.Columns[e.ColumnIndex].Name;

                if (colName == "colFpStatus")
                {
                    if (item.FingerprintCount > 0)
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);
                    }
                    else
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                    }
                }
                else if (colName == "colPrivilege")
                {
                    if (item.Privilege == 3)
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                    }
                }
                else if (colName == "colEnabled")
                {
                    e.Value = item.IsEnabled ? "مفعل" : "معطل";
                    e.CellStyle.ForeColor = item.IsEnabled ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);
                    e.FormattingApplied = true;
                }
                else if (colName == "colPassword")
                {
                    // إخفاء كلمة المرور في الجدول (عرض نقاط بعدد الأحرف)
                    if (!string.IsNullOrEmpty(item.Password))
                    {
                        e.Value = new string('●', Math.Min(item.Password.Length, 12));
                        e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139);
                        e.FormattingApplied = true;
                    }
                }
            };

            dgvMain.SelectionChanged += dgvMain_SelectionChanged;
        }

        #endregion

        #region العمليات الأساسية وإدارة المستخدمين

        /// <summary>
        /// زر عرض الكل: تحميل وتحديث قائمة المستخدمين عند الطلب
        /// </summary>
        private void btnLoadUsers_Click(object sender, EventArgs e)
        {
            OnRefreshData();
        }

        /// <summary>
        /// 1. قراءة وتحديث قائمة المستخدمين مع عدد بصمات كل مستخدم مع معالجة الأخطاء
        /// </summary>
        protected override void OnRefreshData()
        {
            if (!ConnectDevice())
            {
                ShowWarning("تعذر الاتصال بجهاز البصمة.\nيرجى التأكد من تشغيل الجهاز وتوصيله بالشبكة بشكل صحيح.");
                return;
            }

            SetBusy(true, "⏳ جاري قراءة بيانات وبصمات المستخدمين من الجهاز...");
            _usersList.Clear();
            ClearInputFields();

            try
            {
                _usersList = _userService.GetAllUsers(zk);
                ApplyFilter();
                if (_usersList.Count > 0)
                {
                    ShowSuccess($"تم تحميل بيانات ({_usersList.Count}) مستخدم بنجاح من جهاز البصمة.", "اكتمال التحميل");
                }
                else
                {
                    ShowWarning("جهاز البصمة متصل بنجاح لكن لا يوجد مستخدمين مسجلين في الذاكرة حالياً.", "تنبيه");
                }
            }
            catch (Exception ex)
            {
                ShowError("حدث استثناء أثناء قراءة بيانات المستخدمين من جهاز البصمة:\n\n" + ex.Message + "\n\nالتفاصيل:\n" + ex.ToString());
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// 2. إضافة مستخدم جديد إلى جهاز البصمة
        /// </summary>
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
                ShowWarning("يرجى إدخال الرقم الوظيفي أولاً.");
                txtEnrollNumber.Focus();
                return;
            }

            if (_usersList.Any(u => u.EnrollNumber.Equals(enroll, StringComparison.OrdinalIgnoreCase)))
            {
                ShowWarning($"المستخدم صاحب الرقم [{enroll}] مسجل مسبقاً في جهاز البصمة.\nإذا كنت تريد تعديل بياناته، يرجى الضغط على زر 'تعديل البيانات'.", "المستخدم موجود مسبقاً");
                return;
            }

            if (!ConnectDevice()) return;

            SetBusy(true, "⏳ جاري إضافة المستخدم إلى جهاز البصمة...");
            try
            {
                string error;
                bool ok = _userService.SaveOrUpdateUser(zk, enroll, name, pwd, card, privilege, isEnabled, out error);

                if (ok)
                {
                    // عرض الموظف الجديد بمفرده في السجل دون تحميل كافة المستخدمين
                    var newUser = new UserGridModel
                    {
                        EnrollNumber = enroll,
                        Name = string.IsNullOrWhiteSpace(name) ? enroll : name,
                        Password = pwd,
                        CardNumber = card,
                        Privilege = privilege,
                        IsEnabled = isEnabled,
                        FingerprintCount = 0
                    };

                    _usersList.Clear();
                    _usersList.Add(newUser);
                    ApplyFilter();

                    if (dgvMain.Rows.Count > 0)
                    {
                        dgvMain.Rows[0].Selected = true;
                    }

                    // السؤال فوراً لإضافة بصمة للموظف
                    DialogResult askFp = MessageBox.Show(
                        $"تمت إضافة الموظف [{newUser.Name}] بنجاح إلى جهاز البصمة.\n\nهل تريد تسجيل البصمة للموظف؟",
                        "تسجيل بصمة موظف",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);

                    if (askFp == DialogResult.Yes)
                    {
                        EnrollFingerprintForUser(enroll, newUser.Name, false);
                    }
                }
                else
                {
                    ShowWarning("تعذر حفظ بيانات المستخدم في جهاز البصمة:\n" + error);
                }
            }
            catch (Exception ex)
            {
                ShowError("حدث خطأ أثناء إضافة المستخدم:\n" + ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// 3. تعديل بيانات مستخدم موجود (بدون المساس بقوالب البصمات المسجلة)
        /// </summary>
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
                ShowWarning("يرجى تحديد مستخدم من الجدول أو كتابة رقمه الوظيفي لتعديله.");
                return;
            }

            if (!_usersList.Any(u => u.EnrollNumber.Equals(enroll, StringComparison.OrdinalIgnoreCase)))
            {
                ShowWarning($"الرقم الوظيفي [{enroll}] غير مسجل في الجهاز حالياً.\nلإضافته كمستخدم جديد، يرجى الضغط على زر 'إضافة جديد'.", "المستخدم غير موجود");
                return;
            }

            if (!ConnectDevice()) return;

            SetBusy(true, "⏳ جاري تحديث بيانات المستخدم في جهاز البصمة...");
            try
            {
                string error;
                bool ok = _userService.SaveOrUpdateUser(zk, enroll, name, pwd, card, privilege, isEnabled, out error);

                if (ok)
                {
                    ShowSuccess("تم تعديل وتحديث بيانات المستخدم في جهاز البصمة بنجاح.", "تم التعديل");
                    OnRefreshData();
                }
                else
                {
                    ShowWarning("تعذر تعديل بيانات المستخدم في جهاز البصمة:\n" + error);
                }
            }
            catch (Exception ex)
            {
                ShowError("حدث خطأ أثناء تعديل المستخدم:\n" + ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// 4. تسجيل بصمة الإصبع عن بُعد على حساس جهاز البصمة
        /// </summary>
        private void btnEnrollFinger_Click(object sender, EventArgs e)
        {
            string enroll = txtEnrollNumber.Text.Trim();
            string name = txtName.Text.Trim();

            if (string.IsNullOrEmpty(enroll))
            {
                ShowWarning("يرجى اختيار موظف من الجدول أو كتابة رقمه الوظيفي أولاً لبدء تسجيل بصمته.");
                txtEnrollNumber.Focus();
                return;
            }

            EnrollFingerprintForUser(enroll, name, true);
        }

        /// <summary>
        /// بدء عملية تسجيل بصمة الإصبع لمستخدم محدد
        /// </summary>
        private bool EnrollFingerprintForUser(string enroll, string name, bool refreshAllAfterwards)
        {
            using (frmSelectFinger dlg = new frmSelectFinger(enroll, name))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return false;

                int fingerIndex = dlg.SelectedFingerIndex;
                string fingerName = dlg.SelectedFingerName;

                if (!ConnectDevice()) return false;

                SetBusy(true, "⏳ جاري توجيه جهاز البصمة لوضع التسجيل...");
                bool started;
                string error;
                try
                {
                    started = _userService.StartEnrollFingerprint(zk, enroll, fingerIndex, out error);
                }
                catch (Exception ex)
                {
                    started = false;
                    error = ex.Message;
                }
                finally
                {
                    SetBusy(false);
                }

                if (!started)
                {
                    ShowWarning("تعذر تحويل جهاز البصمة إلى وضع التسجيل.\n" + error +
                                "\n\nيرجى التأكد من أن شاشة الجهاز الرئيسية غير مشغولة بالقوائم.", "تعذر بدء التسجيل");
                    return false;
                }

                // انتظار انتهاء التسجيل فعلياً عبر أحداث SDK بدل إظهار رسالة نجاح وهمية
                bool enrolled;
                string resultMessage;

                _enrollPendingNumber = enroll;
                using (var waitForm = new FingerprintWaitForm(enroll, fingerName, 60))
                {
                    _enrollWaitForm = waitForm;
                    try
                    {
                        DialogResult waitResult = waitForm.ShowDialog(this);
                        enrolled = waitResult == DialogResult.OK;
                        resultMessage = waitForm.ResultMessage;
                    }
                    finally
                    {
                        _enrollWaitForm = null;
                        _enrollPendingNumber = null;
                    }
                }

                if (enrolled)
                {
                    ShowSuccess($"✅ تم تسجيل بصمة إصبع ({fingerName}) للموظف [{enroll}] على الجهاز بنجاح.", "اكتمال تسجيل البصمة");
                    // تحديث عدد البصمات للموظف في القائمة دون إزالة ظهوره الفردي
                    var u = _usersList.FirstOrDefault(x => x.EnrollNumber.Equals(enroll, StringComparison.OrdinalIgnoreCase));
                    if (u != null)
                    {
                        u.FingerprintCount++;
                        ApplyFilter();
                    }
                }
                else
                {
                    ShowWarning("لم يكتمل تسجيل البصمة.\n" + resultMessage, "تسجيل البصمة غير مكتمل");
                }

                if (refreshAllAfterwards)
                {
                    OnRefreshData();
                }

                return enrolled;
            }
        }

        /// <summary>
        /// الاشتراك في أحداث تسجيل البصمة القادمة من الجهاز
        /// </summary>
        private void SubscribeEnrollEvents()
        {
            try
            {
                UnsubscribeEnrollEvents();
                zk.OnEnrollFingerEx += Zk_OnEnrollFingerEx;
                zk.OnEnrollFinger += Zk_OnEnrollFinger;
            }
            catch (Exception ex)
            {
                DF_Manager.Helpers.AppLogger.Warn("تعذر الاشتراك في أحداث تسجيل البصمة: " + ex.Message);
            }
        }

        private void UnsubscribeEnrollEvents()
        {
            try
            {
                zk.OnEnrollFingerEx -= Zk_OnEnrollFingerEx;
                zk.OnEnrollFinger -= Zk_OnEnrollFinger;
            }
            catch { }
        }

        /// <summary>
        /// حدث تسجيل البصمة (الأجهزة الحديثة - الرقم الوظيفي نصي)
        /// </summary>
        private void Zk_OnEnrollFingerEx(string EnrollNumber, int FingerIndex, int ActionResult, int TemplateLength)
        {
            var waitForm = _enrollWaitForm;
            if (waitForm == null) return;

            string incoming = (EnrollNumber ?? string.Empty).Trim();
            if (!string.Equals(incoming, _enrollPendingNumber ?? string.Empty, StringComparison.OrdinalIgnoreCase))
                return;

            try { waitForm.ReportEnrollResult(ActionResult, TemplateLength); } catch { }
        }

        /// <summary>
        /// حدث تسجيل البصمة (الأجهزة القديمة - الرقم الوظيفي رقمي)
        /// </summary>
        private void Zk_OnEnrollFinger(int EnrollNumber, int FingerIndex, int ActionResult, int TemplateLength)
        {
            var waitForm = _enrollWaitForm;
            if (waitForm == null) return;

            if (!string.Equals(EnrollNumber.ToString(), _enrollPendingNumber ?? string.Empty, StringComparison.OrdinalIgnoreCase))
                return;

            try { waitForm.ReportEnrollResult(ActionResult, TemplateLength); } catch { }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            UnsubscribeEnrollEvents();
            base.OnFormClosed(e);
        }

        /// <summary>
        /// 5. حذف مستخدم من جهاز البصمة
        /// </summary>
        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvMain.CurrentRow == null)
            {
                ShowWarning("يرجى اختيار مستخدم من الجدول لحذفه.");
                return;
            }

            var selectedUser = dgvMain.CurrentRow.DataBoundItem as UserGridModel;
            if (selectedUser == null) return;

            if (!Confirm($"هل أنت متأكد من رغبتك في حذف المستخدم صاحب الرقم الوظيفي [{selectedUser.EnrollNumber}] نهائياً مع كافة بصماته من جهاز البصمة؟", "تأكيد حذف المستخدم"))
                return;

            if (!ConnectDevice()) return;

            SetBusy(true, "⏳ جاري حذف المستخدم من جهاز البصمة...");
            try
            {
                string error;
                bool ok = _userService.DeleteUser(zk, selectedUser.EnrollNumber, out error);

                if (ok)
                {
                    ShowSuccess("تم حذف المستخدم وبصماته من جهاز البصمة بنجاح.", "اكتمال الحذف");
                    OnRefreshData();
                }
                else
                {
                    ShowWarning("تعذر حذف المستخدم من جهاز البصمة:\n" + error);
                }
            }
            catch (Exception ex)
            {
                ShowError("حدث خطأ أثناء تنفيذ الحذف:\n" + ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// 6. إلغاء صلاحية المشرف (فك قفل جهاز البصمة)
        /// </summary>
        private void btnClearAdmin_Click(object sender, EventArgs e)
        {
            if (dgvMain.CurrentRow == null)
            {
                ShowWarning("يرجى اختيار المشرف المطلوب إلغاء صلاحيته من الجدول.");
                return;
            }

            var selectedUser = dgvMain.CurrentRow.DataBoundItem as UserGridModel;
            if (selectedUser == null) return;

            if (selectedUser.Privilege == 0)
            {
                ShowSuccess("المستخدم المحدد بالفعل صاحب صلاحية مستخدم عادي.");
                return;
            }

            if (!Confirm($"هل ترغب في إلغاء صلاحية الإدارة عن المستخدم [{selectedUser.EnrollNumber}] وتحويله إلى مستخدم عادي في جهاز البصمة؟", "تأكيد تعديل الصلاحية"))
                return;

            if (!ConnectDevice()) return;

            SetBusy(true, "⏳ جاري إلغاء صلاحية الإدارة...");
            try
            {
                string error;
                bool ok = _userService.ClearAdminPrivilege(zk, selectedUser, out error);

                if (ok)
                {
                    ShowSuccess("تم إلغاء صلاحية المشرف بنجاح وأصبح الحساب مستخدماً عادياً.", "تمت العملية");
                    OnRefreshData();
                }
                else
                {
                    ShowWarning("تعذر تعديل صلاحية المستخدم في جهاز البصمة:\n" + error);
                }
            }
            catch (Exception ex)
            {
                ShowError("حدث خطأ أثناء تعديل الصلاحية:\n" + ex.Message);
            }
            finally
            {
                SetBusy(false);
            }
        }

        #endregion

        #region التحديد، البحث، وتفريغ الحقول

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvMain.CurrentRow != null && dgvMain.CurrentRow.Index >= 0)
                {
                    var user = dgvMain.CurrentRow.DataBoundItem as UserGridModel;
                    if (user != null)
                    {
                        txtEnrollNumber.Text = user.EnrollNumber ?? "";
                        txtName.Text = user.Name ?? "";
                        txtPassword.Text = user.Password ?? "";
                        txtCardNumber.Text = user.CardNumber ?? "";
                        cmbPrivilege.SelectedIndex = user.Privilege == 3 ? 1 : 0;
                        chkEnabled.Checked = user.IsEnabled;
                    }
                }
            }
            catch { }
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

        private void txtUserSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string keyword = txtUserSearch.Text.Trim();
            var filtered = string.IsNullOrEmpty(keyword)
                ? _usersList
                : _usersList.Where(u => u.EnrollNumber.Contains(keyword) || u.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            dgvMain.DataSource = null;
            dgvMain.DataSource = filtered;
            lblTotalCount.Text = $"📊 إجمالي المستخدمين في الجهاز: {_usersList.Count} | المعروض حالياً: {filtered.Count}";
            if (lblRecordCount != null)
                lblRecordCount.Text = $"📊 إجمالي المستخدمين: {filtered.Count}";
        }

        #endregion
    }
}
