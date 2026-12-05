using System;
using System.Drawing;
using System.Windows.Forms;

namespace DF_Manager
{
    /// <summary>
    /// لوحة التحكم الرئيسية لنظام إدارة أجهزة البصمة DF_Manager
    /// </summary>
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();

            // تعيين الأيقونات الفخمة للنافذة والأزرار
            this.Icon = DF_Manager.Helpers.IconHelper.GetMainAppIcon();
            btnQuickConnect.Image = DF_Manager.Helpers.IconHelper.GetConnectIcon();
            btnDisconnect.Image = DF_Manager.Helpers.IconHelper.GetDisconnectIcon();
            btnGeneralSettings.Image = DF_Manager.Helpers.IconHelper.GetSettingsGearIcon();

            // جعل كروت الواجهة قابلة للنقر بالكامل
            pnlCardConsolidation.Cursor = Cursors.Hand;
            pnlCardUsers.Cursor = Cursors.Hand;
            pnlCardAttendance.Cursor = Cursors.Hand;

            pnlCardConsolidation.Click += btnConsolidation_Click;
            lblTitle1.Click += btnConsolidation_Click;
            lblSubtitle1.Click += btnConsolidation_Click;
            lblDesc1.Click += btnConsolidation_Click;

            pnlCardUsers.Click += btnRestore_Click;
            lblTitle2.Click += btnRestore_Click;
            lblSubtitle2.Click += btnRestore_Click;
            lblDesc2.Click += btnRestore_Click;

            pnlCardAttendance.Click += btnAttendance_Click;
            lblTitle3.Click += btnAttendance_Click;
            lblSubtitle3.Click += btnAttendance_Click;
            lblDesc3.Click += btnAttendance_Click;

            // إتاحة النقر على شارة الترخيص لتفعيل أو ترقية الترخيص
            lblLicenseStatus.Click += (s, e) =>
            {
                using (var act = new Forms.frmActivation())
                {
                    act.ShowDialog(this);
                    UpdateLicenseStatusUI();
                }
            };

            UpdateConnectionStatusUI();
            UpdateLicenseStatusUI();

            // فحص أمني دوري لصلاحية الترخيص ومنع التلاعب بالوقت أثناء تشغيل البرنامج
            InitLicenseGuardTimer();

            // إعداد شعار وهوية الشركة (إبداع سوفت)
            InitCompanyBranding();
        }

        private void InitCompanyBranding()
        {
            try
            {
                var logo = DF_Manager.Helpers.IconHelper.GetCompanyLogo();
                if (logo != null)
                {
                    PictureBox picLogo = new PictureBox
                    {
                        Image = logo,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Size = new Size(64, 64),
                        Location = new Point(pnlHeader.Width - 85, 8),
                        Anchor = AnchorStyles.Top | AnchorStyles.Right,
                        BackColor = Color.Transparent,
                        Cursor = Cursors.Hand
                    };

                    lblTitle.Text = "نظام إدارة ومزامنة أجهزة البصمة المتقدم من شركة إبداع سوفت ";
                    lblTitle.Location = new Point(pnlHeader.Width - 85 - lblTitle.Width - 15, 28);
                    lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;

                    ToolTip tt = new ToolTip();
                    tt.SetToolTip(picLogo, "شركة إبداع سوفت للأنظمة \nEBDA3 SOFT");

                    pnlHeader.Controls.Add(picLogo);
                    picLogo.BringToFront();
                }

                lblFooter.Text = "شركة إبداع سوفت للأنظمة •  إعداد وتطوير: م. أسامة السماوي";
            }
            catch { }
        }

        private Timer _licenseGuardTimer;

        private void InitLicenseGuardTimer()
        {
            _licenseGuardTimer = new Timer();
            _licenseGuardTimer.Interval = 10 * 60 * 1000; // كل 10 دقائق
            _licenseGuardTimer.Tick += (s, e) =>
            {
                var validation = DF_Manager.Helpers.LicenseManager.ValidateCurrentInstallation();
                if (!validation.IsValid)
                {
                    _licenseGuardTimer.Stop();
                    MessageBox.Show(this, "تنبيه أمني للنظام:\n" + validation.Message + "\n\nسيتم إغلاق النظام الآن.", "حماية الترخيص", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                }
                else
                {
                    UpdateLicenseStatusUI();
                }
            };
            _licenseGuardTimer.Start();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            UpdateConnectionStatusUI();
            UpdateLicenseStatusUI();
        }

        public void UpdateLicenseStatusUI()
        {
            var lic = DF_Manager.Helpers.LicenseManager.CurrentLicense;
            if (lic != null)
            {
                if (lic.IsPerpetual)
                {
                    lblLicenseStatus.Text = string.IsNullOrEmpty(lic.CustomerName)
                        ? "🛡️ نسخة مرخصة دائماً مدى الحياة"
                        : $"🛡️ نسخة مرخصة دائماً: {lic.CustomerName}";
                    lblLicenseStatus.ForeColor = Color.FromArgb(52, 211, 153);
                }
                else
                {
                    lblLicenseStatus.Text = $"⏳ نسخة تجريبية: متبقي {lic.RemainingText} (اضغط للتفعيل)";
                    lblLicenseStatus.ForeColor = Color.FromArgb(251, 191, 36);
                }
            }
            else
            {
                lblLicenseStatus.Text = "⚠️ النظام غير مرخص (اضغط للتفعيل)";
                lblLicenseStatus.ForeColor = Color.FromArgb(248, 113, 113);
            }
        }

        #region الاتصال السريع وإعدادات النظام

        private void btnGeneralSettings_Click(object sender, EventArgs e)
        {
            using (frmSettings frm = new frmSettings())
            {
                frm.ShowDialog(this);
                UpdateConnectionStatusUI();
            }
        }

        private void btnQuickConnect_Click(object sender, EventArgs e)
        {
            string ip = ConfigHelper.GetIP();
            string portStr = ConfigHelper.GetPort();

            if (string.IsNullOrEmpty(ip))
            {
                MessageBox.Show("لا يوجد عنوان IP محفوظ مسبقاً في الإعدادات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnGeneralSettings_Click(null, null);
                return;
            }

            int port = ConfigHelper.GetPortInt();

            Cursor.Current = Cursors.WaitCursor;
            string error;
            bool connected = ZkDeviceHelper.Connect(ip, port, out error);
            Cursor.Current = Cursors.Default;

            if (connected)
            {
                try { ZkDeviceHelper.zk.Beep(1); } catch { }
                MessageBox.Show($"تم الاتصال بنجاح بجهاز البصمة:\n{ip}:{port}", "نجاح الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"فشل الاتصال بالجهاز ({ip}:{port})\n{error}", "فشل الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateConnectionStatusUI();
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            ZkDeviceHelper.Disconnect();
            UpdateConnectionStatusUI();
            MessageBox.Show("تم قطع الاتصال بجهاز البصمة بنجاح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void UpdateConnectionStatusUI()
        {
            if (ZkDeviceHelper.IsConnected)
            {
                lblConnectionStatus.Text = $"🟢 متصل: {ConfigHelper.GetIP()}:{ConfigHelper.GetPort()}";
                lblConnectionStatus.ForeColor = Color.FromArgb(52, 211, 153);
                pnlStatusContainer.BackColor = Color.FromArgb(6, 78, 59);
                btnDisconnect.Visible = true;
                btnQuickConnect.Visible = false;
            }
            else
            {
                lblConnectionStatus.Text = $"🔴 غير متصل ({ConfigHelper.GetIP()})";
                lblConnectionStatus.ForeColor = Color.FromArgb(248, 113, 113);
                pnlStatusContainer.BackColor = Color.FromArgb(69, 10, 10);
                btnDisconnect.Visible = false;
                btnQuickConnect.Visible = true;
            }
        }

        #endregion

        #region التنقل بين الشاشات الرئيسية

        private void btnConsolidation_Click(object sender, EventArgs e)
        {
            using (frmConsolidation frm = new frmConsolidation())
            {
                frm.ShowDialog(this);
            }
            UpdateConnectionStatusUI();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            using (frmUserManagement frm = new frmUserManagement())
            {
                frm.ShowDialog(this);
            }
            UpdateConnectionStatusUI();
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            using (frmAttendanceReports frm = new frmAttendanceReports())
            {
                frm.ShowDialog(this);
            }
            UpdateConnectionStatusUI();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            ZkDeviceHelper.Disconnect();
        }

        #endregion
    }
}
