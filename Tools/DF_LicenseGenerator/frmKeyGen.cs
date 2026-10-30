using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace DF_LicenseGenerator
{
    public partial class frmKeyGen : Form
    {
        // المفتاح الخاص السري لتوقيع التراخيص (المطور فقط)
        private const string RSA_PRIVATE_KEY =
            "<RSAKeyValue><Modulus>rDvNRX3+okp4yWNCIwDZIYzhRZO3TpQoZazrQXoZzCcPd8kCg9WLlCkuvL8vS9630+OFjmHkYIulweDtE867+qjedVsltGpdWDhMk/L70BUF+hSRouMw7DYo2cFia5DuZXzJHV2r796r1GHwi9tntzHoRTPkah8G4HET5S+wp5Dpa+9Gn9LH+bP0PatcNt1i7CBSYpWzEEINeaEbTQ1FvN9Ch5s3e0Dmw1VM9wBxow28Lj6a5wYgZVprYOtD/EeIGc8lreJF9PLJog8PRz2vwEm/z1j/NOKLWk5BTHpH155QditITRZWJYx4gFvF5ESC9tCEQUqzy4G9A6WhXBIxLQ==</Modulus><Exponent>AQAB</Exponent><P>z0JtJqiB09KJ7hGa6xsRHNKqJpkQy1DP+TPOFdk8RrZK3tJ51YSX2dfM+8jCbeqwzrw+qelCJI9F5ouL/gmH9cjhRQEE/f0xNY70vBw8kaNQfUt0h2WprK5ec2Q69SBdW6hPNFFUXDbOMsO6OhTKbvReZ7joFA8VvqVZBaOh6u8=</P><Q>1Ly5ZazkMC+zht2P9/ngWSqNnTjeiQ6XXex9hUKJKSaM9MTs3cS0qoQVvlZHDQP0wJkKSHPLnQJ4X5Rl+HJ4a36t3fpqaIX0VqxSxlAFTVdDRy1q4l5ZcxUXrK7NDQvAvYAK5870I+RTtvQP2xY8ULpNIRkOtwonfbLXKSeMFaM=</Q><DP>EBP7G7Cewavnf0xmVC65WR8OjAf7wYn3WEGojxFXF7U0gayaPvIWRZP0FuQwEQ7PwHnh8pRhySxEI+pXZdGfdnWq5At8M6fclWcNnTojiLi+mbmsxIQicX7lXNY9rJ5iH6Yi3tAgVzb5L/73B2JtgcX7PNifSE8TRMLW8RUMjok=</DP><DQ>ddQt79Xp8ZKKIhnX4uZgz6JVG47jGxCc4CXbhBLNO6Chk/T6qP6JfqR4Eptg8SGOz5o0atrQHR/AIlhkfk6QyiE5FejcRRZkthjuI+8wcJzzo5nRSJ4vdyFoonmTEzW+RHeGEsy6xqJxh7T4j0VqlOALVli1oMYcB3Al4iKIYXc=</DQ><InverseQ>OMCMEF9jkCx5OUT8mlDIZB+PLmWohHWbzSiqsH7Lg9y2Hj7ciW8yNUh8/5OagbUls2a2oqMwJ8V+GhMGbCaEao5L89zcUdwAxlzVlaG9q95jLM8E7N8sECW28tmjhN7fsAm2rTR6OvF8B16rOExdhLhAflNX3gQnctGu3z4I8iI=</InverseQ><D>FTlZVlLsaftbXxXINKAKIcRGjlhhomFHiSAB7ZOqUioOEejHUo+iH6PjiobUwTi01nuXHbCaf/s1derNzD8RkxX0M+oDf3QMBK8LYL/0n/O3RNX8DGKKyNDzv8HA6xh1CDSUY/YDFhAOhKF9Dv7+jOitgrmeUCV6p3XHydpSnpNdLsadjkZQ79G+ZmIWi0OTcu1dhB28VXbeOav7nBcKGA1Scm9GSxGefrjzt4FLbXfY7vN2zWm55cG8JYGTN1eNRSN2MZ9OQavVATFd/i5Bz9tZGZLqA3rEu1Xu4jFevH+UURaRpwPGeIohBj5N1MXzppRIF7PzXORsJrTWZVx5UQ==</D></RSAKeyValue>";

        public frmKeyGen()
        {
            InitializeComponent();
        }

        private void frmKeyGen_Load(object sender, EventArgs e)
        {
            txtCustomerName.Text = "شركة تجريبية";

            // 1. تعيين أيقونة النافذة الرسمية
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
                this.Icon = CreateShieldIcon();
            }

            // 2. تعيين أيقونة الترويسة الفخمة (درع الحماية والتراخيص)
            picHeaderIcon.Image = CreateShieldBitmap(48);

            // 3. تعيين أيقونات الأزرار بدون تداخل
            SetupButton(btnGenerate, CreateIcon(20, g =>
            {
                // رمز المفتاح الذهبي والتوقيع
                using (Pen pen = new Pen(Color.FromArgb(254, 240, 138), 2.2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawEllipse(pen, 2, 2, 8, 8);
                    g.DrawLine(pen, 10, 6, 17, 13);
                    g.DrawLine(pen, 14, 10, 16, 8);
                    g.DrawLine(pen, 16, 12, 18, 10);
                }
            }));

            SetupButton(btnCopyKey, CreateIcon(20, g =>
            {
                // رمز النسخ / الحافظة
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawRectangle(pen, 2, 5, 11, 12);
                    g.DrawLine(pen, 6, 2, 16, 2);
                    g.DrawLine(pen, 16, 2, 16, 13);
                }
            }));

            SetupButton(btnSaveFile, CreateIcon(20, g =>
            {
                // رمز الحفظ / القرص
                using (Pen pen = new Pen(Color.White, 2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawRectangle(pen, 2, 2, 15, 15);
                    g.DrawLine(pen, 6, 2, 6, 7);
                    g.DrawLine(pen, 12, 2, 12, 7);
                    g.DrawLine(pen, 6, 7, 12, 7);
                }
            }));
        }

        private void SetupButton(Button btn, Bitmap img)
        {
            if (btn == null) return;
            btn.Image = img;
            btn.ImageAlign = ContentAlignment.MiddleRight;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;
        }

        private Bitmap CreateIcon(int size, Action<Graphics> drawAction)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);
                drawAction(g);
            }
            return bmp;
        }

        private Bitmap CreateShieldBitmap(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);

                float s = size / 48f;

                // درع ملكي متدرج
                using (GraphicsPath shield = new GraphicsPath())
                {
                    shield.AddBezier(24 * s, 3 * s, 42 * s, 5 * s, 45 * s, 18 * s, 45 * s, 26 * s);
                    shield.AddBezier(45 * s, 26 * s, 45 * s, 39 * s, 32 * s, 44 * s, 24 * s, 46 * s);
                    shield.AddBezier(24 * s, 46 * s, 16 * s, 44 * s, 3 * s, 39 * s, 3 * s, 26 * s);
                    shield.AddBezier(3 * s, 26 * s, 3 * s, 18 * s, 6 * s, 5 * s, 24 * s, 3 * s);
                    shield.CloseFigure();

                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        new PointF(0, 0), new PointF(size, size),
                        Color.FromArgb(30, 58, 138), Color.FromArgb(15, 23, 42)))
                    {
                        g.FillPath(brush, shield);
                    }

                    using (Pen p = new Pen(Color.FromArgb(234, 179, 8), 2.2f * s))
                    {
                        g.DrawPath(p, shield);
                    }
                }

                // مفتاح ذهبي
                using (Pen gold = new Pen(Color.FromArgb(250, 204, 21), 2.2f * s))
                {
                    gold.StartCap = LineCap.Round;
                    gold.EndCap = LineCap.Round;
                    g.DrawEllipse(gold, 13 * s, 13 * s, 10 * s, 10 * s);
                    g.DrawLine(gold, 21 * s, 21 * s, 33 * s, 33 * s);
                    g.DrawLine(gold, 28 * s, 28 * s, 31 * s, 25 * s);
                    g.DrawLine(gold, 31 * s, 31 * s, 34 * s, 28 * s);
                }
            }
            return bmp;
        }

        private Icon CreateShieldIcon()
        {
            using (Bitmap bmp = CreateShieldBitmap(32))
            {
                IntPtr hIcon = bmp.GetHicon();
                Icon ico = (Icon)Icon.FromHandle(hIcon).Clone();
                return ico;
            }
        }

        private void rdoTrial_CheckedChanged(object sender, EventArgs e)
        {
            nudDays.Enabled = rdoTrial.Checked;
        }

        private void rdoPerpetual_CheckedChanged(object sender, EventArgs e)
        {
            nudDays.Enabled = !rdoPerpetual.Checked;
        }

        public string GenerateKey(string machineId, string customer, bool isPerpetual, int days)
        {
            if (string.IsNullOrWhiteSpace(machineId)) throw new ArgumentException("Machine ID is required.");
            if (string.IsNullOrWhiteSpace(customer)) customer = "عميل معتمد";
            string licType = isPerpetual ? "Perpetual" : "Trial";
            DateTime issueDate = DateTime.Now;
            DateTime? expiryDate = isPerpetual ? (DateTime?)null : DateTime.Now.AddDays(days);

            string expStr = expiryDate.HasValue ? expiryDate.Value.ToString("yyyy-MM-dd") : "PERPETUAL";
            string payload = $"{machineId.Trim()}|{customer.Trim()}|{licType}|{issueDate:yyyy-MM-dd}|{expStr}";

            string signature = SignPayload(payload);
            string combined = $"{payload}#{signature}";
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(combined));
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string machineId = txtMachineId.Text.Trim();
            if (string.IsNullOrEmpty(machineId))
            {
                MessageBox.Show("يرجى إدخال أو لصق كود جهاز العميل (Machine ID).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMachineId.Focus();
                return;
            }

            string customer = string.IsNullOrWhiteSpace(txtCustomerName.Text) ? "عميل معتمد" : txtCustomerName.Text.Trim();
            bool isPerpetual = rdoPerpetual.Checked;
            int days = (int)nudDays.Value;

            try
            {
                string encryptedKey = GenerateKey(machineId, customer, isPerpetual, days);
                txtGeneratedKey.Text = encryptedKey;

                // نسخ الكود تلقائياً للحافظة لتسهيل اللصق المباشر
                Clipboard.SetText(encryptedKey);
                MessageBox.Show($"تم توليد وتوقيع الترخيص بنجاح وتم نسخه للحافظة تلقائياً!\n\nنوع الترخيص: {(isPerpetual ? "دائم مدى الحياة" : $"تجريبي لمدة {days} يوماً")}\nالعميل: {customer}",
                    "نجاح التوليد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء التوقيع الرقمي:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string SignPayload(string payload)
        {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.FromXmlString(RSA_PRIVATE_KEY);
                byte[] dataBytes = Encoding.UTF8.GetBytes(payload);
                byte[] signatureBytes = rsa.SignData(dataBytes, CryptoConfig.MapNameToOID("SHA256"));
                return Convert.ToBase64String(signatureBytes);
            }
        }

        private void btnCopyKey_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGeneratedKey.Text))
            {
                Clipboard.SetText(txtGeneratedKey.Text);
                MessageBox.Show("تم نسخ كود الترخيص إلى الحافظة بنجاح.", "تم النسخ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtGeneratedKey.Text))
            {
                MessageBox.Show("يرجى توليد كود الترخيص أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "ملف ترخيص النظام (*.lic)|*.lic";
                sfd.FileName = "license.lic";
                sfd.Title = "حفظ ملف ترخيص العميل";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(sfd.FileName, txtGeneratedKey.Text.Trim(), Encoding.UTF8);
                        MessageBox.Show("تم حفظ ملف الترخيص (license.lic) بنجاح!", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("حدث خطأ أثناء حفظ الملف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
