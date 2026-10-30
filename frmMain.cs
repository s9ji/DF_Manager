using System;
using System.Drawing;
using System.Windows.Forms;

namespace DF_Manager
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            UpdateConnectionStatusUI();
        }

        // فتح شاشة الإعدادات العامة المنبثقة
        private void btnGeneralSettings_Click(object sender, EventArgs e)
        {
            using (frmSettings frm = new frmSettings())
            {
                frm.ShowDialog(this);
                UpdateConnectionStatusUI(); // تحديث شريط الحالة فور الإغلاق
            }
        }

        // الاتصال السريع المباشر بالـ IP المحفوظ
        private void btnQuickConnect_Click(object sender, EventArgs e)
        {
            string ip = ConfigHelper.GetIP();
            string portStr = ConfigHelper.GetPort();

            if (string.IsNullOrEmpty(ip))
            {
                MessageBox.Show("لا يوجد IP محفوظ مسبقاً في الإعدادات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnGeneralSettings_Click(null, null);
                return;
            }

            int port = int.Parse(portStr);

            Cursor.Current = Cursors.WaitCursor;
            string error;
            bool connected = ZkDeviceHelper.Connect(ip, port, out error);
            Cursor.Current = Cursors.Default;

            if (connected)
            {
                MessageBox.Show($"تم الاتصال بنجاح بجهاز البصمة: {ip}", "نجاح الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"فشل الاتصال بالجهاز ({ip}:{port})\n{error}", "فشل الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateConnectionStatusUI();
        }

        // زر قطع الاتصال
        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            ZkDeviceHelper.Disconnect();
            UpdateConnectionStatusUI();
            MessageBox.Show("تم قطع الاتصال بجهاز البصمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // تحديث النصوص والأزرار حسب حالة الاتصال
        public void UpdateConnectionStatusUI()
        {
            if (ZkDeviceHelper.IsConnected)
            {
                lblConnectionStatus.Text = $"الحالة: متصل بجهاز البصمة ({ConfigHelper.GetIP()})";
                lblConnectionStatus.ForeColor = Color.FromArgb(46, 204, 113);
                btnDisconnect.Visible = true;
                btnQuickConnect.Visible = false;
            }
            else
            {
                lblConnectionStatus.Text = "الحالة: غير متصل بجهاز البصمة";
                lblConnectionStatus.ForeColor = Color.FromArgb(231, 76, 60);
                btnDisconnect.Visible = false;
                btnQuickConnect.Visible = true;
            }
        }

        // أزرار العمليات الكبرى
        private void btnConsolidation_Click(object sender, EventArgs e)
        {
           frmConsolidation frmConsolidation = new frmConsolidation();
            frmConsolidation.ShowDialog();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            frmUserManagement frm = new frmUserManagement();
            frm.ShowDialog();
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            frmAttendanceReports frm = new frmAttendanceReports();
            frm.ShowDialog();
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            ZkDeviceHelper.Disconnect();
        }
    }
}