using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DF_Manager.Helpers;

namespace DF_Manager.Forms
{
    /// <summary>
    /// نافذة تفعيل وترخيص النظام بربط عتاد الجهاز
    /// </summary>
    public partial class frmActivation : Form
    {
        public bool IsActivatedSuccessfully { get; private set; } = false;

        public frmActivation()
        {
            InitializeComponent();
        }

        private void frmActivation_Load(object sender, EventArgs e)
        {
            this.Icon = IconHelper.GetMainAppIcon();

            // تعيين أيقونات الأزرار العصرية وضبط المحاذاة لمنع أي تداخل نهائياً
            SetupButton(btnCopyMachineId, IconHelper.GetSelectAllIcon());
            SetupButton(btnBrowseFile, IconHelper.GetImportDatIcon());
            SetupButton(btnActivate, IconHelper.GetConnectIcon());
            SetupButton(btnExit, IconHelper.GetExitIcon());

            // عرض كود الجهاز الفريد
            string machineId = HardwareHelper.GetMachineId();
            txtMachineId.Text = machineId;

            // فحص حالة الترخيص الحالية لإيضاح سبب فتح الشاشة
            var check = LicenseManager.ValidateCurrentInstallation();
            if (!check.IsValid)
            {
                lblStatus.Text = check.Message;
                lblStatus.ForeColor = Color.FromArgb(220, 38, 38); // Red
            }

            // عرض شعار شركة إبداع سوفت في الترويسة
            try
            {
                var logo = IconHelper.GetCompanyLogo();
                if (logo != null && pnlHeader != null)
                {
                    PictureBox pic = new PictureBox
                    {
                        Image = logo,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Size = new Size(54, 54),
                        Location = new Point(pnlHeader.Width - 75, 15),
                        Anchor = AnchorStyles.Top | AnchorStyles.Right,
                        BackColor = Color.Transparent
                    };
                    pnlHeader.Controls.Add(pic);
                    pic.BringToFront();
                }
            }
            catch { }
        }

        private void SetupButton(Button btn, Bitmap img)
        {
            if (btn == null) return;
            btn.Image = img;
            btn.ImageAlign = ContentAlignment.MiddleRight;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;
        }

        private void btnCopyMachineId_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtMachineId.Text))
                {
                    Clipboard.SetText(txtMachineId.Text);
                    btnCopyMachineId.Text = "تم نسخ الكود!";
                    btnCopyMachineId.BackColor = Color.FromArgb(16, 185, 129); // Green

                    Timer resetTimer = new Timer { Interval = 2500 };
                    resetTimer.Tick += (s, args) =>
                    {
                        btnCopyMachineId.Text = "نسخ كود الجهاز";
                        btnCopyMachineId.BackColor = Color.FromArgb(37, 99, 235); // Blue
                        resetTimer.Stop();
                        resetTimer.Dispose();
                    };
                    resetTimer.Start();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء نسخ الكود للحافظة: " + ex.Message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "ملفات تراخيص النظام (*.lic;*.key;*.dat)|*.lic;*.key;*.dat|كافة الملفات (*.*)|*.*";
                ofd.Title = "اختر ملف الترخيص المستلم من المطور";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string content = File.ReadAllText(ofd.FileName);
                        txtLicenseKey.Text = content.Trim();
                        btnActivate_Click(sender, e);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("تعذر قراءة ملف الترخيص:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            string key = txtLicenseKey.Text.Trim();
            if (string.IsNullOrEmpty(key))
            {
                lblStatus.Text = "يرجى لصق كود التفعيل أولاً أو اختيار ملف الترخيص.";
                lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
                txtLicenseKey.Focus();
                return;
            }

            string resultMessage;
            bool success = LicenseManager.ApplyAndSaveLicense(key, out resultMessage);

            if (success)
            {
                IsActivatedSuccessfully = true;
                lblStatus.Text = resultMessage;
                lblStatus.ForeColor = Color.FromArgb(16, 185, 129); // Green

                MessageBox.Show("تهانينا! " + resultMessage + "\n\nسيتم تشغيل النظام الآن.",
                    "نجاح تفعيل النظام", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                lblStatus.Text = resultMessage;
                lblStatus.ForeColor = Color.FromArgb(220, 38, 38); // Red
                MessageBox.Show("فشل التفعيل:\n\n" + resultMessage, "خطأ في كود الترخيص", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
