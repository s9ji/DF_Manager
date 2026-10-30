namespace DF_Manager
{
    partial class frmMain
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnQuickConnect = new System.Windows.Forms.Button();
            this.btnGeneralSettings = new System.Windows.Forms.Button();
            this.pnlStatusContainer = new System.Windows.Forms.Panel();
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.mainGrid = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCardConsolidation = new System.Windows.Forms.Panel();
            this.btnConsolidation = new System.Windows.Forms.Button();
            this.lblDesc1 = new System.Windows.Forms.Label();
            this.lblSubtitle1 = new System.Windows.Forms.Label();
            this.lblTitle1 = new System.Windows.Forms.Label();
            this.pnlStripe1 = new System.Windows.Forms.Panel();
            this.pnlCardUsers = new System.Windows.Forms.Panel();
            this.btnRestore = new System.Windows.Forms.Button();
            this.lblDesc2 = new System.Windows.Forms.Label();
            this.lblSubtitle2 = new System.Windows.Forms.Label();
            this.lblTitle2 = new System.Windows.Forms.Label();
            this.pnlStripe2 = new System.Windows.Forms.Panel();
            this.pnlCardAttendance = new System.Windows.Forms.Panel();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.lblDesc3 = new System.Windows.Forms.Label();
            this.lblSubtitle3 = new System.Windows.Forms.Label();
            this.lblTitle3 = new System.Windows.Forms.Label();
            this.pnlStripe3 = new System.Windows.Forms.Panel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblLicenseStatus = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlStatusContainer.SuspendLayout();
            this.mainGrid.SuspendLayout();
            this.pnlCardConsolidation.SuspendLayout();
            this.pnlCardUsers.SuspendLayout();
            this.pnlCardAttendance.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(32)))), ((int)(((byte)(47)))));
            this.pnlHeader.Controls.Add(this.btnDisconnect);
            this.pnlHeader.Controls.Add(this.btnQuickConnect);
            this.pnlHeader.Controls.Add(this.btnGeneralSettings);
            this.pnlHeader.Controls.Add(this.pnlStatusContainer);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1100, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDisconnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisconnect.FlatAppearance.BorderSize = 0;
            this.btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisconnect.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnDisconnect.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDisconnect.Location = new System.Drawing.Point(20, 22);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(120, 36);
            this.btnDisconnect.TabIndex = 4;
            this.btnDisconnect.Text = "قطع الاتصال";
            this.btnDisconnect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDisconnect.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDisconnect.UseVisualStyleBackColor = false;
            this.btnDisconnect.Visible = false;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnQuickConnect
            // 
            this.btnQuickConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnQuickConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickConnect.FlatAppearance.BorderSize = 0;
            this.btnQuickConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickConnect.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickConnect.ForeColor = System.Drawing.Color.White;
            this.btnQuickConnect.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnQuickConnect.Location = new System.Drawing.Point(20, 22);
            this.btnQuickConnect.Name = "btnQuickConnect";
            this.btnQuickConnect.Size = new System.Drawing.Size(125, 36);
            this.btnQuickConnect.TabIndex = 3;
            this.btnQuickConnect.Text = "اتصال سريع";
            this.btnQuickConnect.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnQuickConnect.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnQuickConnect.UseVisualStyleBackColor = false;
            this.btnQuickConnect.Click += new System.EventHandler(this.btnQuickConnect_Click);
            // 
            // btnGeneralSettings
            // 
            this.btnGeneralSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnGeneralSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeneralSettings.FlatAppearance.BorderSize = 0;
            this.btnGeneralSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeneralSettings.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnGeneralSettings.ForeColor = System.Drawing.Color.White;
            this.btnGeneralSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGeneralSettings.Location = new System.Drawing.Point(155, 22);
            this.btnGeneralSettings.Name = "btnGeneralSettings";
            this.btnGeneralSettings.Size = new System.Drawing.Size(115, 36);
            this.btnGeneralSettings.TabIndex = 2;
            this.btnGeneralSettings.Text = "الإعدادات";
            this.btnGeneralSettings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnGeneralSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGeneralSettings.UseVisualStyleBackColor = false;
            this.btnGeneralSettings.Click += new System.EventHandler(this.btnGeneralSettings_Click);
            // 
            // pnlStatusContainer
            // 
            this.pnlStatusContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlStatusContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatusContainer.Controls.Add(this.lblConnectionStatus);
            this.pnlStatusContainer.Location = new System.Drawing.Point(280, 22);
            this.pnlStatusContainer.Name = "pnlStatusContainer";
            this.pnlStatusContainer.Size = new System.Drawing.Size(260, 36);
            this.pnlStatusContainer.TabIndex = 1;
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConnectionStatus.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.lblConnectionStatus.Location = new System.Drawing.Point(0, 0);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(258, 34);
            this.lblConnectionStatus.TabIndex = 0;
            this.lblConnectionStatus.Text = "غير متصل بجهاز البصمة";
            this.lblConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(710, 26);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(370, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نظام إدارة ومزامنة أجهزة البصمة المتقدم";
            // 
            // mainGrid
            // 
            this.mainGrid.ColumnCount = 3;
            this.mainGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.mainGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.mainGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.mainGrid.Controls.Add(this.pnlCardConsolidation, 0, 0);
            this.mainGrid.Controls.Add(this.pnlCardUsers, 1, 0);
            this.mainGrid.Controls.Add(this.pnlCardAttendance, 2, 0);
            this.mainGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainGrid.Location = new System.Drawing.Point(0, 80);
            this.mainGrid.Name = "mainGrid";
            this.mainGrid.Padding = new System.Windows.Forms.Padding(20);
            this.mainGrid.RowCount = 1;
            this.mainGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainGrid.Size = new System.Drawing.Size(1100, 470);
            this.mainGrid.TabIndex = 1;
            // 
            // pnlCardConsolidation
            // 
            this.pnlCardConsolidation.BackColor = System.Drawing.Color.White;
            this.pnlCardConsolidation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardConsolidation.Controls.Add(this.btnConsolidation);
            this.pnlCardConsolidation.Controls.Add(this.lblDesc1);
            this.pnlCardConsolidation.Controls.Add(this.lblSubtitle1);
            this.pnlCardConsolidation.Controls.Add(this.lblTitle1);
            this.pnlCardConsolidation.Controls.Add(this.pnlStripe1);
            this.pnlCardConsolidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardConsolidation.Location = new System.Drawing.Point(730, 30);
            this.pnlCardConsolidation.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardConsolidation.Name = "pnlCardConsolidation";
            this.pnlCardConsolidation.Size = new System.Drawing.Size(340, 410);
            this.pnlCardConsolidation.TabIndex = 0;
            // 
            // btnConsolidation
            // 
            this.btnConsolidation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnConsolidation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsolidation.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnConsolidation.FlatAppearance.BorderSize = 0;
            this.btnConsolidation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsolidation.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnConsolidation.ForeColor = System.Drawing.Color.White;
            this.btnConsolidation.Location = new System.Drawing.Point(0, 364);
            this.btnConsolidation.Name = "btnConsolidation";
            this.btnConsolidation.Size = new System.Drawing.Size(338, 44);
            this.btnConsolidation.TabIndex = 4;
            this.btnConsolidation.Text = "دخول إدارة البصمات";
            this.btnConsolidation.UseVisualStyleBackColor = false;
            this.btnConsolidation.Click += new System.EventHandler(this.btnConsolidation_Click);
            // 
            // lblDesc1
            // 
            this.lblDesc1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDesc1.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.lblDesc1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDesc1.Location = new System.Drawing.Point(15, 95);
            this.lblDesc1.Name = "lblDesc1";
            this.lblDesc1.Size = new System.Drawing.Size(308, 250);
            this.lblDesc1.TabIndex = 3;
            this.lblDesc1.Text = "• فحص وفرز الموظفين غير النشطين والخاملين.\r\n\r\n• تصدير واستيراد قوالب البصمات (Exce" +
    "l / DAT).\r\n\r\n• ترحيل قوالب البصمات بين الأجهزة مع فحص التعارض لمنع استبدال المسجل" +
    "ين مسبقاً.";
            // 
            // lblSubtitle1
            // 
            this.lblSubtitle1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtitle1.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.lblSubtitle1.Location = new System.Drawing.Point(15, 55);
            this.lblSubtitle1.Name = "lblSubtitle1";
            this.lblSubtitle1.Size = new System.Drawing.Size(308, 20);
            this.lblSubtitle1.TabIndex = 2;
            this.lblSubtitle1.Text = "فحص، ترحيل، ونسخ احتياطي";
            // 
            // lblTitle1
            // 
            this.lblTitle1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle1.Font = new System.Drawing.Font("Tahoma", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle1.Location = new System.Drawing.Point(15, 25);
            this.lblTitle1.Name = "lblTitle1";
            this.lblTitle1.Size = new System.Drawing.Size(308, 26);
            this.lblTitle1.TabIndex = 1;
            this.lblTitle1.Text = "إدارة قوالب البصمات";
            // 
            // pnlStripe1
            // 
            this.pnlStripe1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.pnlStripe1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStripe1.Location = new System.Drawing.Point(0, 0);
            this.pnlStripe1.Name = "pnlStripe1";
            this.pnlStripe1.Size = new System.Drawing.Size(338, 6);
            this.pnlStripe1.TabIndex = 0;
            // 
            // pnlCardUsers
            // 
            this.pnlCardUsers.BackColor = System.Drawing.Color.White;
            this.pnlCardUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardUsers.Controls.Add(this.btnRestore);
            this.pnlCardUsers.Controls.Add(this.lblDesc2);
            this.pnlCardUsers.Controls.Add(this.lblSubtitle2);
            this.pnlCardUsers.Controls.Add(this.lblTitle2);
            this.pnlCardUsers.Controls.Add(this.pnlStripe2);
            this.pnlCardUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardUsers.Location = new System.Drawing.Point(377, 30);
            this.pnlCardUsers.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardUsers.Name = "pnlCardUsers";
            this.pnlCardUsers.Size = new System.Drawing.Size(333, 410);
            this.pnlCardUsers.TabIndex = 1;
            // 
            // btnRestore
            // 
            this.btnRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestore.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnRestore.FlatAppearance.BorderSize = 0;
            this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestore.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnRestore.ForeColor = System.Drawing.Color.White;
            this.btnRestore.Location = new System.Drawing.Point(0, 364);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(331, 44);
            this.btnRestore.TabIndex = 4;
            this.btnRestore.Text = "دخول إدارة المستخدمين";
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // lblDesc2
            // 
            this.lblDesc2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDesc2.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.lblDesc2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDesc2.Location = new System.Drawing.Point(15, 95);
            this.lblDesc2.Name = "lblDesc2";
            this.lblDesc2.Size = new System.Drawing.Size(301, 250);
            this.lblDesc2.TabIndex = 3;
            this.lblDesc2.Text = "• تسجيل وتحديث حسابات الموظفين والصلاحيات.\r\n\r\n• تسجيل بصمة الإصبع عن بُعد عبر حسا" +
    "س الجهاز.\r\n\r\n• فك قفل جهاز البصمة وإلغاء صلاحية المشرفين.";
            // 
            // lblSubtitle2
            // 
            this.lblSubtitle2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtitle2.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblSubtitle2.Location = new System.Drawing.Point(15, 55);
            this.lblSubtitle2.Name = "lblSubtitle2";
            this.lblSubtitle2.Size = new System.Drawing.Size(301, 20);
            this.lblSubtitle2.TabIndex = 2;
            this.lblSubtitle2.Text = "الموظفين، الصلاحيات، والبصمات";
            // 
            // lblTitle2
            // 
            this.lblTitle2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle2.Font = new System.Drawing.Font("Tahoma", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle2.Location = new System.Drawing.Point(15, 25);
            this.lblTitle2.Name = "lblTitle2";
            this.lblTitle2.Size = new System.Drawing.Size(301, 26);
            this.lblTitle2.TabIndex = 1;
            this.lblTitle2.Text = "إدارة مستخدمي الجهاز";
            // 
            // pnlStripe2
            // 
            this.pnlStripe2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.pnlStripe2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStripe2.Location = new System.Drawing.Point(0, 0);
            this.pnlStripe2.Name = "pnlStripe2";
            this.pnlStripe2.Size = new System.Drawing.Size(331, 6);
            this.pnlStripe2.TabIndex = 0;
            // 
            // pnlCardAttendance
            // 
            this.pnlCardAttendance.BackColor = System.Drawing.Color.White;
            this.pnlCardAttendance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardAttendance.Controls.Add(this.btnAttendance);
            this.pnlCardAttendance.Controls.Add(this.lblDesc3);
            this.pnlCardAttendance.Controls.Add(this.lblSubtitle3);
            this.pnlCardAttendance.Controls.Add(this.lblTitle3);
            this.pnlCardAttendance.Controls.Add(this.pnlStripe3);
            this.pnlCardAttendance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardAttendance.Location = new System.Drawing.Point(23, 30);
            this.pnlCardAttendance.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCardAttendance.Name = "pnlCardAttendance";
            this.pnlCardAttendance.Size = new System.Drawing.Size(334, 410);
            this.pnlCardAttendance.TabIndex = 2;
            // 
            // btnAttendance
            // 
            this.btnAttendance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.btnAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAttendance.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAttendance.FlatAppearance.BorderSize = 0;
            this.btnAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttendance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnAttendance.ForeColor = System.Drawing.Color.White;
            this.btnAttendance.Location = new System.Drawing.Point(0, 364);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(332, 44);
            this.btnAttendance.TabIndex = 4;
            this.btnAttendance.Text = "دخول سجلات الحضور";
            this.btnAttendance.UseVisualStyleBackColor = false;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            // 
            // lblDesc3
            // 
            this.lblDesc3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDesc3.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.lblDesc3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDesc3.Location = new System.Drawing.Point(15, 95);
            this.lblDesc3.Name = "lblDesc3";
            this.lblDesc3.Size = new System.Drawing.Size(302, 250);
            this.lblDesc3.TabIndex = 3;
            this.lblDesc3.Text = "• سحب حركات البصمة واستبعاد الحركات المكررة.\r\n\r\n• مطابقة دورات الدوام (حضور / انص" +
    "راف) بنظام FIFO.\r\n\r\n• احتساب ساعات العمل الإجمالية وتصدير التقارير إلى Excel.";
            // 
            // lblSubtitle3
            // 
            this.lblSubtitle3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtitle3.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.lblSubtitle3.Location = new System.Drawing.Point(15, 55);
            this.lblSubtitle3.Name = "lblSubtitle3";
            this.lblSubtitle3.Size = new System.Drawing.Size(302, 20);
            this.lblSubtitle3.TabIndex = 2;
            this.lblSubtitle3.Text = "معالجة الحركات ونظام FIFO الذكي";
            // 
            // lblTitle3
            // 
            this.lblTitle3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle3.Font = new System.Drawing.Font("Tahoma", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle3.Location = new System.Drawing.Point(15, 25);
            this.lblTitle3.Name = "lblTitle3";
            this.lblTitle3.Size = new System.Drawing.Size(302, 26);
            this.lblTitle3.TabIndex = 1;
            this.lblTitle3.Text = "سجلات الحضور والانصراف";
            // 
            // pnlStripe3
            // 
            this.pnlStripe3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.pnlStripe3.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStripe3.Location = new System.Drawing.Point(0, 0);
            this.pnlStripe3.Name = "pnlStripe3";
            this.pnlStripe3.Size = new System.Drawing.Size(332, 6);
            this.pnlStripe3.TabIndex = 0;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(32)))), ((int)(((byte)(47)))));
            this.pnlFooter.Controls.Add(this.lblLicenseStatus);
            this.pnlFooter.Controls.Add(this.lblFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 550);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.pnlFooter.Size = new System.Drawing.Size(1100, 30);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblLicenseStatus
            // 
            this.lblLicenseStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblLicenseStatus.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblLicenseStatus.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLicenseStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(211)))), ((int)(((byte)(153)))));
            this.lblLicenseStatus.Location = new System.Drawing.Point(16, 0);
            this.lblLicenseStatus.Name = "lblLicenseStatus";
            this.lblLicenseStatus.Size = new System.Drawing.Size(350, 30);
            this.lblLicenseStatus.TabIndex = 1;
            this.lblLicenseStatus.Text = "حالة الترخيص: جاري الفحص...";
            this.lblLicenseStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFooter
            // 
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFooter.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblFooter.Location = new System.Drawing.Point(366, 0);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(718, 30);
            this.lblFooter.TabIndex = 0;
            this.lblFooter.Text = "إعداد وتطوير المهندس أسامة السماوي";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1100, 580);
            this.Controls.Add(this.mainGrid);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1020, 580);
            this.Name = "frmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام إدارة ومزامنة أجهزة البصمة المتقدم";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlStatusContainer.ResumeLayout(false);
            this.mainGrid.ResumeLayout(false);
            this.pnlCardConsolidation.ResumeLayout(false);
            this.pnlCardUsers.ResumeLayout(false);
            this.pnlCardAttendance.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlStatusContainer;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.Button btnGeneralSettings;
        private System.Windows.Forms.Button btnQuickConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.TableLayoutPanel mainGrid;
        private System.Windows.Forms.Panel pnlCardConsolidation;
        private System.Windows.Forms.Panel pnlStripe1;
        private System.Windows.Forms.Label lblTitle1;
        private System.Windows.Forms.Label lblSubtitle1;
        private System.Windows.Forms.Label lblDesc1;
        private System.Windows.Forms.Button btnConsolidation;
        private System.Windows.Forms.Panel pnlCardUsers;
        private System.Windows.Forms.Panel pnlStripe2;
        private System.Windows.Forms.Label lblTitle2;
        private System.Windows.Forms.Label lblSubtitle2;
        private System.Windows.Forms.Label lblDesc2;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Panel pnlCardAttendance;
        private System.Windows.Forms.Panel pnlStripe3;
        private System.Windows.Forms.Label lblTitle3;
        private System.Windows.Forms.Label lblSubtitle3;
        private System.Windows.Forms.Label lblDesc3;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Label lblLicenseStatus;
    }
}
