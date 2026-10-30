namespace DF_Manager
{
    partial class frmConsolidation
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
            this.components = new System.ComponentModel.Container();
            this.pnlConsolidationBar = new System.Windows.Forms.Panel();
            this.pnlActionRow = new System.Windows.Forms.Panel();
            this.flpActionButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFetchData = new System.Windows.Forms.Button();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.btnUploadToDevice = new System.Windows.Forms.Button();
            this.btnExportToExcel = new System.Windows.Forms.Button();
            this.btnImportExcel = new System.Windows.Forms.Button();
            this.btnExportDat = new System.Windows.Forms.Button();
            this.btnImportDat = new System.Windows.Forms.Button();
            this.btnClearAttendanceLogs = new System.Windows.Forms.Button();
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.pnlFilterRow = new System.Windows.Forms.Panel();
            this.flpSearch = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.cmbSearchColumn = new System.Windows.Forms.ComboBox();
            this.txtSearchFilter = new System.Windows.Forms.TextBox();
            this.flpFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.chkShowAllUsers = new System.Windows.Forms.CheckBox();
            this.rdoDays = new System.Windows.Forms.RadioButton();
            this.nudDays = new System.Windows.Forms.NumericUpDown();
            this.lblDays = new System.Windows.Forms.Label();
            this.rdoDateRange = new System.Windows.Forms.RadioButton();
            this.dtpFilterFrom = new System.Windows.Forms.DateTimePicker();
            this.lblDateSep = new System.Windows.Forms.Label();
            this.dtpFilterTo = new System.Windows.Forms.DateTimePicker();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlConsolidationBar.SuspendLayout();
            this.pnlActionRow.SuspendLayout();
            this.flpActionButtons.SuspendLayout();
            this.pnlFilterRow.SuspendLayout();
            this.flpSearch.SuspendLayout();
            this.flpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlConsolidationBar
            // 
            this.pnlConsolidationBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlConsolidationBar.Controls.Add(this.pnlActionRow);
            this.pnlConsolidationBar.Controls.Add(this.pnlFilterRow);
            this.pnlConsolidationBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlConsolidationBar.Location = new System.Drawing.Point(0, 56);
            this.pnlConsolidationBar.Name = "pnlConsolidationBar";
            this.pnlConsolidationBar.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.pnlConsolidationBar.Size = new System.Drawing.Size(1200, 96);
            this.pnlConsolidationBar.TabIndex = 4;
            // 
            // pnlActionRow
            // 
            this.pnlActionRow.Controls.Add(this.flpActionButtons);
            this.pnlActionRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActionRow.Location = new System.Drawing.Point(10, 48);
            this.pnlActionRow.Name = "pnlActionRow";
            this.pnlActionRow.Size = new System.Drawing.Size(1180, 44);
            this.pnlActionRow.TabIndex = 1;
            // 
            // flpActionButtons
            // 
            this.flpActionButtons.AutoScroll = true;
            this.flpActionButtons.Controls.Add(this.btnFetchData);
            this.flpActionButtons.Controls.Add(this.btnSelectAll);
            this.flpActionButtons.Controls.Add(this.btnUploadToDevice);
            this.flpActionButtons.Controls.Add(this.btnExportToExcel);
            this.flpActionButtons.Controls.Add(this.btnImportExcel);
            this.flpActionButtons.Controls.Add(this.btnExportDat);
            this.flpActionButtons.Controls.Add(this.btnImportDat);
            this.flpActionButtons.Controls.Add(this.btnClearAttendanceLogs);
            this.flpActionButtons.Controls.Add(this.btnDeleteSelected);
            this.flpActionButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActionButtons.Location = new System.Drawing.Point(0, 0);
            this.flpActionButtons.Name = "flpActionButtons";
            this.flpActionButtons.Size = new System.Drawing.Size(1180, 44);
            this.flpActionButtons.TabIndex = 0;
            this.flpActionButtons.WrapContents = false;
            // 
            // btnFetchData
            // 
            this.btnFetchData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnFetchData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFetchData.FlatAppearance.BorderSize = 0;
            this.btnFetchData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFetchData.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnFetchData.ForeColor = System.Drawing.Color.White;
            this.btnFetchData.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFetchData.Location = new System.Drawing.Point(1072, 4);
            this.btnFetchData.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnFetchData.Name = "btnFetchData";
            this.btnFetchData.Size = new System.Drawing.Size(105, 34);
            this.btnFetchData.TabIndex = 0;
            this.btnFetchData.Text = "تحديث";
            this.btnFetchData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnFetchData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.toolTip.SetToolTip(this.btnFetchData, "قراءة مستخدمي وبصمات الجهاز وفق الفلاتر المحددة");
            this.btnFetchData.UseVisualStyleBackColor = false;
            this.btnFetchData.Click += new System.EventHandler(this.btnFetchData_Click);
            // 
            // btnSelectAll
            // 
            this.btnSelectAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnSelectAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectAll.FlatAppearance.BorderSize = 0;
            this.btnSelectAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectAll.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnSelectAll.ForeColor = System.Drawing.Color.White;
            this.btnSelectAll.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSelectAll.Location = new System.Drawing.Point(959, 4);
            this.btnSelectAll.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(107, 34);
            this.btnSelectAll.TabIndex = 1;
            this.btnSelectAll.Text = "تحديد الكل";
            this.btnSelectAll.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSelectAll.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.toolTip.SetToolTip(this.btnSelectAll, "تحديد أو إلغاء تحديد كافة السجلات المعروضة");
            this.btnSelectAll.UseVisualStyleBackColor = false;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            // 
            // btnUploadToDevice
            // 
            this.btnUploadToDevice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnUploadToDevice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUploadToDevice.FlatAppearance.BorderSize = 0;
            this.btnUploadToDevice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadToDevice.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnUploadToDevice.ForeColor = System.Drawing.Color.White;
            this.btnUploadToDevice.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUploadToDevice.Location = new System.Drawing.Point(825, 4);
            this.btnUploadToDevice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnUploadToDevice.Name = "btnUploadToDevice";
            this.btnUploadToDevice.Size = new System.Drawing.Size(128, 34);
            this.btnUploadToDevice.TabIndex = 2;
            this.btnUploadToDevice.Text = "إرسال للجهاز";
            this.btnUploadToDevice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUploadToDevice.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.toolTip.SetToolTip(this.btnUploadToDevice, "إرسال قوالب البصمات للمحددين إلى ذاكرة جهاز البصمة مع كشف التعارضات");
            this.btnUploadToDevice.UseVisualStyleBackColor = false;
            this.btnUploadToDevice.Click += new System.EventHandler(this.btnUploadToDevice_Click);
            // 
            // btnExportToExcel
            // 
            this.btnExportToExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnExportToExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportToExcel.FlatAppearance.BorderSize = 0;
            this.btnExportToExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportToExcel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportToExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportToExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportToExcel.Location = new System.Drawing.Point(697, 4);
            this.btnExportToExcel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnExportToExcel.Name = "btnExportToExcel";
            this.btnExportToExcel.Size = new System.Drawing.Size(122, 34);
            this.btnExportToExcel.TabIndex = 3;
            this.btnExportToExcel.Text = "تصدير Excel";
            this.btnExportToExcel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExportToExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.toolTip.SetToolTip(this.btnExportToExcel, "تصدير الموظفين المحددين وقوالب بصماتهم إلى ملف Excel");
            this.btnExportToExcel.UseVisualStyleBackColor = false;
            this.btnExportToExcel.Click += new System.EventHandler(this.btnExportToExcel_Click);
            // 
            // btnImportExcel
            // 
            this.btnImportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnImportExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImportExcel.FlatAppearance.BorderSize = 0;
            this.btnImportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportExcel.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnImportExcel.ForeColor = System.Drawing.Color.White;
            this.btnImportExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnImportExcel.Location = new System.Drawing.Point(569, 4);
            this.btnImportExcel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnImportExcel.Name = "btnImportExcel";
            this.btnImportExcel.Size = new System.Drawing.Size(122, 34);
            this.btnImportExcel.TabIndex = 4;
            this.btnImportExcel.Text = "استيراد Excel";
            this.btnImportExcel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImportExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.toolTip.SetToolTip(this.btnImportExcel, "استيراد بيانات وقوالب البصمات من ملف Excel مسبق التصدير");
            this.btnImportExcel.UseVisualStyleBackColor = false;
            this.btnImportExcel.Click += new System.EventHandler(this.btnImportExcel_Click);
            // 
            // 
            // btnExportDat
            // 
            this.btnExportDat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.btnExportDat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportDat.FlatAppearance.BorderSize = 0;
            this.btnExportDat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportDat.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportDat.ForeColor = System.Drawing.Color.White;
            this.btnExportDat.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportDat.Location = new System.Drawing.Point(404, 4);
            this.btnExportDat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnExportDat.Name = "btnExportDat";
            this.btnExportDat.Size = new System.Drawing.Size(185, 34);
            this.btnExportDat.TabIndex = 5;
            this.btnExportDat.Text = "تصدير بيانات البصمة (DAT)";
            this.btnExportDat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExportDat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.toolTip.SetToolTip(this.btnExportDat, "حفظ وتصدير بيانات قوالب بصمات الأصابع للموظفين المحددين في ملف DAT احتياطي");
            this.btnExportDat.UseVisualStyleBackColor = false;
            this.btnExportDat.Click += new System.EventHandler(this.btnExportDat_Click);
            // 
            // btnImportDat
            // 
            this.btnImportDat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.btnImportDat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImportDat.FlatAppearance.BorderSize = 0;
            this.btnImportDat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportDat.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnImportDat.ForeColor = System.Drawing.Color.White;
            this.btnImportDat.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnImportDat.Location = new System.Drawing.Point(213, 4);
            this.btnImportDat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnImportDat.Name = "btnImportDat";
            this.btnImportDat.Size = new System.Drawing.Size(185, 34);
            this.btnImportDat.TabIndex = 6;
            this.btnImportDat.Text = "استيراد بيانات البصمة (DAT)";
            this.btnImportDat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImportDat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.toolTip.SetToolTip(this.btnImportDat, "استيراد بيانات قوالب بصمات الأصابع من ملف DAT احتياطي إلى البرنامج");
            this.btnImportDat.UseVisualStyleBackColor = false;
            this.btnImportDat.Click += new System.EventHandler(this.btnImportDat_Click);
            // 
            // btnClearAttendanceLogs
            // 
            this.btnClearAttendanceLogs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnClearAttendanceLogs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearAttendanceLogs.FlatAppearance.BorderSize = 0;
            this.btnClearAttendanceLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAttendanceLogs.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearAttendanceLogs.ForeColor = System.Drawing.Color.White;
            this.btnClearAttendanceLogs.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClearAttendanceLogs.Location = new System.Drawing.Point(213, 4);
            this.btnClearAttendanceLogs.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClearAttendanceLogs.Name = "btnClearAttendanceLogs";
            this.btnClearAttendanceLogs.Size = new System.Drawing.Size(185, 34);
            this.btnClearAttendanceLogs.TabIndex = 7;
            this.btnClearAttendanceLogs.Text = "حذف حركات الدخول والخروج";
            this.btnClearAttendanceLogs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClearAttendanceLogs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.toolTip.SetToolTip(this.btnClearAttendanceLogs, "مسح وحذف كامل سجلات وحركات بصمات الدخول والخروج من ذاكرة جهاز البصمة وتصفيرها");
            this.btnClearAttendanceLogs.UseVisualStyleBackColor = false;
            this.btnClearAttendanceLogs.Click += new System.EventHandler(this.btnClearAttendanceLogs_Click);
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeleteSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSelected.FlatAppearance.BorderSize = 0;
            this.btnDeleteSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSelected.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteSelected.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSelected.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDeleteSelected.Location = new System.Drawing.Point(52, 4);
            this.btnDeleteSelected.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new System.Drawing.Size(155, 34);
            this.btnDeleteSelected.TabIndex = 8;
            this.btnDeleteSelected.Text = "حذف المحدد من الجهاز";
            this.btnDeleteSelected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDeleteSelected.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.toolTip.SetToolTip(this.btnDeleteSelected, "حذف الموظفين المحددين في الجدول من ذاكرة جهاز البصمة");
            this.btnDeleteSelected.UseVisualStyleBackColor = false;
            this.btnDeleteSelected.Click += new System.EventHandler(this.btnDeleteSelected_Click);
            // 
            // pnlFilterRow
            // 
            this.pnlFilterRow.Controls.Add(this.flpSearch);
            this.pnlFilterRow.Controls.Add(this.flpFilters);
            this.pnlFilterRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterRow.Location = new System.Drawing.Point(10, 4);
            this.pnlFilterRow.Name = "pnlFilterRow";
            this.pnlFilterRow.Size = new System.Drawing.Size(1180, 44);
            this.pnlFilterRow.TabIndex = 0;
            // 
            // flpSearch
            // 
            this.flpSearch.Controls.Add(this.lblSearchBy);
            this.flpSearch.Controls.Add(this.cmbSearchColumn);
            this.flpSearch.Controls.Add(this.txtSearchFilter);
            this.flpSearch.Dock = System.Windows.Forms.DockStyle.Left;
            this.flpSearch.Location = new System.Drawing.Point(0, 0);
            this.flpSearch.Name = "flpSearch";
            this.flpSearch.Size = new System.Drawing.Size(430, 44);
            this.flpSearch.TabIndex = 1;
            this.flpSearch.WrapContents = false;
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblSearchBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSearchBy.Location = new System.Drawing.Point(367, 12);
            this.lblSearchBy.Margin = new System.Windows.Forms.Padding(3, 12, 3, 0);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Size = new System.Drawing.Size(60, 14);
            this.lblSearchBy.TabIndex = 0;
            this.lblSearchBy.Text = "بحث في:";
            // 
            // cmbSearchColumn
            // 
            this.cmbSearchColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchColumn.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cmbSearchColumn.FormattingEnabled = true;
            this.cmbSearchColumn.Items.AddRange(new object[] {
            "كافة الأعمدة",
            "الرقم الوظيفي",
            "الاسم على الجهاز",
            "الاسم في HR",
            "الصلاحية",
            "رقم البطاقة",
            "عدد البصمات",
            "مدة عدم النشاط"});
            this.cmbSearchColumn.Location = new System.Drawing.Point(211, 8);
            this.cmbSearchColumn.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.cmbSearchColumn.Name = "cmbSearchColumn";
            this.cmbSearchColumn.Size = new System.Drawing.Size(150, 22);
            this.cmbSearchColumn.TabIndex = 1;
            this.cmbSearchColumn.SelectedIndexChanged += new System.EventHandler(this.cmbSearchColumn_SelectedIndexChanged);
            // 
            // txtSearchFilter
            // 
            this.txtSearchFilter.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.txtSearchFilter.Location = new System.Drawing.Point(8, 7);
            this.txtSearchFilter.Margin = new System.Windows.Forms.Padding(3, 7, 3, 0);
            this.txtSearchFilter.Name = "txtSearchFilter";
            this.txtSearchFilter.Size = new System.Drawing.Size(197, 23);
            this.txtSearchFilter.TabIndex = 2;
            this.txtSearchFilter.TextChanged += new System.EventHandler(this.txtSearchFilter_TextChanged);
            // 
            // flpFilters
            // 
            this.flpFilters.Controls.Add(this.chkShowAllUsers);
            this.flpFilters.Controls.Add(this.rdoDays);
            this.flpFilters.Controls.Add(this.nudDays);
            this.flpFilters.Controls.Add(this.lblDays);
            this.flpFilters.Controls.Add(this.rdoDateRange);
            this.flpFilters.Controls.Add(this.dtpFilterFrom);
            this.flpFilters.Controls.Add(this.lblDateSep);
            this.flpFilters.Controls.Add(this.dtpFilterTo);
            this.flpFilters.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpFilters.Location = new System.Drawing.Point(436, 0);
            this.flpFilters.Name = "flpFilters";
            this.flpFilters.Size = new System.Drawing.Size(744, 44);
            this.flpFilters.TabIndex = 0;
            this.flpFilters.WrapContents = false;
            // 
            // chkShowAllUsers
            // 
            this.chkShowAllUsers.AutoSize = true;
            this.chkShowAllUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkShowAllUsers.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.chkShowAllUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkShowAllUsers.Location = new System.Drawing.Point(604, 11);
            this.chkShowAllUsers.Margin = new System.Windows.Forms.Padding(3, 11, 4, 0);
            this.chkShowAllUsers.Name = "chkShowAllUsers";
            this.chkShowAllUsers.Size = new System.Drawing.Size(137, 18);
            this.chkShowAllUsers.TabIndex = 0;
            this.chkShowAllUsers.Text = "عرض كافة المستخدمين";
            this.chkShowAllUsers.UseVisualStyleBackColor = true;
            this.chkShowAllUsers.CheckedChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // rdoDays
            // 
            this.rdoDays.AutoSize = true;
            this.rdoDays.Checked = true;
            this.rdoDays.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoDays.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.rdoDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.rdoDays.Location = new System.Drawing.Point(509, 11);
            this.rdoDays.Margin = new System.Windows.Forms.Padding(8, 11, 2, 0);
            this.rdoDays.Name = "rdoDays";
            this.rdoDays.Size = new System.Drawing.Size(85, 18);
            this.rdoDays.TabIndex = 1;
            this.rdoDays.TabStop = true;
            this.rdoDays.Text = "خامل لآخر:";
            this.rdoDays.UseVisualStyleBackColor = true;
            this.rdoDays.CheckedChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // nudDays
            // 
            this.nudDays.Font = new System.Drawing.Font("Tahoma", 9F);
            this.nudDays.Location = new System.Drawing.Point(445, 8);
            this.nudDays.Margin = new System.Windows.Forms.Padding(2, 8, 2, 0);
            this.nudDays.Maximum = new decimal(new int[] {
            3650,
            0,
            0,
            0});
            this.nudDays.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDays.Name = "nudDays";
            this.nudDays.Size = new System.Drawing.Size(60, 22);
            this.nudDays.TabIndex = 2;
            this.nudDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudDays.Value = new decimal(new int[] {
            300,
            0,
            0,
            0});
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblDays.Location = new System.Drawing.Point(417, 12);
            this.lblDays.Margin = new System.Windows.Forms.Padding(2, 12, 6, 0);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(24, 14);
            this.lblDays.TabIndex = 3;
            this.lblDays.Text = "يوم";
            // 
            // rdoDateRange
            // 
            this.rdoDateRange.AutoSize = true;
            this.rdoDateRange.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoDateRange.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.rdoDateRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.rdoDateRange.Location = new System.Drawing.Point(269, 11);
            this.rdoDateRange.Margin = new System.Windows.Forms.Padding(6, 11, 2, 0);
            this.rdoDateRange.Name = "rdoDateRange";
            this.rdoDateRange.Size = new System.Drawing.Size(142, 18);
            this.rdoDateRange.TabIndex = 4;
            this.rdoDateRange.Text = "تاريخ آخر بصمة بين:";
            this.rdoDateRange.UseVisualStyleBackColor = true;
            this.rdoDateRange.CheckedChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // dtpFilterFrom
            // 
            this.dtpFilterFrom.Enabled = false;
            this.dtpFilterFrom.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpFilterFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFilterFrom.Location = new System.Drawing.Point(151, 8);
            this.dtpFilterFrom.Margin = new System.Windows.Forms.Padding(2, 8, 2, 0);
            this.dtpFilterFrom.Name = "dtpFilterFrom";
            this.dtpFilterFrom.Size = new System.Drawing.Size(114, 22);
            this.dtpFilterFrom.TabIndex = 5;
            // 
            // lblDateSep
            // 
            this.lblDateSep.AutoSize = true;
            this.lblDateSep.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblDateSep.Location = new System.Drawing.Point(120, 12);
            this.lblDateSep.Margin = new System.Windows.Forms.Padding(2, 12, 2, 0);
            this.lblDateSep.Name = "lblDateSep";
            this.lblDateSep.Size = new System.Drawing.Size(27, 14);
            this.lblDateSep.TabIndex = 6;
            this.lblDateSep.Text = "إلى:";
            // 
            // dtpFilterTo
            // 
            this.dtpFilterTo.Enabled = false;
            this.dtpFilterTo.Font = new System.Drawing.Font("Tahoma", 9F);
            this.dtpFilterTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFilterTo.Location = new System.Drawing.Point(2, 8);
            this.dtpFilterTo.Margin = new System.Windows.Forms.Padding(2, 8, 2, 0);
            this.dtpFilterTo.Name = "dtpFilterTo";
            this.dtpFilterTo.Size = new System.Drawing.Size(114, 22);
            this.dtpFilterTo.TabIndex = 7;
            // 
            // frmConsolidation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.pnlConsolidationBar);
            this.Name = "frmConsolidation";
            this.Text = "إدارة قوالب البصمات والمستخدمين";
            this.Load += new System.EventHandler(this.frmConsolidation_Load);
            this.Controls.SetChildIndex(this.pnlConsolidationBar, 0);
            this.pnlConsolidationBar.ResumeLayout(false);
            this.pnlActionRow.ResumeLayout(false);
            this.flpActionButtons.ResumeLayout(false);
            this.pnlFilterRow.ResumeLayout(false);
            this.flpSearch.ResumeLayout(false);
            this.flpSearch.PerformLayout();
            this.flpFilters.ResumeLayout(false);
            this.flpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlConsolidationBar;
        private System.Windows.Forms.Panel pnlFilterRow;
        private System.Windows.Forms.Panel pnlActionRow;
        private System.Windows.Forms.FlowLayoutPanel flpFilters;
        private System.Windows.Forms.CheckBox chkShowAllUsers;
        private System.Windows.Forms.RadioButton rdoDays;
        private System.Windows.Forms.NumericUpDown nudDays;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.RadioButton rdoDateRange;
        private System.Windows.Forms.DateTimePicker dtpFilterFrom;
        private System.Windows.Forms.Label lblDateSep;
        private System.Windows.Forms.DateTimePicker dtpFilterTo;
        private System.Windows.Forms.FlowLayoutPanel flpSearch;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.ComboBox cmbSearchColumn;
        private System.Windows.Forms.TextBox txtSearchFilter;
        private System.Windows.Forms.FlowLayoutPanel flpActionButtons;
        private System.Windows.Forms.Button btnFetchData;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnUploadToDevice;
        private System.Windows.Forms.Button btnExportToExcel;
        private System.Windows.Forms.Button btnImportExcel;
        private System.Windows.Forms.Button btnExportDat;
        private System.Windows.Forms.Button btnImportDat;
        private System.Windows.Forms.Button btnClearAttendanceLogs;
        private System.Windows.Forms.Button btnDeleteSelected;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
