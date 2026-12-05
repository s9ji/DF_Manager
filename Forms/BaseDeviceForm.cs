using System;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Windows.Forms;
using DF_Manager.Helpers;
using zkemkeeper;

namespace DF_Manager
{
    /// <summary>
    /// النموذج الأساسي الموحد لكافة شاشات التعامل مع أجهزة البصمة
    /// يوفر إدارة الاتصال، شريط الحالة، محرك الفلترة والبحث، وتصدير الإكسل.
    /// </summary>
    public partial class BaseDeviceForm : Form
    {
        #region كائن جهاز البصمة وإعدادات الشبكة

        // الكائن الثابت المشترك مع ZkDeviceHelper لضمان عدم تكرار فتح قنوات الاتصال
        protected CZKEMClass zk => ZkDeviceHelper.zk;

        public string DeviceIP => ConfigHelper.GetIP();
        public int DevicePort => ConfigHelper.GetPortInt();
        public bool IsDeviceConnected => ZkDeviceHelper.IsConnected;

        #endregion

        #region خصائص التحكم في الواجهة (لتمكين وتخصيص الشاشات الفرعية)

        /// <summary>
        /// التحكم في ظهور شريط الأدوات بالكامل
        /// </summary>
        public bool ShowToolbar
        {
            get => pnlToolbar != null && pnlToolbar.Visible;
            set { if (pnlToolbar != null) pnlToolbar.Visible = value; }
        }

        /// <summary>
        /// التحكم بإظهار أو إخفاء حاوية تصفية التواريخ
        /// </summary>
        public bool ShowDateFilter
        {
            get => pnlDateFilter != null && pnlDateFilter.Visible;
            set { if (pnlDateFilter != null) pnlDateFilter.Visible = value; }
        }

        /// <summary>
        /// التحكم بإظهار أو إخفاء شريط البحث
        /// </summary>
        public bool ShowSearchBox
        {
            get => pnlSearch != null && pnlSearch.Visible;
            set { if (pnlSearch != null) pnlSearch.Visible = value; }
        }

        /// <summary>
        /// التحكم بإظهار أو إخفاء زر التحديث
        /// </summary>
        public bool ShowRefreshButton
        {
            get => btnRefresh != null && btnRefresh.Visible;
            set { if (btnRefresh != null) btnRefresh.Visible = value; }
        }

        /// <summary>
        /// التحكم بإظهار أو إخفاء زر تصدير الإكسل
        /// </summary>
        public bool ShowExportButton
        {
            get => btnExportExcel != null && btnExportExcel.Visible;
            set { if (btnExportExcel != null) btnExportExcel.Visible = value; }
        }

        /// <summary>
        /// التحكم بإظهار أو إخفاء التذييل السفلي
        /// </summary>
        public bool ShowFooter
        {
            get => pnlFooter != null && pnlFooter.Visible;
            set { if (pnlFooter != null) pnlFooter.Visible = value; }
        }

        /// <summary>
        /// تاريخ بداية الفترة المحددة
        /// </summary>
        public DateTime DateFrom => dtpFrom != null ? dtpFrom.Value.Date : DateTime.MinValue;

        /// <summary>
        /// تاريخ نهاية الفترة المحددة
        /// </summary>
        public DateTime DateTo => dtpTo != null ? dtpTo.Value.Date : DateTime.MaxValue;

        #endregion

        #region البناء والتهيئة

        public BaseDeviceForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // تفعيل خاصية منع وميض الجدول عند التمرير وإعادة التحجيم
            EnableDoubleBuffering(dgvMain);
            if (dgvMain != null)
            {
                dgvMain.DataError += (s, ev) => { ev.ThrowException = false; };
            }

            // ضبط حدود وألوان الجدول لتكون الخطوط واضحة وكل خلية منفصلة تماماً
            if (dgvMain != null)
            {
                dgvMain.CellBorderStyle = DataGridViewCellBorderStyle.Single;
                dgvMain.GridColor = Color.FromArgb(203, 213, 225);
                dgvMain.RowTemplate.Height = 32;
                dgvMain.ColumnHeadersHeight = 36;
                dgvMain.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
                dgvMain.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvMain.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9F, FontStyle.Bold);
                dgvMain.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvMain.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
                dgvMain.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
                dgvMain.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
                dgvMain.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
                dgvMain.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
                dgvMain.EnableHeadersVisualStyles = false;
            }

            // ضبط عنوان الشاشة
            if (lblFormTitle != null && !string.IsNullOrWhiteSpace(this.Text))
                lblFormTitle.Text = this.Text;

            // ضبط التواريخ الافتراضية (من أول الشهر الحالي حتى اليوم)
            if (dtpFrom != null && dtpTo != null)
            {
                dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                dtpTo.Value = DateTime.Now.Date;
            }

            // تذييل المطور
            if (lblDeveloperFooter != null)
            {
                lblDeveloperFooter.Text = "إعداد وتطوير المهندس أسامة السماوي";
            }

            UpdateRecordCount();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            AutoCheckDeviceConnection();
        }

        #endregion

        #region إدارة الاتصال التلقائي والشارة الذكية

        /// <summary>
        /// فحص الاتصال بالجهاز بشكل ذكي: إذا كان متصلاً مسبقاً يظهر فوراً كمتصل دون إعادة فحص أو قطع اتصال
        /// </summary>
        public void AutoCheckDeviceConnection()
        {
            if (lblConnectionStatus == null || pnlBadge == null) return;

            // إذا كان الجهاز متصلاً بالفعل من الشاشة السابقة أو الرئيسية، نظهر حالته فوراً
            if (ZkDeviceHelper.IsConnected)
            {
                UpdateStatusBadge(true);
                return;
            }

            UpdateBadgeChecking();
            pnlBadge.Refresh();
            lblConnectionStatus.Refresh();

            // فحص واتصال هادئ
            string err;
            bool connected = ZkDeviceHelper.Connect(DeviceIP, DevicePort, out err);
            UpdateStatusBadge(connected);
        }

        /// <summary>
        /// فتح اتصال فعلي ومستمر مع جهاز البصمة لتنفيذ العمليات
        /// </summary>
        public bool ConnectDevice()
        {
            try
            {
                if (ZkDeviceHelper.IsConnected)
                {
                    UpdateStatusBadge(true);
                    return true;
                }

                Cursor.Current = Cursors.WaitCursor;
                string err;
                bool connected = ZkDeviceHelper.Connect(DeviceIP, DevicePort, out err);
                UpdateStatusBadge(connected);

                if (connected)
                {
                    OnDeviceConnected();
                }

                return connected;
            }
            catch (Exception ex)
            {
                UpdateStatusBadge(false);
                ShowError($"حدث خطأ أثناء محاولة الاتصال بجهاز البصمة:\n{ex.Message}");
                return false;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        /// <summary>
        /// قطع الاتصال بجهاز البصمة وإتاحة المنفذ لعمليات أخرى
        /// </summary>
        public void DisconnectDevice()
        {
            try
            {
                ZkDeviceHelper.Disconnect();
            }
            catch { }
            finally
            {
                UpdateStatusBadge(false);
                OnDeviceDisconnected();
            }
        }

        /// <summary>
        /// تحديث ألوان ونصوص الشارة الذكية
        /// </summary>
        public void UpdateStatusBadge(bool isConnected, string customText = null)
        {
            if (lblConnectionStatus == null || pnlBadge == null) return;

            if (isConnected)
            {
                pnlBadge.BackColor = Color.FromArgb(6, 78, 59); // أخضر داكن أنيق
                lblConnectionStatus.ForeColor = Color.FromArgb(52, 211, 153);
                lblConnectionStatus.Text = customText ?? $"🟢 متصل: {DeviceIP}:{DevicePort}";
            }
            else
            {
                pnlBadge.BackColor = Color.FromArgb(69, 10, 10); // أحمر ناعم هادئ
                lblConnectionStatus.ForeColor = Color.FromArgb(248, 113, 113);
                lblConnectionStatus.Text = customText ?? $"🔴 غير متصل ({DeviceIP}:{DevicePort})";
            }
        }

        private void UpdateBadgeChecking()
        {
            if (lblConnectionStatus == null || pnlBadge == null) return;
            pnlBadge.BackColor = Color.FromArgb(69, 26, 3);
            lblConnectionStatus.ForeColor = Color.FromArgb(251, 191, 36);
            lblConnectionStatus.Text = "⏳ جاري التحقق من الاتصال...";
        }

        private void btnTestConnect_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            string err;
            if (ZkDeviceHelper.Connect(DeviceIP, DevicePort, out err))
            {
                try { zk.Beep(1); } catch { }
                UpdateStatusBadge(true);
                ShowSuccess($"تم الاتصال بجهاز البصمة بنجاح واستجاب الجهاز بنغمة تنبيه!\nالعنوان: {DeviceIP}:{DevicePort}", "نجاح الاتصال");
            }
            else
            {
                int errorCode = 0;
                zk.GetLastError(ref errorCode);
                UpdateStatusBadge(false);
                ShowError($"تعذر الاتصال بالجهاز ({DeviceIP}:{DevicePort})!\nرمز الخطأ: {errorCode}\nالسبب: {err}\nيرجى التأكد من تشغيل الجهاز وتوصيل كيبل الشبكة ومطابقة عنوان الـ IP.", "فشل الاتصال");
            }
            Cursor.Current = Cursors.Default;
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (frmSettings frm = new frmSettings())
            {
                frm.ShowDialog(this);
            }
            AutoCheckDeviceConnection();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region محرك البحث والفرز والعداد

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch != null ? txtSearch.Text.Trim() : string.Empty;

            // إشعار الشاشة الفرعية بالكلمة المفتاحية
            OnSearchChanged(keyword);

            // تصفية تلقائية إذا كان الجدول معبأ يدوياً وبدون DataSource
            if (dgvMain != null && dgvMain.DataSource == null && dgvMain.Rows.Count > 0)
            {
                try
                {
                    CurrencyManager cm = (CurrencyManager)BindingContext[dgvMain.Rows];
                    cm.SuspendBinding();

                    foreach (DataGridViewRow row in dgvMain.Rows)
                    {
                        if (string.IsNullOrEmpty(keyword))
                        {
                            row.Visible = true;
                            continue;
                        }

                        bool match = false;
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (cell.Value != null && cell.Value.ToString().IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                match = true;
                                break;
                            }
                        }
                        row.Visible = match;
                    }

                    cm.ResumeBinding();
                }
                catch { }

                UpdateRecordCount();
            }
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            OnApplyFilter();
        }

        private void dgvMain_SelectionChanged(object sender, EventArgs e)
        {
            UpdateRecordCount();
        }

        /// <summary>
        /// تحديث عداد السجلات الإجمالية والمحددة المعروضة في شريط الحالة
        /// </summary>
        public void UpdateRecordCount()
        {
            if (dgvMain == null || lblRecordCount == null) return;

            int total = dgvMain.Rows.Count;
            int selected = 0;

            if (dgvMain.Columns.Contains("colSelect") || dgvMain.Columns.Contains("colCheck"))
            {
                string checkColName = dgvMain.Columns.Contains("colSelect") ? "colSelect" : "colCheck";
                selected = dgvMain.Rows.Cast<DataGridViewRow>()
                    .Count(r => r.Visible && Convert.ToBoolean(r.Cells[checkColName].Value) == true);
            }
            else
            {
                selected = dgvMain.SelectedRows.Count;
            }

            lblRecordCount.Text = $"📊 إجمالي السجلات: {total} | المحدد: {selected}";
        }

        #endregion

        #region إدارة أشرطة التقدم ورسائل الحالة والواجهة

        // نافذة التقدّم الموحّدة (تمنع التفاعل مع الشاشة أثناء العمليات الطويلة)
        private ProgressOverlayForm _progressOverlay;

        /// <summary>
        /// تعيين نص رسالة الحالة في شريط الحالة
        /// </summary>
        public void SetStatus(string message)
        {
            if (lblStatusMessage != null)
            {
                lblStatusMessage.Text = message ?? "جاهز";
            }

            if (_progressOverlay != null && !_progressOverlay.IsDisposed && _progressOverlay.Visible)
            {
                _progressOverlay.SetStatusText(message);
            }
        }

        /// <summary>
        /// تفعيل أو تعطيل وضع الانشغال (تعطيل العناصر وإظهار نافذة الانتظار)
        /// </summary>
        public void SetBusy(bool isBusy, string statusMessage = null)
        {
            Cursor.Current = isBusy ? Cursors.WaitCursor : Cursors.Default;
            if (progressBar != null)
            {
                progressBar.Visible = isBusy;
                progressBar.Style = ProgressBarStyle.Marquee;
            }

            if (!string.IsNullOrEmpty(statusMessage))
            {
                SetStatus(statusMessage);
            }
            else if (!isBusy)
            {
                SetStatus("جاهز");
            }

            if (isBusy)
                ShowOverlay(statusMessage);
            else
                CloseOverlay();
        }

        /// <summary>
        /// إظهار تقدم العملية بقيمة محددة
        /// </summary>
        public void ShowProgress(int current, int max)
        {
            if (progressBar != null)
            {
                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Continuous;
                progressBar.Maximum = Math.Max(1, max);
                progressBar.Value = Math.Min(Math.Max(0, current), progressBar.Maximum);
            }

            if (_progressOverlay != null && !_progressOverlay.IsDisposed && _progressOverlay.Visible)
                _progressOverlay.SetProgress(current, max, null);
            else
                ShowOverlay(null);
        }

        /// <summary>
        /// إخفاء شريط التقدم
        /// </summary>
        public void HideProgress()
        {
            if (progressBar == null) return;
            progressBar.Visible = false;
            progressBar.Value = 0;
        }

        /// <summary>
        /// إظهار نافذة التقدّم وتعطيل الشاشة المالكة لمنع أي تفاعل مزدوج
        /// </summary>
        private void ShowOverlay(string statusMessage)
        {
            if (_progressOverlay != null && !_progressOverlay.IsDisposed)
            {
                if (statusMessage != null) _progressOverlay.SetStatusText(statusMessage);
                _progressOverlay.CenterToOwnerOrScreen(this);
                if (!_progressOverlay.Visible) _progressOverlay.Show(this);
                EnableForm(false);
                return;
            }

            _progressOverlay = new ProgressOverlayForm(string.IsNullOrWhiteSpace(this.Text) ? "جاري التنفيذ..." : this.Text, this);
            if (statusMessage != null) _progressOverlay.SetStatusText(statusMessage);
            _progressOverlay.Show(this);
            EnableForm(false);
        }

        /// <summary>
        /// إغلاق نافذة التقدّم وإعادة تمكين الشاشة المالكة
        /// </summary>
        public void CloseOverlay()
        {
            if (_progressOverlay == null) return;

            try
            {
                if (!_progressOverlay.IsDisposed) _progressOverlay.CloseOverlay();
            }
            catch { }
            finally
            {
                try { _progressOverlay.Dispose(); } catch { }
                _progressOverlay = null;
                if (!IsDisposed && IsHandleCreated) EnableForm(true);
            }
        }

        /// <summary>
        /// تفعيل أو تعطيل كامل الشاشة (يُستخدم مع نافذة التقدّم)
        /// </summary>
        private void EnableForm(bool enabled)
        {
            try
            {
                if (enabled)
                {
                    this.Enabled = true;
                    this.Activate();
                }
                else
                {
                    this.Enabled = false;
                }
            }
            catch { }
        }

        #endregion

        #region مربعات الحوار والتنبيهات الموحدة

        public void ShowSuccess(string message, string title = "نجاح العملية")
        {
            CloseOverlay();
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void ShowWarning(string message, string title = "تنبيه")
        {
            CloseOverlay();
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public void ShowError(string message, string title = "خطأ")
        {
            CloseOverlay();
            MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public bool Confirm(string question, string title = "تأكيد الإجراء")
        {
            CloseOverlay();
            return MessageBox.Show(this, question, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        #endregion

        #region تصدير البيانات إلى Excel

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            OnRefreshData();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            ExportSelectedToExcel();
        }

        protected virtual void ExportSelectedToExcel()
        {
            string error;
            string exportTitle = string.IsNullOrWhiteSpace(this.Text) ? "بيانات_النظام" : this.Text;

            Cursor.Current = Cursors.WaitCursor;
            if (ExcelHelper.ExportGridToExcel(dgvMain, exportTitle, "البيانات", out error))
            {
                ShowSuccess("تم تصدير ملف الإكسل بنجاح بأعلى دقة وتنسيق.");
            }
            else if (!string.IsNullOrEmpty(error))
            {
                ShowWarning(error, "خطأ في التصدير");
            }
            Cursor.Current = Cursors.Default;
        }

        #endregion

        #region دوال قابلة للتجاوز في الشاشات الفرعية (Virtual Hooks)

        protected virtual void OnRefreshData() { }
        protected virtual void OnApplyFilter() { }
        protected virtual void OnSearchChanged(string keyword) { }
        protected virtual void OnDeviceConnected() { }
        protected virtual void OnDeviceDisconnected() { }

        #endregion

        #region مساعدة تقنية (Double Buffering)

        /// <summary>
        /// تفعيل التخزين المؤقت المزدوج لعناصر التحكم لمنع وميض وتداخل الرسم
        /// </summary>
        private static void EnableDoubleBuffering(Control control)
        {
            if (control == null) return;
            try
            {
                typeof(Control).InvokeMember("DoubleBuffered",
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                    null, control, new object[] { true });
            }
            catch { }
        }

        #endregion
    }
}
