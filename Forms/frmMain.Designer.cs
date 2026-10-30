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
            this.btnConsolidation = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlStatusContainer.SuspendLayout();
            this.mainGrid.SuspendLayout();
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
            this.pnlHeader.Size = new System.Drawing.Size(1084, 85);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDisconnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.btnDisconnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisconnect.FlatAppearance.BorderSize = 0;
            this.btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisconnect.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnDisconnect.ForeColor = System.Drawing.Color.White;
            this.btnDisconnect.Location = new System.Drawing.Point(20, 24);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(115, 36);
            this.btnDisconnect.TabIndex = 4;
            this.btnDisconnect.Text = "قطع الاتصال";
            this.btnDisconnect.UseVisualStyleBackColor = false;
            this.btnDisconnect.Visible = false;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnQuickConnect
            // 
            this.btnQuickConnect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuickConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnQuickConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickConnect.FlatAppearance.BorderSize = 0;
            this.btnQuickConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickConnect.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuickConnect.ForeColor = System.Drawing.Color.White;
            this.btnQuickConnect.Location = new System.Drawing.Point(20, 24);
            this.btnQuickConnect.Name = "btnQuickConnect";
            this.btnQuickConnect.Size = new System.Drawing.Size(140, 36);
            this.btnQuickConnect.TabIndex = 3;
            this.btnQuickConnect.Text = "⚡ اتصال سريع";
            this.btnQuickConnect.UseVisualStyleBackColor = false;
            this.btnQuickConnect.Click += new System.EventHandler(this.btnQuickConnect_Click);
            // 
            // btnGeneralSettings
            // 
            this.btnGeneralSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGeneralSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnGeneralSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeneralSettings.FlatAppearance.BorderSize = 0;
            this.btnGeneralSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeneralSettings.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnGeneralSettings.ForeColor = System.Drawing.Color.White;
            this.btnGeneralSettings.Location = new System.Drawing.Point(170, 24);
            this.btnGeneralSettings.Name = "btnGeneralSettings";
            this.btnGeneralSettings.Size = new System.Drawing.Size(140, 36);
            this.btnGeneralSettings.TabIndex = 2;
            this.btnGeneralSettings.Text = "⚙️ إعدادات النظام";
            this.btnGeneralSettings.UseVisualStyleBackColor = false;
            this.btnGeneralSettings.Click += new System.EventHandler(this.btnGeneralSettings_Click);
            // 
            // pnlStatusContainer
            // 
            this.pnlStatusContainer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlStatusContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlStatusContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStatusContainer.Controls.Add(this.lblConnectionStatus);
            this.pnlStatusContainer.Location = new System.Drawing.Point(325, 24);
            this.pnlStatusContainer.Name = "pnlStatusContainer";
            this.pnlStatusContainer.Size = new System.Drawing.Size(270, 36);
            this.pnlStatusContainer.TabIndex = 1;
            // 
            // lblConnectionStatus
            // 
            this.lblConnectionStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConnectionStatus.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblConnectionStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.lblConnectionStatus.Location = new System.Drawing.Point(0, 0);
            this.lblConnectionStatus.Name = "lblConnectionStatus";
            this.lblConnectionStatus.Size = new System.Drawing.Size(268, 34);
            this.lblConnectionStatus.TabIndex = 0;
            this.lblConnectionStatus.Text = "غير متصل بجهاز البصمة";
            this.lblConnectionStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(680, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(380, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نظام إدارة ومزامنة أجهزة البصمة المتقدم";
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
            this.mainGrid.Padding = new System.Windows.Forms.Padding(25);
            this.mainGrid.RowCount = 1;
            this.mainGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainGrid.Size = new System.Drawing.Size(1084, 467);
            this.mainGrid.TabIndex = 1;
            // 
            // btnConsolidation
            // 
            this.btnConsolidation.BackColor = System.Drawing.Color.White;
            this.btnConsolidation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsolidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConsolidation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnConsolidation.FlatAppearance.BorderSize = 2;
            this.btnConsolidation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsolidation.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnConsolidation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnConsolidation.Location = new System.Drawing.Point(719, 40);
            this.btnConsolidation.Margin = new System.Windows.Forms.Padding(15);
            this.btnConsolidation.Name = "btnConsolidation";
            this.btnConsolidation.Size = new System.Drawing.Size(325, 387);
            this.btnConsolidation.TabIndex = 0;
            this.btnConsolidation.Text = "1. إدارة وتطهير قوالب البصمات\r\n\r\nفحص وفرز المستخدمين الخاملين، سحب قوالب البصمات" +
    " العشرة، تصدير واستيراد ملفات Excel، ونقل البصمات بين الأجهزة وتفريغ الذاكرة.";
            this.btnConsolidation.UseVisualStyleBackColor = false;
            this.btnConsolidation.Click += new System.EventHandler(this.btnConsolidation_Click);
            // 
            // btnRestore
            // 
            this.btnRestore.BackColor = System.Drawing.Color.White;
            this.btnRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRestore.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnRestore.FlatAppearance.BorderSize = 2;
            this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestore.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRestore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnRestore.Location = new System.Drawing.Point(375, 40);
            this.btnRestore.Margin = new System.Windows.Forms.Padding(15);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(314, 387);
            this.btnRestore.TabIndex = 1;
            this.btnRestore.Text = "2. إدارة مستخدمي جهاز البصمة\r\n\r\nإضافة موظفين جدد إلى الجهاز، تعديل بياناتهم وصلا" +
    "حياتهم وأرقام البطاقات وكلمات المرور، تسجيل بصمات الأصابع، وفك قفل الماكينة.";
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // btnAttendance
            // 
            this.btnAttendance.BackColor = System.Drawing.Color.White;
            this.btnAttendance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAttendance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAttendance.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnAttendance.FlatAppearance.BorderSize = 2;
            this.btnAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttendance.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnAttendance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnAttendance.Location = new System.Drawing.Point(40, 40);
            this.btnAttendance.Margin = new System.Windows.Forms.Padding(15);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(305, 387);
            this.btnAttendance.TabIndex = 2;
            this.btnAttendance.Text = "3. تقارير وسجلات الحضور والانصراف\r\n\r\nسحب حركات البصمة من ذاكرة الجهاز، استعراض وف" +
    "رز أوقات الدخول والخروج بنظام FIFO الذكي، واحتساب ساعات العمل وتصديرها.";
            this.btnAttendance.UseVisualStyleBackColor = false;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(32)))), ((int)(((byte)(47)))));
            this.pnlFooter.Controls.Add(this.lblFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 552);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1084, 28);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblFooter
            // 
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFooter.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.lblFooter.Location = new System.Drawing.Point(0, 0);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(1084, 28);
            this.lblFooter.TabIndex = 0;
            this.lblFooter.Text = "إعداد وتطوير المهندس أسامة السماوي";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1084, 580);
            this.Controls.Add(this.mainGrid);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1000, 580);
            this.Name = "frmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DF_Manager - نظام إدارة ومزامنة أجهزة البصمة المتقدم";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlStatusContainer.ResumeLayout(false);
            this.mainGrid.ResumeLayout(false);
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
        private System.Windows.Forms.Button btnConsolidation;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooter;
    }
}
