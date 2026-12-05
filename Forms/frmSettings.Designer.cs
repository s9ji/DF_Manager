namespace DF_Manager
{
    partial class frmSettings
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabSettings = new System.Windows.Forms.TabControl();
            this.tabDevice = new System.Windows.Forms.TabPage();
            this.btnFormatDevice = new System.Windows.Forms.Button();
            this.grpChangeIP = new System.Windows.Forms.GroupBox();
            this.lblChangeNote = new System.Windows.Forms.Label();
            this.btnApplyNewIP = new System.Windows.Forms.Button();
            this.lblNewIP = new System.Windows.Forms.Label();
            this.txtNewIP = new System.Windows.Forms.TextBox();
            this.grpCurrentConnection = new System.Windows.Forms.GroupBox();
            this.btnPing = new System.Windows.Forms.Button();
            this.btnGetDeviceIP = new System.Windows.Forms.Button();
            this.lblCommKey = new System.Windows.Forms.Label();
            this.txtCommKey = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblIP = new System.Windows.Forms.Label();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnSaveAndConnect = new System.Windows.Forms.Button();
            this.tabTime = new System.Windows.Forms.TabPage();
            this.grpLanguage = new System.Windows.Forms.GroupBox();
            this.lblLangHint = new System.Windows.Forms.Label();
            this.btnApplyLanguage = new System.Windows.Forms.Button();
            this.btnGetLanguage = new System.Windows.Forms.Button();
            this.cmbDeviceLanguage = new System.Windows.Forms.ComboBox();
            this.lblSelectLanguage = new System.Windows.Forms.Label();
            this.grpCustomTime = new System.Windows.Forms.GroupBox();
            this.btnSetCustomTime = new System.Windows.Forms.Button();
            this.dtpCustomTime = new System.Windows.Forms.DateTimePicker();
            this.btnSyncPCTime = new System.Windows.Forms.Button();
            this.btnGetDeviceTime = new System.Windows.Forms.Button();
            this.lblDeviceTimeStatus = new System.Windows.Forms.Label();
            this.tabDatabase = new System.Windows.Forms.TabPage();
            this.btnSaveDB = new System.Windows.Forms.Button();
            this.btnTestDB = new System.Windows.Forms.Button();
            this.txtDBPassword = new System.Windows.Forms.TextBox();
            this.lblDBPassword = new System.Windows.Forms.Label();
            this.txtDBUser = new System.Windows.Forms.TextBox();
            this.lblDBUser = new System.Windows.Forms.Label();
            this.rbSQLAuth = new System.Windows.Forms.RadioButton();
            this.rbWindowsAuth = new System.Windows.Forms.RadioButton();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblServer = new System.Windows.Forms.Label();
            this.tabSettings.SuspendLayout();
            this.tabDevice.SuspendLayout();
            this.grpChangeIP.SuspendLayout();
            this.grpCurrentConnection.SuspendLayout();
            this.tabTime.SuspendLayout();
            this.grpLanguage.SuspendLayout();
            this.grpCustomTime.SuspendLayout();
            this.tabDatabase.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabSettings
            // 
            this.tabSettings.Controls.Add(this.tabDevice);
            this.tabSettings.Controls.Add(this.tabTime);
            this.tabSettings.Controls.Add(this.tabDatabase);
            this.tabSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabSettings.ItemSize = new System.Drawing.Size(160, 34);
            this.tabSettings.Location = new System.Drawing.Point(0, 0);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.Padding = new System.Drawing.Point(15, 4);
            this.tabSettings.RightToLeftLayout = true;
            this.tabSettings.SelectedIndex = 0;
            this.tabSettings.Size = new System.Drawing.Size(880, 697);
            this.tabSettings.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabSettings.TabIndex = 0;
            // 
            // tabDevice
            // 
            this.tabDevice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.tabDevice.Controls.Add(this.btnFormatDevice);
            this.tabDevice.Controls.Add(this.grpChangeIP);
            this.tabDevice.Controls.Add(this.grpCurrentConnection);
            this.tabDevice.Location = new System.Drawing.Point(10, 44);
            this.tabDevice.Name = "tabDevice";
            this.tabDevice.Padding = new System.Windows.Forms.Padding(20);
            this.tabDevice.Size = new System.Drawing.Size(860, 643);
            this.tabDevice.TabIndex = 0;
            this.tabDevice.Text = "اتصال جهاز البصمة والشبكة";
            // 
            // btnFormatDevice
            // 
            this.btnFormatDevice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnFormatDevice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFormatDevice.FlatAppearance.BorderSize = 0;
            this.btnFormatDevice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFormatDevice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFormatDevice.ForeColor = System.Drawing.Color.White;
            this.btnFormatDevice.Location = new System.Drawing.Point(20, 415);
            this.btnFormatDevice.Name = "btnFormatDevice";
            this.btnFormatDevice.Size = new System.Drawing.Size(565, 42);
            this.btnFormatDevice.TabIndex = 2;
            this.btnFormatDevice.Text = "حذف أو إعادة ضبط الجهاز (فرمتة وتصفير كافة البيانات)";
            this.btnFormatDevice.UseVisualStyleBackColor = false;
            this.btnFormatDevice.Click += new System.EventHandler(this.btnFormatDevice_Click);
            // 
            // grpChangeIP
            // 
            this.grpChangeIP.Controls.Add(this.lblChangeNote);
            this.grpChangeIP.Controls.Add(this.btnApplyNewIP);
            this.grpChangeIP.Controls.Add(this.lblNewIP);
            this.grpChangeIP.Controls.Add(this.txtNewIP);
            this.grpChangeIP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpChangeIP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.grpChangeIP.Location = new System.Drawing.Point(20, 220);
            this.grpChangeIP.Name = "grpChangeIP";
            this.grpChangeIP.Size = new System.Drawing.Size(565, 175);
            this.grpChangeIP.TabIndex = 1;
            this.grpChangeIP.TabStop = false;
            this.grpChangeIP.Text = "تغيير عنوان IP داخل جهاز البصمة (تعديل إعدادات الجهاز)";
            // 
            // lblChangeNote
            // 
            this.lblChangeNote.AutoSize = true;
            this.lblChangeNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblChangeNote.ForeColor = System.Drawing.Color.Gray;
            this.lblChangeNote.Location = new System.Drawing.Point(25, 28);
            this.lblChangeNote.Name = "lblChangeNote";
            this.lblChangeNote.Size = new System.Drawing.Size(1212, 40);
            this.lblChangeNote.TabIndex = 0;
            this.lblChangeNote.Text = "* تنبيه: يجب أن يكون الجهاز متصلاً أولاً ليتمكن النظام من إرسال وتثبيت الـ IP الج" +
    "ديد في ذاكرة الماكينة.";
            // 
            // btnApplyNewIP
            // 
            this.btnApplyNewIP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnApplyNewIP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApplyNewIP.FlatAppearance.BorderSize = 0;
            this.btnApplyNewIP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyNewIP.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnApplyNewIP.ForeColor = System.Drawing.Color.White;
            this.btnApplyNewIP.Location = new System.Drawing.Point(25, 105);
            this.btnApplyNewIP.Name = "btnApplyNewIP";
            this.btnApplyNewIP.Size = new System.Drawing.Size(505, 42);
            this.btnApplyNewIP.TabIndex = 3;
            this.btnApplyNewIP.Text = "تغيير الـ IP داخل جهاز البصمة وتحديث الإعدادات";
            this.btnApplyNewIP.UseVisualStyleBackColor = false;
            this.btnApplyNewIP.Click += new System.EventHandler(this.btnApplyNewIP_Click);
            // 
            // lblNewIP
            // 
            this.lblNewIP.AutoSize = true;
            this.lblNewIP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNewIP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblNewIP.Location = new System.Drawing.Point(400, 65);
            this.lblNewIP.Name = "lblNewIP";
            this.lblNewIP.Size = new System.Drawing.Size(320, 45);
            this.lblNewIP.TabIndex = 1;
            this.lblNewIP.Text = "عنوان IP الجديد للجهاز:";
            // 
            // txtNewIP
            // 
            this.txtNewIP.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtNewIP.Location = new System.Drawing.Point(25, 62);
            this.txtNewIP.Name = "txtNewIP";
            this.txtNewIP.Size = new System.Drawing.Size(360, 54);
            this.txtNewIP.TabIndex = 2;
            // 
            // grpCurrentConnection
            // 
            this.grpCurrentConnection.Controls.Add(this.btnPing);
            this.grpCurrentConnection.Controls.Add(this.btnGetDeviceIP);
            this.grpCurrentConnection.Controls.Add(this.lblCommKey);
            this.grpCurrentConnection.Controls.Add(this.txtCommKey);
            this.grpCurrentConnection.Controls.Add(this.lblPort);
            this.grpCurrentConnection.Controls.Add(this.txtPort);
            this.grpCurrentConnection.Controls.Add(this.lblIP);
            this.grpCurrentConnection.Controls.Add(this.txtIP);
            this.grpCurrentConnection.Controls.Add(this.btnDisconnect);
            this.grpCurrentConnection.Controls.Add(this.btnSaveAndConnect);
            this.grpCurrentConnection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpCurrentConnection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpCurrentConnection.Location = new System.Drawing.Point(20, 15);
            this.grpCurrentConnection.Name = "grpCurrentConnection";
            this.grpCurrentConnection.Size = new System.Drawing.Size(565, 225);
            this.grpCurrentConnection.TabIndex = 0;
            this.grpCurrentConnection.TabStop = false;
            this.grpCurrentConnection.Text = "إعدادات الاتصال الحالية وفحص الشبكة";
            // 
            // btnPing
            // 
            this.btnPing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnPing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPing.FlatAppearance.BorderSize = 0;
            this.btnPing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPing.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPing.ForeColor = System.Drawing.Color.White;
            this.btnPing.Location = new System.Drawing.Point(25, 35);
            this.btnPing.Name = "btnPing";
            this.btnPing.Size = new System.Drawing.Size(120, 28);
            this.btnPing.TabIndex = 2;
            this.btnPing.Text = "فحص Ping";
            this.btnPing.UseVisualStyleBackColor = false;
            this.btnPing.Click += new System.EventHandler(this.btnPing_Click);
            // 
            // btnGetDeviceIP
            // 
            this.btnGetDeviceIP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnGetDeviceIP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGetDeviceIP.FlatAppearance.BorderSize = 0;
            this.btnGetDeviceIP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetDeviceIP.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnGetDeviceIP.ForeColor = System.Drawing.Color.White;
            this.btnGetDeviceIP.Location = new System.Drawing.Point(25, 74);
            this.btnGetDeviceIP.Name = "btnGetDeviceIP";
            this.btnGetDeviceIP.Size = new System.Drawing.Size(120, 32);
            this.btnGetDeviceIP.TabIndex = 8;
            this.btnGetDeviceIP.Text = "جلب الآي بي من الجهاز";
            this.btnGetDeviceIP.UseVisualStyleBackColor = false;
            this.btnGetDeviceIP.Click += new System.EventHandler(this.btnGetDeviceIP_Click);
            // 
            // lblCommKey
            // 
            this.lblCommKey.AutoSize = true;
            this.lblCommKey.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCommKey.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCommKey.Location = new System.Drawing.Point(400, 122);
            this.lblCommKey.Name = "lblCommKey";
            this.lblCommKey.Size = new System.Drawing.Size(264, 45);
            this.lblCommKey.TabIndex = 5;
            this.lblCommKey.Text = "كلمة اتصال الجهاز:";
            // 
            // txtCommKey
            // 
            this.txtCommKey.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtCommKey.Location = new System.Drawing.Point(160, 119);
            this.txtCommKey.Name = "txtCommKey";
            this.txtCommKey.Size = new System.Drawing.Size(225, 54);
            this.txtCommKey.TabIndex = 6;
            this.txtCommKey.Text = "0";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPort.Location = new System.Drawing.Point(400, 80);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(297, 45);
            this.lblPort.TabIndex = 3;
            this.lblPort.Text = "منفذ الاتصال (Port):";
            // 
            // txtPort
            // 
            this.txtPort.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPort.Location = new System.Drawing.Point(160, 77);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(225, 54);
            this.txtPort.TabIndex = 4;
            this.txtPort.Text = "4370";
            // 
            // lblIP
            // 
            this.lblIP.AutoSize = true;
            this.lblIP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblIP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblIP.Location = new System.Drawing.Point(400, 38);
            this.lblIP.Name = "lblIP";
            this.lblIP.Size = new System.Drawing.Size(314, 45);
            this.lblIP.TabIndex = 0;
            this.lblIP.Text = "عنوان IP جهاز البصمة:";
            // 
            // txtIP
            // 
            this.txtIP.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtIP.Location = new System.Drawing.Point(160, 35);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(225, 54);
            this.txtIP.TabIndex = 1;
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDisconnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisconnect.FlatAppearance.BorderSize = 0;
            this.btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisconnect.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnDisconnect.Location = new System.Drawing.Point(25, 165);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(120, 42);
            this.btnDisconnect.TabIndex = 7;
            this.btnDisconnect.Text = "قطع الاتصال";
            this.btnDisconnect.UseVisualStyleBackColor = false;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnSaveAndConnect
            // 
            this.btnSaveAndConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSaveAndConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveAndConnect.FlatAppearance.BorderSize = 0;
            this.btnSaveAndConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveAndConnect.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveAndConnect.ForeColor = System.Drawing.Color.White;
            this.btnSaveAndConnect.Location = new System.Drawing.Point(160, 165);
            this.btnSaveAndConnect.Name = "btnSaveAndConnect";
            this.btnSaveAndConnect.Size = new System.Drawing.Size(370, 42);
            this.btnSaveAndConnect.TabIndex = 6;
            this.btnSaveAndConnect.Text = "حفظ الإعدادات والاتصال بالجهاز";
            this.btnSaveAndConnect.UseVisualStyleBackColor = false;
            this.btnSaveAndConnect.Click += new System.EventHandler(this.btnSaveAndConnect_Click);
            // 
            // tabTime
            // 
            this.tabTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.tabTime.Controls.Add(this.grpLanguage);
            this.tabTime.Controls.Add(this.grpCustomTime);
            this.tabTime.Controls.Add(this.btnSyncPCTime);
            this.tabTime.Controls.Add(this.btnGetDeviceTime);
            this.tabTime.Controls.Add(this.lblDeviceTimeStatus);
            this.tabTime.Location = new System.Drawing.Point(10, 44);
            this.tabTime.Name = "tabTime";
            this.tabTime.Padding = new System.Windows.Forms.Padding(20);
            this.tabTime.Size = new System.Drawing.Size(594, 467);
            this.tabTime.TabIndex = 1;
            this.tabTime.Text = "ضبط التاريخ والوقت واللغة";
            // 
            // grpLanguage
            // 
            this.grpLanguage.Controls.Add(this.lblLangHint);
            this.grpLanguage.Controls.Add(this.btnApplyLanguage);
            this.grpLanguage.Controls.Add(this.btnGetLanguage);
            this.grpLanguage.Controls.Add(this.cmbDeviceLanguage);
            this.grpLanguage.Controls.Add(this.lblSelectLanguage);
            this.grpLanguage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpLanguage.Location = new System.Drawing.Point(25, 260);
            this.grpLanguage.Name = "grpLanguage";
            this.grpLanguage.Padding = new System.Windows.Forms.Padding(12);
            this.grpLanguage.Size = new System.Drawing.Size(550, 195);
            this.grpLanguage.TabIndex = 4;
            this.grpLanguage.TabStop = false;
            this.grpLanguage.Text = "لغة جهاز البصمة (Device Language)";
            // 
            // lblLangHint
            // 
            this.lblLangHint.AutoSize = true;
            this.lblLangHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblLangHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.lblLangHint.Location = new System.Drawing.Point(20, 145);
            this.lblLangHint.Name = "lblLangHint";
            this.lblLangHint.Size = new System.Drawing.Size(1071, 40);
            this.lblLangHint.TabIndex = 4;
            this.lblLangHint.Text = "* ملاحظة: يتطلب تطبيق اللغة الجديدة إعادة تشغيل الجهاز لتحديث الشاشة وقوائم النظا" +
    "م.";
            // 
            // btnApplyLanguage
            // 
            this.btnApplyLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(68)))), ((int)(((byte)(173)))));
            this.btnApplyLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApplyLanguage.FlatAppearance.BorderSize = 0;
            this.btnApplyLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyLanguage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnApplyLanguage.ForeColor = System.Drawing.Color.White;
            this.btnApplyLanguage.Location = new System.Drawing.Point(15, 80);
            this.btnApplyLanguage.Name = "btnApplyLanguage";
            this.btnApplyLanguage.Size = new System.Drawing.Size(520, 42);
            this.btnApplyLanguage.TabIndex = 3;
            this.btnApplyLanguage.Text = "تطبيق وتغيير لغة جهاز البصمة";
            this.btnApplyLanguage.UseVisualStyleBackColor = false;
            this.btnApplyLanguage.Click += new System.EventHandler(this.btnApplyLanguage_Click);
            // 
            // btnGetLanguage
            // 
            this.btnGetLanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.btnGetLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGetLanguage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.btnGetLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetLanguage.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnGetLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnGetLanguage.Location = new System.Drawing.Point(15, 29);
            this.btnGetLanguage.Name = "btnGetLanguage";
            this.btnGetLanguage.Size = new System.Drawing.Size(180, 29);
            this.btnGetLanguage.TabIndex = 2;
            this.btnGetLanguage.Text = "قراءة لغة الجهاز الحالية";
            this.btnGetLanguage.UseVisualStyleBackColor = false;
            this.btnGetLanguage.Click += new System.EventHandler(this.btnGetLanguage_Click);
            // 
            // cmbDeviceLanguage
            // 
            this.cmbDeviceLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeviceLanguage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDeviceLanguage.FormattingEnabled = true;
            this.cmbDeviceLanguage.Items.AddRange(new object[] {
            "اللغة العربية (Arabic)",
            "English (الإنجليزية)"});
            this.cmbDeviceLanguage.Location = new System.Drawing.Point(210, 31);
            this.cmbDeviceLanguage.Name = "cmbDeviceLanguage";
            this.cmbDeviceLanguage.Size = new System.Drawing.Size(210, 53);
            this.cmbDeviceLanguage.TabIndex = 1;
            // 
            // lblSelectLanguage
            // 
            this.lblSelectLanguage.AutoSize = true;
            this.lblSelectLanguage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectLanguage.Location = new System.Drawing.Point(430, 35);
            this.lblSelectLanguage.Name = "lblSelectLanguage";
            this.lblSelectLanguage.Size = new System.Drawing.Size(219, 45);
            this.lblSelectLanguage.TabIndex = 0;
            this.lblSelectLanguage.Text = "اختر لغة الجهاز:";
            // 
            // grpCustomTime
            // 
            this.grpCustomTime.Controls.Add(this.btnSetCustomTime);
            this.grpCustomTime.Controls.Add(this.dtpCustomTime);
            this.grpCustomTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpCustomTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpCustomTime.Location = new System.Drawing.Point(25, 105);
            this.grpCustomTime.Name = "grpCustomTime";
            this.grpCustomTime.Padding = new System.Windows.Forms.Padding(12);
            this.grpCustomTime.Size = new System.Drawing.Size(550, 140);
            this.grpCustomTime.TabIndex = 3;
            this.grpCustomTime.TabStop = false;
            this.grpCustomTime.Text = "تحديد تاريخ ووقت مخصص يدوياً";
            // 
            // btnSetCustomTime
            // 
            this.btnSetCustomTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSetCustomTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSetCustomTime.FlatAppearance.BorderSize = 0;
            this.btnSetCustomTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetCustomTime.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSetCustomTime.ForeColor = System.Drawing.Color.White;
            this.btnSetCustomTime.Location = new System.Drawing.Point(15, 75);
            this.btnSetCustomTime.Name = "btnSetCustomTime";
            this.btnSetCustomTime.Size = new System.Drawing.Size(520, 36);
            this.btnSetCustomTime.TabIndex = 1;
            this.btnSetCustomTime.Text = "إرسال هذا الوقت والتاريخ إلى جهاز البصمة";
            this.btnSetCustomTime.UseVisualStyleBackColor = false;
            this.btnSetCustomTime.Click += new System.EventHandler(this.btnSetCustomTime_Click);
            // 
            // dtpCustomTime
            // 
            this.dtpCustomTime.CustomFormat = "yyyy-MM-dd   hh:mm:ss tt";
            this.dtpCustomTime.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpCustomTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCustomTime.Location = new System.Drawing.Point(15, 30);
            this.dtpCustomTime.Name = "dtpCustomTime";
            this.dtpCustomTime.Size = new System.Drawing.Size(520, 54);
            this.dtpCustomTime.TabIndex = 0;
            // 
            // btnSyncPCTime
            // 
            this.btnSyncPCTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSyncPCTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSyncPCTime.FlatAppearance.BorderSize = 0;
            this.btnSyncPCTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSyncPCTime.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSyncPCTime.ForeColor = System.Drawing.Color.White;
            this.btnSyncPCTime.Location = new System.Drawing.Point(25, 58);
            this.btnSyncPCTime.Name = "btnSyncPCTime";
            this.btnSyncPCTime.Size = new System.Drawing.Size(550, 36);
            this.btnSyncPCTime.TabIndex = 2;
            this.btnSyncPCTime.Text = "مزامنة وقت الجهاز مع وقت الكمبيوتر الحالي فوراً";
            this.btnSyncPCTime.UseVisualStyleBackColor = false;
            this.btnSyncPCTime.Click += new System.EventHandler(this.btnSyncPCTime_Click);
            // 
            // btnGetDeviceTime
            // 
            this.btnGetDeviceTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.btnGetDeviceTime.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGetDeviceTime.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.btnGetDeviceTime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetDeviceTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGetDeviceTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnGetDeviceTime.Location = new System.Drawing.Point(25, 18);
            this.btnGetDeviceTime.Name = "btnGetDeviceTime";
            this.btnGetDeviceTime.Size = new System.Drawing.Size(130, 32);
            this.btnGetDeviceTime.TabIndex = 1;
            this.btnGetDeviceTime.Text = "قراءة وقت الجهاز";
            this.btnGetDeviceTime.UseVisualStyleBackColor = false;
            this.btnGetDeviceTime.Click += new System.EventHandler(this.btnGetDeviceTime_Click);
            // 
            // lblDeviceTimeStatus
            // 
            this.lblDeviceTimeStatus.AutoSize = true;
            this.lblDeviceTimeStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDeviceTimeStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblDeviceTimeStatus.Location = new System.Drawing.Point(170, 24);
            this.lblDeviceTimeStatus.Name = "lblDeviceTimeStatus";
            this.lblDeviceTimeStatus.Size = new System.Drawing.Size(505, 46);
            this.lblDeviceTimeStatus.TabIndex = 0;
            this.lblDeviceTimeStatus.Text = "وقت الجهاز الحالي: (اضغط للقراءة)";
            // 
            // tabDatabase
            // 
            this.tabDatabase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(250)))));
            this.tabDatabase.Controls.Add(this.btnSaveDB);
            this.tabDatabase.Controls.Add(this.btnTestDB);
            this.tabDatabase.Controls.Add(this.txtDBPassword);
            this.tabDatabase.Controls.Add(this.lblDBPassword);
            this.tabDatabase.Controls.Add(this.txtDBUser);
            this.tabDatabase.Controls.Add(this.lblDBUser);
            this.tabDatabase.Controls.Add(this.rbSQLAuth);
            this.tabDatabase.Controls.Add(this.rbWindowsAuth);
            this.tabDatabase.Controls.Add(this.txtDatabase);
            this.tabDatabase.Controls.Add(this.lblDatabase);
            this.tabDatabase.Controls.Add(this.txtServer);
            this.tabDatabase.Controls.Add(this.lblServer);
            this.tabDatabase.Location = new System.Drawing.Point(10, 44);
            this.tabDatabase.Name = "tabDatabase";
            this.tabDatabase.Padding = new System.Windows.Forms.Padding(25);
            this.tabDatabase.Size = new System.Drawing.Size(594, 467);
            this.tabDatabase.TabIndex = 2;
            this.tabDatabase.Text = "قاعدة بيانات HR (SQL)";
            // 
            // btnSaveDB
            // 
            this.btnSaveDB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSaveDB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveDB.FlatAppearance.BorderSize = 0;
            this.btnSaveDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveDB.ForeColor = System.Drawing.Color.White;
            this.btnSaveDB.Location = new System.Drawing.Point(190, 280);
            this.btnSaveDB.Name = "btnSaveDB";
            this.btnSaveDB.Size = new System.Drawing.Size(160, 40);
            this.btnSaveDB.TabIndex = 11;
            this.btnSaveDB.Text = "حفظ الإعدادات";
            this.btnSaveDB.UseVisualStyleBackColor = false;
            this.btnSaveDB.Click += new System.EventHandler(this.btnSaveDB_Click);
            // 
            // btnTestDB
            // 
            this.btnTestDB.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnTestDB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestDB.FlatAppearance.BorderSize = 0;
            this.btnTestDB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestDB.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTestDB.ForeColor = System.Drawing.Color.White;
            this.btnTestDB.Location = new System.Drawing.Point(360, 280);
            this.btnTestDB.Name = "btnTestDB";
            this.btnTestDB.Size = new System.Drawing.Size(140, 40);
            this.btnTestDB.TabIndex = 10;
            this.btnTestDB.Text = "اختبار الاتصال";
            this.btnTestDB.UseVisualStyleBackColor = false;
            this.btnTestDB.Click += new System.EventHandler(this.btnTestDB_Click);
            // 
            // txtDBPassword
            // 
            this.txtDBPassword.Enabled = false;
            this.txtDBPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDBPassword.Location = new System.Drawing.Point(190, 230);
            this.txtDBPassword.Name = "txtDBPassword";
            this.txtDBPassword.Size = new System.Drawing.Size(310, 52);
            this.txtDBPassword.TabIndex = 9;
            this.txtDBPassword.UseSystemPasswordChar = true;
            // 
            // lblDBPassword
            // 
            this.lblDBPassword.AutoSize = true;
            this.lblDBPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDBPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDBPassword.Location = new System.Drawing.Point(30, 233);
            this.lblDBPassword.Name = "lblDBPassword";
            this.lblDBPassword.Size = new System.Drawing.Size(177, 45);
            this.lblDBPassword.TabIndex = 8;
            this.lblDBPassword.Text = "كلمة المرور:";
            // 
            // txtDBUser
            // 
            this.txtDBUser.Enabled = false;
            this.txtDBUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDBUser.Location = new System.Drawing.Point(190, 190);
            this.txtDBUser.Name = "txtDBUser";
            this.txtDBUser.Size = new System.Drawing.Size(310, 52);
            this.txtDBUser.TabIndex = 7;
            // 
            // lblDBUser
            // 
            this.lblDBUser.AutoSize = true;
            this.lblDBUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDBUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDBUser.Location = new System.Drawing.Point(30, 193);
            this.lblDBUser.Name = "lblDBUser";
            this.lblDBUser.Size = new System.Drawing.Size(222, 45);
            this.lblDBUser.TabIndex = 6;
            this.lblDBUser.Text = "اسم المستخدم:";
            // 
            // rbSQLAuth
            // 
            this.rbSQLAuth.AutoSize = true;
            this.rbSQLAuth.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbSQLAuth.Location = new System.Drawing.Point(320, 145);
            this.rbSQLAuth.Name = "rbSQLAuth";
            this.rbSQLAuth.Size = new System.Drawing.Size(428, 49);
            this.rbSQLAuth.TabIndex = 5;
            this.rbSQLAuth.Text = "SQL Server Authentication";
            this.rbSQLAuth.UseVisualStyleBackColor = true;
            this.rbSQLAuth.CheckedChanged += new System.EventHandler(this.rbAuth_CheckedChanged);
            // 
            // rbWindowsAuth
            // 
            this.rbWindowsAuth.AutoSize = true;
            this.rbWindowsAuth.Checked = true;
            this.rbWindowsAuth.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbWindowsAuth.Location = new System.Drawing.Point(140, 145);
            this.rbWindowsAuth.Name = "rbWindowsAuth";
            this.rbWindowsAuth.Size = new System.Drawing.Size(406, 49);
            this.rbWindowsAuth.TabIndex = 4;
            this.rbWindowsAuth.TabStop = true;
            this.rbWindowsAuth.Text = "Windows Authentication";
            this.rbWindowsAuth.UseVisualStyleBackColor = true;
            this.rbWindowsAuth.CheckedChanged += new System.EventHandler(this.rbAuth_CheckedChanged);
            // 
            // txtDatabase
            // 
            this.txtDatabase.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDatabase.Location = new System.Drawing.Point(190, 95);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new System.Drawing.Size(310, 52);
            this.txtDatabase.TabIndex = 3;
            // 
            // lblDatabase
            // 
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDatabase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDatabase.Location = new System.Drawing.Point(30, 98);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new System.Drawing.Size(273, 45);
            this.lblDatabase.TabIndex = 2;
            this.lblDatabase.Text = "اسم قاعدة البيانات:";
            // 
            // txtServer
            // 
            this.txtServer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtServer.Location = new System.Drawing.Point(190, 50);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(310, 52);
            this.txtServer.TabIndex = 1;
            // 
            // lblServer
            // 
            this.lblServer.AutoSize = true;
            this.lblServer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblServer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblServer.Location = new System.Drawing.Point(30, 53);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(377, 45);
            this.lblServer.TabIndex = 0;
            this.lblServer.Text = "السيرفر / Instance Name:";
            // 
            // frmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(18F, 45F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(880, 697);
            this.Controls.Add(this.tabSettings);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSettings";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "الإعدادات العامة";
            this.Load += new System.EventHandler(this.frmSettings_Load);
            this.tabSettings.ResumeLayout(false);
            this.tabDevice.ResumeLayout(false);
            this.grpChangeIP.ResumeLayout(false);
            this.grpChangeIP.PerformLayout();
            this.grpCurrentConnection.ResumeLayout(false);
            this.grpCurrentConnection.PerformLayout();
            this.tabTime.ResumeLayout(false);
            this.tabTime.PerformLayout();
            this.grpLanguage.ResumeLayout(false);
            this.grpLanguage.PerformLayout();
            this.grpCustomTime.ResumeLayout(false);
            this.tabDatabase.ResumeLayout(false);
            this.tabDatabase.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabSettings;
        private System.Windows.Forms.TabPage tabDevice;
        private System.Windows.Forms.TabPage tabTime;
        private System.Windows.Forms.TabPage tabDatabase;
        private System.Windows.Forms.GroupBox grpCurrentConnection;
        private System.Windows.Forms.Button btnFormatDevice;
        private System.Windows.Forms.Button btnPing;
        private System.Windows.Forms.Button btnGetDeviceIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblCommKey;
        private System.Windows.Forms.TextBox txtCommKey;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnSaveAndConnect;
        private System.Windows.Forms.GroupBox grpChangeIP;
        private System.Windows.Forms.Label lblChangeNote;
        private System.Windows.Forms.Button btnApplyNewIP;
        private System.Windows.Forms.Label lblNewIP;
        private System.Windows.Forms.TextBox txtNewIP;
        private System.Windows.Forms.GroupBox grpCustomTime;
        private System.Windows.Forms.Button btnSetCustomTime;
        private System.Windows.Forms.DateTimePicker dtpCustomTime;
        private System.Windows.Forms.Button btnSyncPCTime;
        private System.Windows.Forms.Button btnGetDeviceTime;
        private System.Windows.Forms.Label lblDeviceTimeStatus;
        private System.Windows.Forms.GroupBox grpLanguage;
        private System.Windows.Forms.Label lblLangHint;
        private System.Windows.Forms.Button btnApplyLanguage;
        private System.Windows.Forms.Button btnGetLanguage;
        private System.Windows.Forms.ComboBox cmbDeviceLanguage;
        private System.Windows.Forms.Label lblSelectLanguage;
        private System.Windows.Forms.Button btnSaveDB;
        private System.Windows.Forms.Button btnTestDB;
        private System.Windows.Forms.TextBox txtDBPassword;
        private System.Windows.Forms.Label lblDBPassword;
        private System.Windows.Forms.TextBox txtDBUser;
        private System.Windows.Forms.Label lblDBUser;
        private System.Windows.Forms.RadioButton rbSQLAuth;
        private System.Windows.Forms.RadioButton rbWindowsAuth;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblServer;
    }
}