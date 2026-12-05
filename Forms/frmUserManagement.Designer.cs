namespace DF_Manager
{
    partial class frmUserManagement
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
            this.pnlUserInputs = new System.Windows.Forms.Panel();
            this.grpUserData = new System.Windows.Forms.GroupBox();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.btnLoadUsers = new System.Windows.Forms.Button();
            this.txtUserSearch = new System.Windows.Forms.TextBox();
            this.lblUserSearch = new System.Windows.Forms.Label();
            this.btnClearAdmin = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.btnEnrollFinger = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnUpdateUser = new System.Windows.Forms.Button();
            this.btnSaveUser = new System.Windows.Forms.Button();
            this.chkEnabled = new System.Windows.Forms.CheckBox();
            this.cmbPrivilege = new System.Windows.Forms.ComboBox();
            this.lblPrivilege = new System.Windows.Forms.Label();
            this.txtCardNumber = new System.Windows.Forms.TextBox();
            this.lblCardNumber = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtEnrollNumber = new System.Windows.Forms.TextBox();
            this.lblEnrollNumber = new System.Windows.Forms.Label();
            this.pnlUserInputs.SuspendLayout();
            this.grpUserData.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUserInputs
            // 
            this.pnlUserInputs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlUserInputs.Controls.Add(this.grpUserData);
            this.pnlUserInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUserInputs.Location = new System.Drawing.Point(0, 56);
            this.pnlUserInputs.Name = "pnlUserInputs";
            this.pnlUserInputs.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlUserInputs.Size = new System.Drawing.Size(1200, 165);
            this.pnlUserInputs.TabIndex = 4;
            // 
            // grpUserData
            // 
            this.grpUserData.BackColor = System.Drawing.Color.White;
            this.grpUserData.Controls.Add(this.btnLoadUsers);
            this.grpUserData.Controls.Add(this.lblTotalCount);
            this.grpUserData.Controls.Add(this.txtUserSearch);
            this.grpUserData.Controls.Add(this.lblUserSearch);
            this.grpUserData.Controls.Add(this.btnClearAdmin);
            this.grpUserData.Controls.Add(this.btnDeleteUser);
            this.grpUserData.Controls.Add(this.btnEnrollFinger);
            this.grpUserData.Controls.Add(this.btnClear);
            this.grpUserData.Controls.Add(this.btnUpdateUser);
            this.grpUserData.Controls.Add(this.btnSaveUser);
            this.grpUserData.Controls.Add(this.chkEnabled);
            this.grpUserData.Controls.Add(this.cmbPrivilege);
            this.grpUserData.Controls.Add(this.lblPrivilege);
            this.grpUserData.Controls.Add(this.txtCardNumber);
            this.grpUserData.Controls.Add(this.lblCardNumber);
            this.grpUserData.Controls.Add(this.txtPassword);
            this.grpUserData.Controls.Add(this.lblPassword);
            this.grpUserData.Controls.Add(this.txtName);
            this.grpUserData.Controls.Add(this.lblName);
            this.grpUserData.Controls.Add(this.txtEnrollNumber);
            this.grpUserData.Controls.Add(this.lblEnrollNumber);
            this.grpUserData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpUserData.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpUserData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpUserData.Location = new System.Drawing.Point(12, 8);
            this.grpUserData.Name = "grpUserData";
            this.grpUserData.Size = new System.Drawing.Size(1176, 149);
            this.grpUserData.TabIndex = 0;
            this.grpUserData.TabStop = false;
            this.grpUserData.Text = "بيانات مستخدم جهاز البصمة";
            // 
            // lblEnrollNumber
            // 
            this.lblEnrollNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEnrollNumber.AutoSize = true;
            this.lblEnrollNumber.Location = new System.Drawing.Point(1075, 26);
            this.lblEnrollNumber.Name = "lblEnrollNumber";
            this.lblEnrollNumber.Size = new System.Drawing.Size(92, 14);
            this.lblEnrollNumber.TabIndex = 0;
            this.lblEnrollNumber.Text = "الرقم الوظيفي:";
            // 
            // txtEnrollNumber
            // 
            this.txtEnrollNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEnrollNumber.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.txtEnrollNumber.Location = new System.Drawing.Point(970, 22);
            this.txtEnrollNumber.Name = "txtEnrollNumber";
            this.txtEnrollNumber.Size = new System.Drawing.Size(100, 23);
            this.txtEnrollNumber.TabIndex = 1;
            this.txtEnrollNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblName
            // 
            this.lblName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(915, 26);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(44, 14);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "الاسم:";
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.txtName.Location = new System.Drawing.Point(735, 22);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(175, 23);
            this.txtName.TabIndex = 3;
            // 
            // lblPassword
            // 
            this.lblPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(650, 26);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(76, 14);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "كلمة المرور:";
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPassword.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.txtPassword.Location = new System.Drawing.Point(535, 22);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(110, 23);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblCardNumber
            // 
            this.lblCardNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCardNumber.AutoSize = true;
            this.lblCardNumber.Location = new System.Drawing.Point(1075, 66);
            this.lblCardNumber.Name = "lblCardNumber";
            this.lblCardNumber.Size = new System.Drawing.Size(76, 14);
            this.lblCardNumber.TabIndex = 6;
            this.lblCardNumber.Text = "رقم البطاقة:";
            // 
            // txtCardNumber
            // 
            this.txtCardNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCardNumber.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.txtCardNumber.Location = new System.Drawing.Point(920, 62);
            this.txtCardNumber.Name = "txtCardNumber";
            this.txtCardNumber.Size = new System.Drawing.Size(150, 23);
            this.txtCardNumber.TabIndex = 7;
            this.txtCardNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblPrivilege
            // 
            this.lblPrivilege.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPrivilege.AutoSize = true;
            this.lblPrivilege.Location = new System.Drawing.Point(850, 66);
            this.lblPrivilege.Name = "lblPrivilege";
            this.lblPrivilege.Size = new System.Drawing.Size(60, 14);
            this.lblPrivilege.TabIndex = 8;
            this.lblPrivilege.Text = "الصلاحية:";
            // 
            // cmbPrivilege
            // 
            this.cmbPrivilege.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPrivilege.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrivilege.Font = new System.Drawing.Font("Tahoma", 9F);
            this.cmbPrivilege.FormattingEnabled = true;
            this.cmbPrivilege.Items.AddRange(new object[] {
            "مستخدم عادي",
            "مشرف (Admin)"});
            this.cmbPrivilege.Location = new System.Drawing.Point(700, 62);
            this.cmbPrivilege.Name = "cmbPrivilege";
            this.cmbPrivilege.Size = new System.Drawing.Size(145, 22);
            this.cmbPrivilege.TabIndex = 9;
            // 
            // chkEnabled
            // 
            this.chkEnabled.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkEnabled.AutoSize = true;
            this.chkEnabled.Checked = true;
            this.chkEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEnabled.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkEnabled.Location = new System.Drawing.Point(575, 65);
            this.chkEnabled.Name = "chkEnabled";
            this.chkEnabled.Size = new System.Drawing.Size(95, 18);
            this.chkEnabled.TabIndex = 10;
            this.chkEnabled.Text = "حساب مفعل";
            this.chkEnabled.UseVisualStyleBackColor = true;
            // 
            // btnSaveUser
            // 
            this.btnSaveUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnSaveUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveUser.FlatAppearance.BorderSize = 0;
            this.btnSaveUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveUser.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveUser.ForeColor = System.Drawing.Color.White;
            this.btnSaveUser.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSaveUser.Location = new System.Drawing.Point(312, 18);
            this.btnSaveUser.Name = "btnSaveUser";
            this.btnSaveUser.Size = new System.Drawing.Size(140, 36);
            this.btnSaveUser.TabIndex = 11;
            this.btnSaveUser.Text = "إضافة جديد";
            this.btnSaveUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSaveUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSaveUser.UseVisualStyleBackColor = false;
            this.btnSaveUser.Click += new System.EventHandler(this.btnSaveUser_Click);
            // 
            // btnUpdateUser
            // 
            this.btnUpdateUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnUpdateUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateUser.FlatAppearance.BorderSize = 0;
            this.btnUpdateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateUser.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdateUser.ForeColor = System.Drawing.Color.White;
            this.btnUpdateUser.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUpdateUser.Location = new System.Drawing.Point(162, 18);
            this.btnUpdateUser.Name = "btnUpdateUser";
            this.btnUpdateUser.Size = new System.Drawing.Size(140, 36);
            this.btnUpdateUser.TabIndex = 12;
            this.btnUpdateUser.Text = "تعديل البيانات";
            this.btnUpdateUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpdateUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnUpdateUser.UseVisualStyleBackColor = false;
            this.btnUpdateUser.Click += new System.EventHandler(this.btnUpdateUser_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClear.Location = new System.Drawing.Point(12, 18);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(140, 36);
            this.btnClear.TabIndex = 13;
            this.btnClear.Text = "تفريغ الحقول";
            this.btnClear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClear.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnEnrollFinger
            // 
            this.btnEnrollFinger.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.btnEnrollFinger.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnrollFinger.FlatAppearance.BorderSize = 0;
            this.btnEnrollFinger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnrollFinger.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnrollFinger.ForeColor = System.Drawing.Color.White;
            this.btnEnrollFinger.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEnrollFinger.Location = new System.Drawing.Point(312, 60);
            this.btnEnrollFinger.Name = "btnEnrollFinger";
            this.btnEnrollFinger.Size = new System.Drawing.Size(140, 36);
            this.btnEnrollFinger.TabIndex = 14;
            this.btnEnrollFinger.Text = "تسجيل البصمة";
            this.btnEnrollFinger.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnEnrollFinger.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEnrollFinger.UseVisualStyleBackColor = false;
            this.btnEnrollFinger.Click += new System.EventHandler(this.btnEnrollFinger_Click);
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnDeleteUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteUser.FlatAppearance.BorderSize = 0;
            this.btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUser.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteUser.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUser.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDeleteUser.Location = new System.Drawing.Point(162, 60);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(140, 36);
            this.btnDeleteUser.TabIndex = 15;
            this.btnDeleteUser.Text = "حذف المستخدم";
            this.btnDeleteUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDeleteUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // btnClearAdmin
            // 
            this.btnClearAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(115)))), ((int)(((byte)(22)))));
            this.btnClearAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearAdmin.FlatAppearance.BorderSize = 0;
            this.btnClearAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAdmin.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearAdmin.ForeColor = System.Drawing.Color.White;
            this.btnClearAdmin.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClearAdmin.Location = new System.Drawing.Point(12, 60);
            this.btnClearAdmin.Name = "btnClearAdmin";
            this.btnClearAdmin.Size = new System.Drawing.Size(140, 36);
            this.btnClearAdmin.TabIndex = 16;
            this.btnClearAdmin.Text = "إلغاء المشرف";
            this.btnClearAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClearAdmin.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClearAdmin.UseVisualStyleBackColor = false;
            this.btnClearAdmin.Click += new System.EventHandler(this.btnClearAdmin_Click);
            // 
            // lblUserSearch
            // 
            this.lblUserSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserSearch.AutoSize = true;
            this.lblUserSearch.Location = new System.Drawing.Point(1025, 116);
            this.lblUserSearch.Name = "lblUserSearch";
            this.lblUserSearch.Size = new System.Drawing.Size(126, 14);
            this.lblUserSearch.TabIndex = 17;
            this.lblUserSearch.Text = "بحث بالرقم أو الاسم:";
            // 
            // txtUserSearch
            // 
            this.txtUserSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUserSearch.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.txtUserSearch.Location = new System.Drawing.Point(750, 112);
            this.txtUserSearch.Name = "txtUserSearch";
            this.txtUserSearch.Size = new System.Drawing.Size(265, 23);
            this.txtUserSearch.TabIndex = 18;
            this.txtUserSearch.TextChanged += new System.EventHandler(this.txtUserSearch_TextChanged);
            // 
            // btnLoadUsers
            // 
            this.btnLoadUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLoadUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnLoadUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadUsers.FlatAppearance.BorderSize = 0;
            this.btnLoadUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadUsers.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnLoadUsers.ForeColor = System.Drawing.Color.White;
            this.btnLoadUsers.Location = new System.Drawing.Point(12, 106);
            this.btnLoadUsers.Name = "btnLoadUsers";
            this.btnLoadUsers.Size = new System.Drawing.Size(140, 34);
            this.btnLoadUsers.TabIndex = 20;
            this.btnLoadUsers.Text = "عرض الكل";
            this.btnLoadUsers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnLoadUsers.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLoadUsers.UseVisualStyleBackColor = false;
            this.btnLoadUsers.Click += new System.EventHandler(this.btnLoadUsers_Click);
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.lblTotalCount.Location = new System.Drawing.Point(165, 116);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(193, 14);
            this.lblTotalCount.TabIndex = 19;
            this.lblTotalCount.Text = "إجمالي المستخدمين في الجهاز: 0";
            // 
            // frmUserManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 630);
            this.Controls.Add(this.pnlUserInputs);
            this.Name = "frmUserManagement";
            this.Text = "إدارة مستخدمي جهاز البصمة";
            this.Load += new System.EventHandler(this.frmUserManagement_Load);
            this.Controls.SetChildIndex(this.pnlUserInputs, 0);
            this.pnlUserInputs.ResumeLayout(false);
            this.grpUserData.ResumeLayout(false);
            this.grpUserData.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlUserInputs;
        private System.Windows.Forms.GroupBox grpUserData;
        private System.Windows.Forms.TextBox txtEnrollNumber;
        private System.Windows.Forms.Label lblEnrollNumber;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtCardNumber;
        private System.Windows.Forms.Label lblCardNumber;
        private System.Windows.Forms.ComboBox cmbPrivilege;
        private System.Windows.Forms.Label lblPrivilege;
        private System.Windows.Forms.CheckBox chkEnabled;
        private System.Windows.Forms.Button btnSaveUser;
        private System.Windows.Forms.Button btnUpdateUser;
        private System.Windows.Forms.Button btnEnrollFinger;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Button btnClearAdmin;
        private System.Windows.Forms.TextBox txtUserSearch;
        private System.Windows.Forms.Label lblUserSearch;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Button btnLoadUsers;
    }
}
