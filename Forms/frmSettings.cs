using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DF_Manager.Services;

namespace DF_Manager
{
    /// <summary>
    /// شاشة ضبط إعدادات الاتصال بجهاز البصمة وقاعدة بيانات SQL Server ومزامنة الوقت واللغة
    /// </summary>
    public partial class frmSettings : Form
    {
        private readonly DeviceSettingsService _settingsService = new DeviceSettingsService();

        public frmSettings()
        {
            InitializeComponent();
        }

        private void frmSettings_Load(object sender, EventArgs e)
        {
            // 1. تحميل إعدادات جهاز البصمة من ConfigHelper
            txtIP.Text = ConfigHelper.GetIP();
            txtPort.Text = ConfigHelper.GetPort();
            txtCommKey.Text = ConfigHelper.GetCommKey();

            // 2. تحميل إعدادات قاعدة بيانات SQL من ConfigHelper
            txtServer.Text = ConfigHelper.GetServerInstance();
            txtDatabase.Text = ConfigHelper.GetDatabaseName();
            bool isWindowsAuth = ConfigHelper.GetUseWindowsAuth();
            rbWindowsAuth.Checked = isWindowsAuth;
            rbSQLAuth.Checked = !isWindowsAuth;
            txtDBUser.Text = ConfigHelper.GetDBUser();
            txtDBPassword.Text = ConfigHelper.GetDBPassword();

            UpdateDBFieldsState();

            // تعيين الأيقونات
            try
            {
                this.Icon = DF_Manager.Helpers.IconHelper.GetSettingsIcon();
                btnPing.Image = DF_Manager.Helpers.IconHelper.GetPingIcon();
                btnPing.ImageAlign = ContentAlignment.MiddleRight;
                btnPing.TextImageRelation = TextImageRelation.ImageBeforeText;

                btnGetDeviceIP.Image = DF_Manager.Helpers.IconHelper.GetRefreshIcon();
                btnGetDeviceIP.ImageAlign = ContentAlignment.MiddleRight;
                btnGetDeviceIP.TextImageRelation = TextImageRelation.ImageBeforeText;

                btnSaveAndConnect.Image = DF_Manager.Helpers.IconHelper.GetConnectIcon();
                btnSaveAndConnect.ImageAlign = ContentAlignment.MiddleRight;
                btnSaveAndConnect.TextImageRelation = TextImageRelation.ImageBeforeText;

                btnDisconnect.Image = DF_Manager.Helpers.IconHelper.GetDisconnectIcon();
                btnDisconnect.ImageAlign = ContentAlignment.MiddleRight;
                btnDisconnect.TextImageRelation = TextImageRelation.ImageBeforeText;

                btnFormatDevice.Image = DF_Manager.Helpers.IconHelper.GetDeleteIcon();
                btnFormatDevice.ImageAlign = ContentAlignment.MiddleRight;
                btnFormatDevice.TextImageRelation = TextImageRelation.ImageBeforeText;
            }
            catch { }
        }

        #region 1. فحص اتصال الشبكة (Ping) والاتصال بالجهاز

        private void btnPing_Click(object sender, EventArgs e)
        {
            string ip = txtIP.Text.Trim();
            if (string.IsNullOrEmpty(ip))
            {
                MessageBox.Show("يرجى إدخال عنوان IP أولاً لإجراء الفحص.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            string message;
            long ms;
            bool success = ZkDeviceHelper.PingDevice(ip, out message, out ms);
            Cursor.Current = Cursors.Default;

            if (success)
            {
                MessageBox.Show(message, "نجاح فحص Ping", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(message, "فشل فحص Ping", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// جلب واكتشاف عنوان IP لجهاز البصمة عبر الشبكة بدون أي اتصال مسبق
        /// </summary>
        private void btnGetDeviceIP_Click(object sender, EventArgs e)
        {
            PerformDeviceDiscovery();
        }

        private void PerformDeviceDiscovery(string customSubnet = null)
        {
            Cursor.Current = Cursors.WaitCursor;
            btnGetDeviceIP.Enabled = false;
            try
            {
                var devices = ZkDeviceHelper.DiscoverBiometricDevices(customSubnet);

                if (devices != null && devices.Count > 0)
                {
                    DiscoveredDeviceInfo selected = devices[0];
                    if (devices.Count > 1)
                    {
                        selected = ShowDeviceSelectionDialog(devices);
                        if (selected == null) return;
                    }

                    txtIP.Text = selected.IP;
                    txtPort.Text = selected.Port.ToString();
                    if (selected.CommKey > 0)
                    {
                        txtCommKey.Text = selected.CommKey.ToString();
                    }

                    string details = $"• عنوان IP المكتشف: {selected.IP}\n" +
                                     $"• المنفذ (Port): {selected.Port}\n";
                    if (!string.IsNullOrWhiteSpace(selected.DeviceName)) details += $"• موديل / اسم الجهاز: {selected.DeviceName}\n";
                    if (!string.IsNullOrWhiteSpace(selected.SerialNumber)) details += $"• الرقم التسلسلي: {selected.SerialNumber}\n";
                    if (!string.IsNullOrWhiteSpace(selected.MAC)) details += $"• عنوان MAC الفيزيائي: {selected.MAC}\n";
                    if (!string.IsNullOrWhiteSpace(selected.SubnetMask)) details += $"• قناع الشبكة (NetMask): {selected.SubnetMask}\n";
                    if (selected.CommKey > 0) details += $"• كلمة اتصال الجهاز (Comm Key): {selected.CommKey}\n";
                    else if (selected.IsPasswordProtected) details += "⚠️ تنبيه: الجهاز محمي بكلمة اتصال (Comm Key).\n";
                    if (!string.IsNullOrWhiteSpace(selected.Method)) details += $"• طريقة الاكتشاف: {selected.Method}\n";

                    MessageBox.Show($"✅ تم اكتشاف جهاز البصمة على الشبكة بنجاح وبدون اتصال مسبق:\n\n{details}\n" +
                                    "تم إدراج عنوان IP تلقائياً في خانة الإعدادات.\nيمكنك الآن الضغط على (حفظ الإعدادات والاتصال بالجهاز).",
                                    "اكتشاف جهاز البصمة بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // في حال لم يتم العثور على أي جهاز
                DialogResult customScanChoice = MessageBox.Show(
                    "لم يتم العثور على جهاز بصمة يستجيب حالياً على النطاقات الافتراضية المفحوصة.\n\n" +
                    "هل ترغب في فحص نطاق شبكة مخصص؟ (مثال: 192.168.1 أو 192.168.0 أو غيرها)",
                    "لم يتم العثور على جهاز البصمة",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (customScanChoice == DialogResult.Yes)
                {
                    string inputSubnet = PromptSubnetDialog();
                    if (!string.IsNullOrWhiteSpace(inputSubnet))
                    {
                        PerformDeviceDiscovery(inputSubnet);
                        return;
                    }
                }

                // إرشادات دقيقة لحالة الشاشة المعطلة
                MessageBox.Show(
                    "إرشادات للوصول إلى جهاز البصمة في حال كانت شاشته معطلة:\n\n" +
                    "1. تأكد من توصيل كابل الشبكة (Ethernet) بإحكام في الكمبيوتر والجهاز وتحقق من إضاءة لمبة الشبكة في الجهاز.\n" +
                    "2. إذا كان الجهاز موصولاً بالكمبيوتر مباشرةً بكابل:\n" +
                    "   - الأجهزة المصنعية تأتي عادةً بالآي بي الافتراضي (192.168.1.201).\n" +
                    "   - قم بتغيير IP كارت الشبكة في الكمبيوتر مؤقتاً إلى (192.168.1.100) ليصبح بنفس النطاق.\n" +
                    "3. إذا كان الجهاز موصولاً بالراوتر أو السويتش:\n" +
                    "   - يمكنك معرفة عنوانه من صفحة الراوتر (قائمة DHCP Clients) حيث يظهر باسم ZKTeco أو عنوان MAC يبدأ بـ 00:17:61.\n" +
                    "4. بمجرد تعديل كارت الشبكة أو ربطه بالراوتر، اضغط على هذا الزر مجدداً وسيكتشفه النظام فوراً.",
                    "إرشادات فحص جهاز البصمة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            finally
            {
                btnGetDeviceIP.Enabled = true;
                Cursor.Current = Cursors.Default;
            }
        }

        private DiscoveredDeviceInfo ShowDeviceSelectionDialog(List<DiscoveredDeviceInfo> devices)
        {
            using (Form selectForm = new Form())
            {
                selectForm.Text = "أجهزة البصمة المكتشفة على الشبكة";
                selectForm.Size = new Size(580, 360);
                selectForm.StartPosition = FormStartPosition.CenterParent;
                selectForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                selectForm.MaximizeBox = false;
                selectForm.MinimizeBox = false;
                selectForm.RightToLeft = RightToLeft.Yes;
                selectForm.RightToLeftLayout = true;
                selectForm.Font = new Font("Segoe UI", 9.5F);

                Label lblHeader = new Label
                {
                    Text = "تم العثور على أكثر من جهاز بصمة على الشبكة. يرجى اختيار الجهاز المطلوب:",
                    Dock = DockStyle.Top,
                    Height = 35,
                    Padding = new Padding(10, 8, 10, 0),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                };

                DataGridView dgv = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    MultiSelect = false,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    RowHeadersVisible = false,
                    BackgroundColor = Color.White
                };

                dgv.Columns.Add("colIP", "عنوان IP");
                dgv.Columns.Add("colName", "موديل الجهاز");
                dgv.Columns.Add("colSN", "الرقم التسلسلي");
                dgv.Columns.Add("colMAC", "عنوان MAC");

                foreach (var d in devices)
                {
                    dgv.Rows.Add(d.IP, d.DeviceName, d.SerialNumber, d.MAC);
                }

                Panel pnlButtons = new Panel { Dock = DockStyle.Bottom, Height = 50 };
                Button btnOk = new Button
                {
                    Text = "اختيار هذا الجهاز",
                    DialogResult = DialogResult.OK,
                    Width = 140,
                    Height = 34,
                    Location = new Point(300, 8),
                    BackColor = Color.FromArgb(41, 128, 185),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                Button btnCancel = new Button
                {
                    Text = "إلغاء",
                    DialogResult = DialogResult.Cancel,
                    Width = 90,
                    Height = 34,
                    Location = new Point(190, 8),
                    FlatStyle = FlatStyle.Flat
                };

                pnlButtons.Controls.Add(btnOk);
                pnlButtons.Controls.Add(btnCancel);

                selectForm.Controls.Add(dgv);
                selectForm.Controls.Add(lblHeader);
                selectForm.Controls.Add(pnlButtons);

                if (selectForm.ShowDialog(this) == DialogResult.OK && dgv.SelectedRows.Count > 0)
                {
                    int idx = dgv.SelectedRows[0].Index;
                    if (idx >= 0 && idx < devices.Count)
                    {
                        return devices[idx];
                    }
                }
                return null;
            }
        }

        private string PromptSubnetDialog()
        {
            using (Form prompt = new Form())
            {
                prompt.Text = "فحص نطاق شبكة مخصص";
                prompt.Size = new Size(420, 200);
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;
                prompt.RightToLeft = RightToLeft.Yes;
                prompt.RightToLeftLayout = true;
                prompt.Font = new Font("Segoe UI", 9.5F);

                Label lbl = new Label
                {
                    Text = "أدخل أول ثلاث خانات من نطاق الشبكة المطلوب مسحه (مثال: 192.168.1):",
                    Location = new Point(20, 20),
                    Size = new Size(360, 40)
                };

                TextBox txt = new TextBox
                {
                    Location = new Point(20, 65),
                    Size = new Size(360, 26),
                    Text = "192.168.1"
                };

                Button btnOk = new Button
                {
                    Text = "بدء الفحص",
                    DialogResult = DialogResult.OK,
                    Location = new Point(220, 110),
                    Size = new Size(110, 32),
                    BackColor = Color.FromArgb(41, 128, 185),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                Button btnCancel = new Button
                {
                    Text = "إلغاء",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(100, 110),
                    Size = new Size(100, 32),
                    FlatStyle = FlatStyle.Flat
                };

                prompt.Controls.Add(lbl);
                prompt.Controls.Add(txt);
                prompt.Controls.Add(btnOk);
                prompt.Controls.Add(btnCancel);
                prompt.AcceptButton = btnOk;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                {
                    return txt.Text.Trim();
                }
                return null;
            }
        }

        private void btnSaveAndConnect_Click(object sender, EventArgs e)
        {
            string ip = txtIP.Text.Trim();
            string portStr = txtPort.Text.Trim();
            string commKey = txtCommKey.Text.Trim();

            if (string.IsNullOrEmpty(ip) || string.IsNullOrEmpty(portStr))
            {
                MessageBox.Show("يرجى إدخال عنوان الـ IP ورقم المنفذ (Port) أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int port;
            if (!int.TryParse(portStr, out port))
            {
                MessageBox.Show("رقم المنفذ (Port) يجب أن يكون قيمة عددية صحيحة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(commKey)) commKey = "0";
            int commKeyValue;
            if (!int.TryParse(commKey, out commKeyValue) || commKeyValue < 0)
            {
                MessageBox.Show("كلمة اتصال الجهاز (Comm Key) يجب أن تكون رقماً صحيحاً (0 للأجهزة غير المحمية).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ConfigHelper.SaveDeviceSettings(ip, portStr, commKey);

            Cursor.Current = Cursors.WaitCursor;
            string errMessage;
            bool connected = ZkDeviceHelper.Connect(ip, port, out errMessage);
            Cursor.Current = Cursors.Default;

            if (connected)
            {
                txtCommKey.Text = ConfigHelper.GetCommKey();
                string successMsg = "تم حفظ الإعدادات والاتصال بجهاز البصمة بنجاح!";
                if (!string.IsNullOrWhiteSpace(errMessage) && errMessage.Contains("تلقائياً"))
                {
                    successMsg += $"\n\n{errMessage}";
                }
                MessageBox.Show(successMsg, "نجاح الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show($"فشل الاتصال بجهاز البصمة ({ip}:{port})\n\n{errMessage}",
                                "فشل الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (ZkDeviceHelper.IsConnected)
            {
                ZkDeviceHelper.Disconnect();
                MessageBox.Show("تم قطع الاتصال بجهاز البصمة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("الجهاز غير متصل حالياً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion

        #region 2. تغيير عنوان IP داخل جهاز البصمة

        private void btnApplyNewIP_Click(object sender, EventArgs e)
        {
            if (!ZkDeviceHelper.IsConnected)
            {
                MessageBox.Show("الجهاز غير متصل حالياً!\nلتعديل الـ IP داخل الجهاز، يجب الاتصال به أولاً بالـ IP القديم.",
                                "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newIP = txtNewIP.Text.Trim();
            if (string.IsNullOrEmpty(newIP))
            {
                MessageBox.Show("يرجى إدخال عنوان IP الجديد أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            System.Net.IPAddress parsedIP;
            if (!System.Net.IPAddress.TryParse(newIP, out parsedIP))
            {
                MessageBox.Show("تنسيق عنوان الـ IP الجديد غير صحيح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"هل أنت متأكد من رغبتك بتغيير عنوان IP جهاز البصمة إلى:\n{newIP}\n\nسيتم حفظ الـ IP في الجهاز وقطع الاتصال وإعادة ربطه بالـ IP الجديد.",
                "تأكيد تغيير الـ IP", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            Cursor.Current = Cursors.WaitCursor;
            string errMessage;
            bool isUpdated = ZkDeviceHelper.ChangeDeviceIP(newIP, out errMessage);

            if (isUpdated)
            {
                ConfigHelper.SaveDeviceSettings(newIP, txtPort.Text.Trim(), txtCommKey.Text.Trim());
                ZkDeviceHelper.Disconnect();

                txtIP.Text = newIP;
                txtNewIP.Clear();

                Cursor.Current = Cursors.Default;
                MessageBox.Show("تم تغيير عنوان IP في جهاز البصمة وحفظه في إعدادات النظام بنجاح!\nتم قطع الاتصال القديم، يمكنك الآن الضغط على (حفظ والاتصال) للارتباط بالـ IP الجديد.",
                                "تم التغيير بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                Cursor.Current = Cursors.Default;
                MessageBox.Show($"فشل تغيير الـ IP داخل جهاز البصمة:\n{errMessage}", "فشل العملية", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 3. التاريخ والوقت واللغة

        /// <summary>
        /// عنوان الجهاز المستهدف: الجهاز المتصل فعلياً إن وُجد، وإلا العنوان المكتوب في الحقل
        /// (يمنع تنفيذ عملية خطيرة على جهاز مختلف عن المتصل)
        /// </summary>
        private string GetTargetIP()
        {
            if (ZkDeviceHelper.IsConnected && !string.IsNullOrWhiteSpace(ZkDeviceHelper.ConnectedIP))
                return ZkDeviceHelper.ConnectedIP;

            return txtIP.Text.Trim();
        }

        private int GetTargetPort()
        {
            if (ZkDeviceHelper.IsConnected && ZkDeviceHelper.ConnectedPort > 0)
                return ZkDeviceHelper.ConnectedPort;

            return int.TryParse(txtPort.Text.Trim(), out int p) ? p : 4370;
        }

        private bool CheckDeviceConnection()
        {
            if (!ZkDeviceHelper.IsConnected)
            {
                MessageBox.Show("جهاز البصمة غير متصل حالياً!\nيرجى الاتصال بالجهاز من تبويب اتصال جهاز البصمة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnGetDeviceTime_Click(object sender, EventArgs e)
        {
            if (!CheckDeviceConnection()) return;

            DateTime devTime;
            string err;
            if (ZkDeviceHelper.GetDeviceTime(out devTime, out err))
            {
                lblDeviceTimeStatus.Text = $"وقت الجهاز الحالي: {devTime:yyyy-MM-dd   hh:mm:ss tt}";
                lblDeviceTimeStatus.ForeColor = Color.FromArgb(39, 174, 96);
            }
            else
            {
                MessageBox.Show(err, "خطأ في قراءة الوقت", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSyncPCTime_Click(object sender, EventArgs e)
        {
            if (!CheckDeviceConnection()) return;

            string err;
            if (ZkDeviceHelper.SyncWithComputerTime(out err))
            {
                MessageBox.Show("تمت مزامنة وقت جهاز البصمة مع وقت الكمبيوتر بنجاح!", "نجاح العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnGetDeviceTime_Click(null, null);
            }
            else
            {
                MessageBox.Show(err, "خطأ في ضبط الوقت", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetCustomTime_Click(object sender, EventArgs e)
        {
            if (!CheckDeviceConnection()) return;

            DateTime target = dtpCustomTime.Value;
            string err;
            if (ZkDeviceHelper.SetCustomTime(target, out err))
            {
                MessageBox.Show("تم إرسال الوقت والتاريخ المخصص للجهاز بنجاح!", "نجاح العملية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnGetDeviceTime_Click(null, null);
            }
            else
            {
                MessageBox.Show(err, "خطأ في إرسال الوقت المخصص", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGetLanguage_Click(object sender, EventArgs e)
        {
            string ip = GetTargetIP();
            int port = GetTargetPort();

            Cursor.Current = Cursors.WaitCursor;
            string langCode, err;
            bool ok = _settingsService.GetDeviceLanguage(ip, port, out langCode, out err);
            Cursor.Current = Cursors.Default;

            if (ok)
            {
                if (langCode == "66")
                {
                    cmbDeviceLanguage.SelectedIndex = 0; // اللغة العربية
                    MessageBox.Show("لغة جهاز البصمة الحالية هي: اللغة العربية.", "لغة جهاز البصمة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (langCode == "69")
                {
                    cmbDeviceLanguage.SelectedIndex = 1; // English
                    MessageBox.Show("لغة جهاز البصمة الحالية هي: اللغة الإنجليزية (English).", "لغة جهاز البصمة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("تمت قراءة إعدادات لغة جهاز البصمة بنجاح.", "لغة جهاز البصمة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("تعذر قراءة لغة جهاز البصمة:\n" + err, "خطأ في القراءة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApplyLanguage_Click(object sender, EventArgs e)
        {
            if (cmbDeviceLanguage.SelectedIndex < 0)
            {
                MessageBox.Show("يرجى اختيار اللغة المطلوبة من القائمة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ip = GetTargetIP();
            int port = GetTargetPort();

            string langCode = cmbDeviceLanguage.SelectedIndex == 0 ? "66" : "69";
            string langName = cmbDeviceLanguage.SelectedIndex == 0 ? "اللغة العربية" : "اللغة الإنجليزية (English)";

            DialogResult confirm = MessageBox.Show(
                $"هل أنت متأكد من رغبتك في تغيير لغة جهاز البصمة إلى ({langName})؟",
                "تأكيد تغيير لغة جهاز البصمة", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            Cursor.Current = Cursors.WaitCursor;
            string err;
            bool ok = _settingsService.SetDeviceLanguage(ip, port, langCode, out err);
            Cursor.Current = Cursors.Default;

            if (ok)
            {
                DialogResult rebootConfirm = MessageBox.Show(
                    $"تم حفظ اللغة الجديدة ({langName}) بنجاح.\n\nلتطبيق اللغة على شاشة جهاز البصمة والقوائم، يلزم إعادة تشغيل الجهاز.\n\nهل ترغب في إعادة تشغيل جهاز البصمة الآن؟",
                    "اكتمال ضبط اللغة", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (rebootConfirm == DialogResult.Yes)
                {
                    string rebootErr;
                    _settingsService.RestartDevice(ip, port, out rebootErr);
                }
            }
            else
            {
                MessageBox.Show("حدث خطأ أثناء تحديث لغة جهاز البصمة:\n" + err, "خطأ في العملية", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 4. فرمتة وتهيئة الجهاز بالكامل

        private void btnFormatDevice_Click(object sender, EventArgs e)
        {
            DialogResult firstConfirm = MessageBox.Show(
                "⚠️ تحذير شديد الخطورة:\n\n" +
                "أنت على وشك تهيئة (فرمتة) جهاز البصمة بالكامل!\n\n" +
                "سيترتب على هذا الإجراء حذف:\n" +
                "• كافة المستخدمين والأسماء والصلاحيات.\n" +
                "• جميع قوالب بصمات الأصابع المسجلة.\n" +
                "• كامل سجلات الحضور والانصراف التاريخية.\n" +
                "• كلمات المرور وأرقام كروت الـ RFID.\n\n" +
                "هل أنت متأكد من المتابعة؟",
                "تأكيد فرمتة جهاز البصمة", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);

            if (firstConfirm != DialogResult.Yes) return;

            DialogResult secondConfirm = MessageBox.Show(
                "🚨 تأكيد نهائي وأخير:\n\n" +
                $"الجهاز المستهدف: [{GetTargetIP()}]\n" +
                "لا يمكن التراجع عن هذه العملية أو استعادة البيانات بعد تنفيذها!\n\n" +
                "هل تريد تصفير وفرمتة الماكينة الآن؟",
                "تأكيد نهائي لا رجعة فيه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (secondConfirm != DialogResult.Yes) return;

            string ip = GetTargetIP();
            int port = GetTargetPort();

            Cursor.Current = Cursors.WaitCursor;
            string err;
            bool ok = _settingsService.FormatDevice(ip, port, out err);
            Cursor.Current = Cursors.Default;

            if (ok)
            {
                MessageBox.Show(
                    "تمت تهيئة وفرمتة جهاز البصمة بنجاح!\n\n" +
                    "• تم مسح كافة المستخدمين والبصمات.\n" +
                    "• تم تصفير سجلات الحركات التاريخية بالكامل.\n" +
                    "• أصبح الجهاز فارغاً تماماً كما كان عند ضبط المصنع.",
                    "نجاح التهيئة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("حدث خطأ أثناء فرمتة الجهاز:\n" + err, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 5. قاعدة بيانات SQL Server

        private void rbAuth_CheckedChanged(object sender, EventArgs e)
        {
            UpdateDBFieldsState();

            // تعيين الأيقونات
            try
            {
                this.Icon = DF_Manager.Helpers.IconHelper.GetSettingsIcon();
                btnPing.Image = DF_Manager.Helpers.IconHelper.GetPingIcon();
                btnPing.ImageAlign = ContentAlignment.MiddleRight;
                btnPing.TextImageRelation = TextImageRelation.ImageBeforeText;

                btnGetDeviceIP.Image = DF_Manager.Helpers.IconHelper.GetRefreshIcon();
                btnGetDeviceIP.ImageAlign = ContentAlignment.MiddleRight;
                btnGetDeviceIP.TextImageRelation = TextImageRelation.ImageBeforeText;

                btnSaveAndConnect.Image = DF_Manager.Helpers.IconHelper.GetConnectIcon();
                btnSaveAndConnect.ImageAlign = ContentAlignment.MiddleRight;
                btnSaveAndConnect.TextImageRelation = TextImageRelation.ImageBeforeText;

                btnDisconnect.Image = DF_Manager.Helpers.IconHelper.GetDisconnectIcon();
                btnDisconnect.ImageAlign = ContentAlignment.MiddleRight;
                btnDisconnect.TextImageRelation = TextImageRelation.ImageBeforeText;

                btnFormatDevice.Image = DF_Manager.Helpers.IconHelper.GetDeleteIcon();
                btnFormatDevice.ImageAlign = ContentAlignment.MiddleRight;
                btnFormatDevice.TextImageRelation = TextImageRelation.ImageBeforeText;
            }
            catch { }
        }

        private void UpdateDBFieldsState()
        {
            bool isSqlAuth = rbSQLAuth.Checked;
            txtDBUser.Enabled = isSqlAuth;
            txtDBPassword.Enabled = isSqlAuth;
        }

        private void btnTestDB_Click(object sender, EventArgs e)
        {
            string server = txtServer.Text.Trim();
            string db = txtDatabase.Text.Trim();

            if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(db))
            {
                MessageBox.Show("يرجى إدخال اسم السيرفر واسم قاعدة البيانات أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            string err;
            bool success = DbHelper.TestConnection(server, db, rbWindowsAuth.Checked, txtDBUser.Text.Trim(), txtDBPassword.Text.Trim(), out err);
            Cursor.Current = Cursors.Default;

            if (success)
            {
                MessageBox.Show("تم الاتصال بقاعدة بيانات الـ HR بنجاح!", "اختبار ناجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("فشل الاتصال بقاعدة البيانات:\n" + err, "خطأ اتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveDB_Click(object sender, EventArgs e)
        {
            string server = txtServer.Text.Trim();
            string db = txtDatabase.Text.Trim();

            if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(db))
            {
                MessageBox.Show("يرجى إدخال اسم السيرفر واسم قاعدة البيانات قبل الحفظ.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ConfigHelper.SaveDBSettings(server, db, rbWindowsAuth.Checked, txtDBUser.Text.Trim(), txtDBPassword.Text.Trim());
            MessageBox.Show("تم حفظ إعدادات قاعدة البيانات في ملف App.config بنجاح!", "تم الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion
    }
}
