using System;
using System.Drawing;
using System.Windows.Forms;

namespace DF_Manager
{
    /// <summary>
    /// نافذة انتظار انتهاء تسجيل البصمة على حساس الجهاز
    /// تُغلق تلقائياً عند نجاح التسجيل أو عند انتهاء المهلة
    /// </summary>
    public sealed class FingerprintWaitForm : Form
    {
        private readonly Label _lblStatus;
        private readonly ProgressBar _progressBar;
        private readonly Timer _timer;
        private int _remainingSeconds;
        private bool _allowClose;

        /// <summary>نتيجة التسجيل: true عند نجاح العملية</summary>
        public bool EnrollSucceeded { get; private set; }

        /// <summary>رسالة توضيحية للنتيجة</summary>
        public string ResultMessage { get; private set; } = string.Empty;

        public FingerprintWaitForm(string enrollNumber, string fingerName, int timeoutSeconds = 60)
        {
            _remainingSeconds = Math.Max(10, timeoutSeconds);

            Text = "بانتظار تسجيل البصمة";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ControlBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Tahoma", 9.5F);
            ClientSize = new Size(470, 190);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(6, 78, 59)
            };

            var lblTitle = new Label
            {
                Text = "ضع إصبعك على حساس جهاز البصمة",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Tahoma", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblTitle);

            var lblInfo = new Label
            {
                Location = new Point(18, 54),
                Size = new Size(434, 24),
                Text = $"الموظف: [{enrollNumber}] - الإصبع: {fingerName}",
                ForeColor = Color.FromArgb(2, 132, 199),
                Font = new Font("Tahoma", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _lblStatus = new Label
            {
                Location = new Point(18, 82),
                Size = new Size(434, 40),
                Text = "يرجى وضع الإصبع 3 مرات متتالية لإكمال التسجيل...",
                ForeColor = Color.FromArgb(30, 41, 59),
                TextAlign = ContentAlignment.MiddleCenter
            };

            _progressBar = new ProgressBar
            {
                Location = new Point(18, 130),
                Size = new Size(434, 18),
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 30
            };

            var lblTimer = new Label
            {
                Name = "lblTimer",
                Location = new Point(18, 154),
                Size = new Size(434, 22),
                ForeColor = Color.FromArgb(100, 116, 139),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(pnlHeader);
            Controls.Add(lblInfo);
            Controls.Add(_lblStatus);
            Controls.Add(_progressBar);
            Controls.Add(lblTimer);

            _timer = new Timer { Interval = 1000 };
            _timer.Tick += (s, e) =>
            {
                _remainingSeconds--;
                if (lblTimer != null)
                    lblTimer.Text = $"الوقت المتبقي: {_remainingSeconds} ثانية";
                if (_remainingSeconds <= 0)
                {
                    _timer.Stop();
                    EnrollSucceeded = false;
                    ResultMessage = "انتهت مهلة الانتظار دون إكمال تسجيل البصمة على الجهاز.";
                    Finish();
                }
            };

            FormClosing += (s, e) =>
            {
                if (!_allowClose) e.Cancel = true;
            };

            Shown += (s, e) =>
            {
                lblTimer.Text = $"الوقت المتبقي: {_remainingSeconds} ثانية";
                _timer.Start();
            };
        }

        /// <summary>
        /// تُستدعى من حدث SDK عند وصول نتيجة تسجيل البصمة
        /// </summary>
        public void ReportEnrollResult(int actionResult, int templateLength)
        {
            if (_allowClose) return;

            // ActionResult = 0 يعني نجاح التسجيل في مكتبة ZK
            if (actionResult == 0 && templateLength > 0)
            {
                _timer.Stop();
                EnrollSucceeded = true;
                ResultMessage = "تم تسجيل البصمة على الجهاز بنجاح.";
                Finish();
            }
            else if (actionResult == 0)
            {
                // بعض الأجهزة ترسل 0 مع طول صفر كمرحلة وسيطة، ننتظر ولا نغلق
                _lblStatus.Text = "تم استلام البصمة، جاري إكمال الحفظ...";
            }
            else
            {
                _lblStatus.Text = "تعذر إكمال التسجيل، أعد وضع الإصبع على الحساس...";
            }
        }

        private void Finish()
        {
            _allowClose = true;
            try
            {
                DialogResult = EnrollSucceeded ? DialogResult.OK : DialogResult.Cancel;
                Close();
            }
            catch { }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { _timer.Stop(); _timer.Dispose(); } catch { }
            base.OnFormClosed(e);
        }
    }
}
