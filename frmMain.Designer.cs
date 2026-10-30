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
            this.lblConnectionStatus = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.mainGrid = new System.Windows.Forms.TableLayoutPanel();
            this.btnConsolidation = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.mainGrid.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlHeader.Controls.Add(this.btnDisconnect);
            this.pnlHeader.Controls.Add(this.btnQuickConnect);
            this.pnlHeader.Controls.Add(this.btnGeneralSettings);
            this.pnlHeader.Controls.Add(this.lblConnectionStatus);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(984, 85);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDisconnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisconnect.FlatAppearance.BorderSize = 0;
            this.btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisconnect.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnDisconnect.Location = new System.Drawing.Point(534, 22);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(110, 42);
            this.btnDisconnect.TabIndex = 4;
            this.btnDisconnect.Text = "قطع الاتصال";
            this.btnDisconnect.UseVisualStyleBackColor = false;
            this.btnDisconnect.Visible = false;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnQuickConnect
            // 
            this.btnQuickConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnQuickConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickConnect.FlatAppearance.BorderSize = 0;
            this.btnQuickConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickConnect.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickConnect.ForeColor = System.Drawing.Color.White;
            this.btnQuickConnect.Location = new System.Drawing.Point(654, 22);
            this.btnQuickConnect.Name = "btnQuickConnect";
            this.btnQuickConnect.Size = new System.Drawing.Size(130, 42);
            this.btnQuickConnect.TabIndex = 3;
            this.btnQuickConnect.Text = "⚡ الاتصال بالجهاز";
            this.btnQuickConnect.UseVisualStyleBackColor = false;
            this.btnQuickConnect.Click += new System.EventHandler(this.btnQuickConnect_Click);
            // 
            // btnGeneralSettings
            // 
            this.btnGeneralSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnGeneralSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeneralSettings.FlatAppearance.BorderSize = 0;
            this.btnGeneralSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeneralSettings.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGeneralSettings.ForeColor = System.Drawing.Color.White;
            this.btnGeneralSettings.Location = new System.Drawing.Point(794, 22);
            this.btnGeneralSettings.Name = "btnGeneralSettings";
            this.btnGeneralSettings.Size = new System.Drawing.Size(160, 42);
            this.btnGeneralSettings.TabIndex = 2;
            this.btnGeneralSettings.Text = "⚙ إعدادات النظام";
            this.btnGeneralSettings.UseVisualStyleBackColor = false;
            this.btnGeneralSettings.Click += new System.EventHandler(this.btnGeneralSettings_Click);
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.AutoSize = true;
            this.lblConnectionStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblConnectionStatus.Location = new System.Drawing.Point(25, 48);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(193, 19);
            this.lblConnectionStatus.TabIndex = 1;
            this.lblConnectionStatus.Text = "حالة الاتصال: غير متصل بجهاز البصمة";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(25, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(344, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "DF_Manager - نظام إدارة أجهزة البصمة";
            // 
            // mainGrid
            // 
            this.mainGrid.ColumnCount = 3;
            this.mainGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.mainGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.mainGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.mainGrid.Controls.Add(this.btnConsolidation, 0, 0);
            this.mainGrid.Controls.Add(this.btnRestore, 1, 0);
            this.mainGrid.Controls.Add(this.btnAttendance, 2, 0);
            this.mainGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainGrid.Location = new System.Drawing.Point(0, 85);
            this.mainGrid.Name = "mainGrid";
            this.mainGrid.Padding = new System.Windows.Forms.Padding(30);
            this.mainGrid.RowCount = 1;
            this.mainGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainGrid.Size = new System.Drawing.Size(984, 476);
            this.mainGrid.TabIndex = 1;
            // 
            // btnConsolidation
            // 
            this.btnConsolidation.BackColor = System.Drawing.Color.White;
            this.btnConsolidation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsolidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConsolidation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(224)))), ((int)(((byte)(230)))));
            this.btnConsolidation.FlatAppearance.BorderSize = 2;
            this.btnConsolidation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsolidation.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnConsolidation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnConsolidation.Location = new System.Drawing.Point(650, 33);
            this.btnConsolidation.Margin = new System.Windows.Forms.Padding(15);
            this.btnConsolidation.Name = "btnConsolidation";
            this.btnConsolidation.Size = new System.Drawing.Size(271, 410);
            this.btnConsolidation.TabIndex = 0;
            this.btnConsolidation.Text = "1. إدارة ونقل قوالب البصمات\r\n\r\nسحب قوالب البصمات، تصديرها واستيرادها عبر ملفات Excel، نقل البصمات بين الأجهزة، وحذف البصمات غير المستخدمة لتفريغ ذاكرة الجهاز.";
            this.btnConsolidation.UseVisualStyleBackColor = false;
            this.btnConsolidation.Click += new System.EventHandler(this.btnConsolidation_Click);
            // 
            // btnRestore
            // 
            this.btnRestore.BackColor = System.Drawing.Color.White;
            this.btnRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRestore.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(224)))), ((int)(((byte)(230)))));
            this.btnRestore.FlatAppearance.BorderSize = 2;
            this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestore.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRestore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnRestore.Location = new System.Drawing.Point(347, 33);
            this.btnRestore.Margin = new System.Windows.Forms.Padding(15);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(271, 410);
            this.btnRestore.TabIndex = 1;
            this.btnRestore.Text = "2. إدارة مستخدمي جهاز البصمة\r\n\r\nإضافة موظفين جدد إلى جهاز البصمة، تعديل بياناتهم وصلاحياتهم وأرقام البطاقات وكلمات المرور، وحذف أو تعطيل الحسابات.";
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // btnAttendance
            // 
            this.btnAttendance.BackColor = System.Drawing.Color.White;
            this.btnAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAttendance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAttendance.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(224)))), ((int)(((byte)(230)))));
            this.btnAttendance.FlatAppearance.BorderSize = 2;
            this.btnAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttendance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnAttendance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnAttendance.Location = new System.Drawing.Point(33, 33);
            this.btnAttendance.Margin = new System.Windows.Forms.Padding(15);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(274, 410);
            this.btnAttendance.TabIndex = 2;
            this.btnAttendance.Text = "3. سجلات وتقارير الحضور والانصراف\r\n\r\nسحب حركات البصمة من ذاكرة الجهاز، استعراض وتتبع أوقات الدخول والخروج اليومية للموظفين، واحتساب ساعات العمل وتصديرها.";
            this.btnAttendance.UseVisualStyleBackColor = false;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.mainGrid);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.Name = "frmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DF_Manager - نظام إدارة أجهزة البصمة";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.mainGrid.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblConnectionStatus;
        private System.Windows.Forms.Button btnGeneralSettings;
        private System.Windows.Forms.Button btnQuickConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.TableLayoutPanel mainGrid;
        private System.Windows.Forms.Button btnConsolidation;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnAttendance;
    }
}