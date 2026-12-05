namespace DF_Manager
{
    partial class frmAttendanceReports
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
            this.pnlReportBar = new System.Windows.Forms.Panel();
            this.grpFilters = new System.Windows.Forms.GroupBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnExportLogs = new System.Windows.Forms.Button();
            this.btnImportLogs = new System.Windows.Forms.Button();
            this.btnProcess = new System.Windows.Forms.Button();
            this.txtReportSearch = new System.Windows.Forms.TextBox();
            this.lblReportSearch = new System.Windows.Forms.Label();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.lblReportType = new System.Windows.Forms.Label();
            this.lblDuplicateUnit = new System.Windows.Forms.Label();
            this.nudDuplicateMinutes = new System.Windows.Forms.NumericUpDown();
            this.lblDuplicate = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.pnlReportBar.SuspendLayout();
            this.grpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuplicateMinutes)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlReportBar
            // 
            this.pnlReportBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlReportBar.Controls.Add(this.grpFilters);
            this.pnlReportBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReportBar.Location = new System.Drawing.Point(0, 56);
            this.pnlReportBar.Name = "pnlReportBar";
            this.pnlReportBar.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.pnlReportBar.Size = new System.Drawing.Size(1200, 148);
            this.pnlReportBar.TabIndex = 4;
            // 
            // grpFilters
            // 
            this.grpFilters.BackColor = System.Drawing.Color.White;
            this.grpFilters.Controls.Add(this.btnExport);
            this.grpFilters.Controls.Add(this.btnExportLogs);
            this.grpFilters.Controls.Add(this.btnImportLogs);
            this.grpFilters.Controls.Add(this.btnProcess);
            this.grpFilters.Controls.Add(this.txtReportSearch);
            this.grpFilters.Controls.Add(this.lblReportSearch);
            this.grpFilters.Controls.Add(this.cmbReportType);
            this.grpFilters.Controls.Add(this.lblReportType);
            this.grpFilters.Controls.Add(this.lblDuplicateUnit);
            this.grpFilters.Controls.Add(this.nudDuplicateMinutes);
            this.grpFilters.Controls.Add(this.lblDuplicate);
            this.grpFilters.Controls.Add(this.dtpToDate);
            this.grpFilters.Controls.Add(this.lblToDate);
            this.grpFilters.Controls.Add(this.dtpFromDate);
            this.grpFilters.Controls.Add(this.lblFromDate);
            this.grpFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpFilters.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpFilters.Location = new System.Drawing.Point(12, 6);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(1176, 136);
            this.grpFilters.TabIndex = 0;
            this.grpFilters.TabStop = false;
            this.grpFilters.Text = "خيارات معالجة وتقارير الحضور والانصراف";
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExport.Location = new System.Drawing.Point(185, 92);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(160, 32);
            this.btnExport.TabIndex = 14;
            this.btnExport.Text = "تصدير إلى Excel";
            this.btnExport.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnExportLogs
            // 
            this.btnExportLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnExportLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportLogs.FlatAppearance.BorderSize = 0;
            this.btnExportLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportLogs.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportLogs.ForeColor = System.Drawing.Color.White;
            this.btnExportLogs.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportLogs.Location = new System.Drawing.Point(16, 92);
            this.btnExportLogs.Name = "btnExportLogs";
            this.btnExportLogs.Size = new System.Drawing.Size(160, 32);
            this.btnExportLogs.TabIndex = 13;
            this.btnExportLogs.Text = "تصدير حركات (DAT)";
            this.btnExportLogs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExportLogs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExportLogs.UseVisualStyleBackColor = false;
            this.btnExportLogs.Click += new System.EventHandler(this.btnExportLogs_Click);
            // 
            // btnImportLogs
            // 
            this.btnImportLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.btnImportLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImportLogs.FlatAppearance.BorderSize = 0;
            this.btnImportLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportLogs.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnImportLogs.ForeColor = System.Drawing.Color.White;
            this.btnImportLogs.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnImportLogs.Location = new System.Drawing.Point(16, 55);
            this.btnImportLogs.Name = "btnImportLogs";
            this.btnImportLogs.Size = new System.Drawing.Size(160, 32);
            this.btnImportLogs.TabIndex = 12;
            this.btnImportLogs.Text = "استيراد حركات (ملف)";
            this.btnImportLogs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImportLogs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnImportLogs.UseVisualStyleBackColor = false;
            this.btnImportLogs.Click += new System.EventHandler(this.btnImportLogs_Click);
            // 
            // btnProcess
            // 
            this.btnProcess.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnProcess.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProcess.FlatAppearance.BorderSize = 0;
            this.btnProcess.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcess.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnProcess.ForeColor = System.Drawing.Color.White;
            this.btnProcess.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProcess.Location = new System.Drawing.Point(16, 18);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(160, 32);
            this.btnProcess.TabIndex = 11;
            this.btnProcess.Text = "سحب ومعالجة الحضور";
            this.btnProcess.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnProcess.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnProcess.UseVisualStyleBackColor = false;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // txtReportSearch
            // 
            this.txtReportSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReportSearch.Font = new System.Drawing.Font("Tahoma", 9F);
            this.txtReportSearch.Location = new System.Drawing.Point(215, 65);
            this.txtReportSearch.Name = "txtReportSearch";
            this.txtReportSearch.Size = new System.Drawing.Size(255, 22);
            this.txtReportSearch.TabIndex = 10;
            this.txtReportSearch.TextChanged += new System.EventHandler(this.txtReportSearch_TextChanged);
            // 
            // lblReportSearch
            // 
            this.lblReportSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblReportSearch.AutoSize = true;
            this.lblReportSearch.Location = new System.Drawing.Point(475, 69);
            this.lblReportSearch.Name = "lblReportSearch";
            this.lblReportSearch.Size = new System.Drawing.Size(126, 14);
            this.lblReportSearch.TabIndex = 9;
            this.lblReportSearch.Text = "بحث بالرقم أو الاسم:";
            // 
            // cmbReportType
            // 
            this.cmbReportType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cmbReportType.FormattingEnabled = true;
            this.cmbReportType.Items.AddRange(new object[] {
            "تقرير الحضور والانصراف المجمع (دخول / خروج)",
            "سجل حركات البصمة التفصيلي (الخام)"});
            this.cmbReportType.Location = new System.Drawing.Point(620, 65);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(255, 22);
            this.cmbReportType.TabIndex = 8;
            this.cmbReportType.SelectedIndexChanged += new System.EventHandler(this.cmbReportType_SelectedIndexChanged);
            // 
            // lblReportType
            // 
            this.lblReportType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblReportType.AutoSize = true;
            this.lblReportType.Location = new System.Drawing.Point(880, 69);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(76, 14);
            this.lblReportType.TabIndex = 7;
            this.lblReportType.Text = "نوع التقرير:";
            // 
            // lblDuplicateUnit
            // 
            this.lblDuplicateUnit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDuplicateUnit.AutoSize = true;
            this.lblDuplicateUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDuplicateUnit.Location = new System.Drawing.Point(215, 31);
            this.lblDuplicateUnit.Name = "lblDuplicateUnit";
            this.lblDuplicateUnit.Size = new System.Drawing.Size(38, 14);
            this.lblDuplicateUnit.TabIndex = 6;
            this.lblDuplicateUnit.Text = "دقائق";
            // 
            // nudDuplicateMinutes
            // 
            this.nudDuplicateMinutes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudDuplicateMinutes.Font = new System.Drawing.Font("Tahoma", 9F);
            this.nudDuplicateMinutes.Location = new System.Drawing.Point(260, 27);
            this.nudDuplicateMinutes.Maximum = new decimal(new int[] {
            180,
            0,
            0,
            0});
            this.nudDuplicateMinutes.Name = "nudDuplicateMinutes";
            this.nudDuplicateMinutes.Size = new System.Drawing.Size(60, 22);
            this.nudDuplicateMinutes.TabIndex = 5;
            this.nudDuplicateMinutes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudDuplicateMinutes.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblDuplicate
            // 
            this.lblDuplicate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDuplicate.AutoSize = true;
            this.lblDuplicate.Location = new System.Drawing.Point(325, 31);
            this.lblDuplicate.Name = "lblDuplicate";
            this.lblDuplicate.Size = new System.Drawing.Size(126, 14);
            this.lblDuplicate.TabIndex = 4;
            this.lblDuplicate.Text = "تجاهل التكرار خلال:";
            // 
            // dtpToDate
            // 
            this.dtpToDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpToDate.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToDate.Location = new System.Drawing.Point(545, 27);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(120, 22);
            this.dtpToDate.TabIndex = 3;
            // 
            // lblToDate
            // 
            this.lblToDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblToDate.AutoSize = true;
            this.lblToDate.Location = new System.Drawing.Point(670, 31);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(59, 14);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "إلى تاريخ:";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFromDate.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFromDate.Location = new System.Drawing.Point(755, 27);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(120, 22);
            this.dtpFromDate.TabIndex = 1;
            // 
            // lblFromDate
            // 
            this.lblFromDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Location = new System.Drawing.Point(880, 31);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(56, 14);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "من تاريخ:";
            // 
            // frmAttendanceReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 630);
            this.Controls.Add(this.pnlReportBar);
            this.Name = "frmAttendanceReports";
            this.Text = "سجلات وتقارير الحضور والانصراف";
            this.Load += new System.EventHandler(this.frmAttendanceReports_Load);
            this.Controls.SetChildIndex(this.pnlReportBar, 0);
            this.pnlReportBar.ResumeLayout(false);
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuplicateMinutes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlReportBar;
        private System.Windows.Forms.GroupBox grpFilters;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Label lblDuplicate;
        private System.Windows.Forms.NumericUpDown nudDuplicateMinutes;
        private System.Windows.Forms.Label lblDuplicateUnit;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.TextBox txtReportSearch;
        private System.Windows.Forms.Label lblReportSearch;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Button btnImportLogs;
        private System.Windows.Forms.Button btnExportLogs;
        private System.Windows.Forms.Button btnExport;
    }
}
