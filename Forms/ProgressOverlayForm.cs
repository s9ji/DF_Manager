using System;
using System.Drawing;
using System.Windows.Forms;

namespace DF_Manager
{
    /// <summary>
    /// نافذة تقدّم شفافة تمنع التفاعل مع الشاشة الأصلية أثناء العمليات الطويلة
    /// (بديل آمن عن استدعاء Application.DoEvents داخل حلقات SDK)
    /// </summary>
    public sealed class ProgressOverlayForm : Form
    {
        private readonly Label _lblTitle;
        private readonly Label _lblStatus;
        private readonly ProgressBar _progressBar;
        private bool _allowClose;

        public ProgressOverlayForm(string title, Form owner = null)
        {
            Text = "جاري التنفيذ...";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.Manual;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ControlBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Tahoma", 9.5F);
            ClientSize = new Size(440, 150);

            // توسيط دقيق في منتصف الشاشة المالكة أو في منتصف شاشة العرض الأساسية
            CenterToOwnerOrScreen(owner);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.FromArgb(24, 32, 47)
            };

            _lblTitle = new Label
            {
                Text = string.IsNullOrWhiteSpace(title) ? "جاري التنفيذ..." : title,
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Tahoma", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };
            pnlHeader.Controls.Add(_lblTitle);

            _lblStatus = new Label
            {
                Location = new Point(18, 55),
                Size = new Size(404, 38),
                Text = "يرجى الانتظار...",
                ForeColor = Color.FromArgb(30, 41, 59),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _progressBar = new ProgressBar
            {
                Location = new Point(18, 100),
                Size = new Size(404, 20),
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 30
            };

            Controls.Add(pnlHeader);
            Controls.Add(_lblStatus);
            Controls.Add(_progressBar);

            FormClosing += (s, e) =>
            {
                if (!_allowClose) e.Cancel = true;
            };
        }

        /// <summary>
        /// حساب الإحداثيات وتوسيط النافذة تماماً في منتصف شاشة النموذج المالك
        /// </summary>
        public void CenterToOwnerOrScreen(Form owner)
        {
            try
            {
                if (owner != null && owner.IsHandleCreated && owner.Visible && owner.WindowState != FormWindowState.Minimized)
                {
                    int x = owner.Left + (owner.Width - this.Width) / 2;
                    int y = owner.Top + (owner.Height - this.Height) / 2;
                    this.Location = new Point(Math.Max(0, x), Math.Max(0, y));
                }
                else
                {
                    var screen = Screen.PrimaryScreen.WorkingArea;
                    int x = screen.Left + (screen.Width - this.Width) / 2;
                    int y = screen.Top + (screen.Height - this.Height) / 2;
                    this.Location = new Point(x, y);
                }
            }
            catch
            {
                this.StartPosition = FormStartPosition.CenterScreen;
            }
        }

        public void SetIndeterminate(string status)
        {
            if (IsDisposed) return;
            _progressBar.Style = ProgressBarStyle.Marquee;
            if (status != null) _lblStatus.Text = status;
            Pump();
        }

        /// <summary>
        /// تحديث نص الحالة فقط دون تغيير نمط شريط التقدم
        /// (حتى لا يُفقد التقدم الفعلي أثناء العمليات المرقّمة)
        /// </summary>
        public void SetStatusText(string status)
        {
            if (IsDisposed) return;
            if (status != null) _lblStatus.Text = status;
            Pump();
        }

        public void SetProgress(int current, int total, string status)
        {
            if (IsDisposed) return;

            int maximum = Math.Max(1, total);
            if (_progressBar.Style != ProgressBarStyle.Continuous)
                _progressBar.Style = ProgressBarStyle.Continuous;

            _progressBar.Maximum = maximum;
            _progressBar.Value = Math.Min(Math.Max(0, current), maximum);

            if (status != null) _lblStatus.Text = status;
            Pump();
        }

        public void CloseOverlay()
        {
            _allowClose = true;
            try { Close(); } catch { }
        }

        /// <summary>
        /// معالجة رسائل الواجهة أثناء العملية. آمنة لأن الشاشة المالكة معطّلة
        /// ولا يمكن إغلاق هذه النافذة إلا عبر CloseOverlay.
        /// </summary>
        private void Pump()
        {
            if (!Visible || IsDisposed) return;
            try { Application.DoEvents(); } catch { }
        }
    }
}
