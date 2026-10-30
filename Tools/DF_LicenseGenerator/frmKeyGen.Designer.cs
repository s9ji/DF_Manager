namespace DF_LicenseGenerator
{
    partial class frmKeyGen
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

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.btnSaveFile = new System.Windows.Forms.Button();
            this.btnCopyKey = new System.Windows.Forms.Button();
            this.txtGeneratedKey = new System.Windows.Forms.TextBox();
            this.lblOutput = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.nudDays = new System.Windows.Forms.NumericUpDown();
            this.lblDays = new System.Windows.Forms.Label();
            this.rdoTrial = new System.Windows.Forms.RadioButton();
            this.rdoPerpetual = new System.Windows.Forms.RadioButton();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtMachineId = new System.Windows.Forms.TextBox();
            this.lblMachineId = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlHeader.Size = new System.Drawing.Size(600, 75);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Tahoma", 8.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSub.Location = new System.Drawing.Point(120, 44);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(460, 14);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "أداة المطور الحصرية لتوليد وتوقيع تراخيص نظام أجهزة البصمة بالتشفير الرقمي RSA 2048";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(340, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(240, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "مولد تراخيص نظام إدارة البصمة";
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlBody.Controls.Add(this.btnSaveFile);
            this.pnlBody.Controls.Add(this.btnCopyKey);
            this.pnlBody.Controls.Add(this.txtGeneratedKey);
            this.pnlBody.Controls.Add(this.lblOutput);
            this.pnlBody.Controls.Add(this.btnGenerate);
            this.pnlBody.Controls.Add(this.grpOptions);
            this.pnlBody.Controls.Add(this.txtCustomerName);
            this.pnlBody.Controls.Add(this.lblCustomer);
            this.pnlBody.Controls.Add(this.txtMachineId);
            this.pnlBody.Controls.Add(this.lblMachineId);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 75);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.pnlBody.Size = new System.Drawing.Size(600, 485);
            this.pnlBody.TabIndex = 1;
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnSaveFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveFile.FlatAppearance.BorderSize = 0;
            this.btnSaveFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveFile.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveFile.ForeColor = System.Drawing.Color.White;
            this.btnSaveFile.Location = new System.Drawing.Point(24, 432);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Size = new System.Drawing.Size(200, 36);
            this.btnSaveFile.TabIndex = 9;
            this.btnSaveFile.Text = "حفظ كملف (license.lic)";
            this.btnSaveFile.UseVisualStyleBackColor = false;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // btnCopyKey
            // 
            this.btnCopyKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnCopyKey.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyKey.FlatAppearance.BorderSize = 0;
            this.btnCopyKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyKey.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopyKey.ForeColor = System.Drawing.Color.White;
            this.btnCopyKey.Location = new System.Drawing.Point(230, 432);
            this.btnCopyKey.Name = "btnCopyKey";
            this.btnCopyKey.Size = new System.Drawing.Size(180, 36);
            this.btnCopyKey.TabIndex = 8;
            this.btnCopyKey.Text = "نسخ كود الترخيص";
            this.btnCopyKey.UseVisualStyleBackColor = false;
            this.btnCopyKey.Click += new System.EventHandler(this.btnCopyKey_Click);
            // 
            // txtGeneratedKey
            // 
            this.txtGeneratedKey.BackColor = System.Drawing.Color.White;
            this.txtGeneratedKey.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtGeneratedKey.Location = new System.Drawing.Point(24, 320);
            this.txtGeneratedKey.Multiline = true;
            this.txtGeneratedKey.Name = "txtGeneratedKey";
            this.txtGeneratedKey.ReadOnly = true;
            this.txtGeneratedKey.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGeneratedKey.Size = new System.Drawing.Size(552, 100);
            this.txtGeneratedKey.TabIndex = 7;
            // 
            // lblOutput
            // 
            this.lblOutput.AutoSize = true;
            this.lblOutput.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblOutput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblOutput.Location = new System.Drawing.Point(445, 300);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(134, 14);
            this.lblOutput.TabIndex = 6;
            this.lblOutput.Text = "كود الترخيص الناتج:";
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(24, 245);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(552, 42);
            this.btnGenerate.TabIndex = 5;
            this.btnGenerate.Text = "توليد كود وتوقيع الترخيص الرقمي";
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // grpOptions
            // 
            this.grpOptions.BackColor = System.Drawing.Color.White;
            this.grpOptions.Controls.Add(this.nudDays);
            this.grpOptions.Controls.Add(this.lblDays);
            this.grpOptions.Controls.Add(this.rdoTrial);
            this.grpOptions.Controls.Add(this.rdoPerpetual);
            this.grpOptions.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpOptions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpOptions.Location = new System.Drawing.Point(24, 128);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.grpOptions.Size = new System.Drawing.Size(552, 100);
            this.grpOptions.TabIndex = 4;
            this.grpOptions.TabStop = false;
            this.grpOptions.Text = "نوع وصلاحية الترخيص";
            // 
            // nudDays
            // 
            this.nudDays.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.nudDays.Location = new System.Drawing.Point(260, 60);
            this.nudDays.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.nudDays.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDays.Name = "nudDays";
            this.nudDays.Size = new System.Drawing.Size(70, 23);
            this.nudDays.TabIndex = 3;
            this.nudDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudDays.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblDays.Location = new System.Drawing.Point(335, 63);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(67, 14);
            this.lblDays.TabIndex = 2;
            this.lblDays.Text = "عدد الأيام:";
            // 
            // rdoTrial
            // 
            this.rdoTrial.AutoSize = true;
            this.rdoTrial.Checked = true;
            this.rdoTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTrial.Location = new System.Drawing.Point(408, 62);
            this.rdoTrial.Name = "rdoTrial";
            this.rdoTrial.Size = new System.Drawing.Size(126, 18);
            this.rdoTrial.TabIndex = 1;
            this.rdoTrial.TabStop = true;
            this.rdoTrial.Text = "نسخة تجريبية مؤقتة";
            this.rdoTrial.UseVisualStyleBackColor = true;
            this.rdoTrial.CheckedChanged += new System.EventHandler(this.rdoTrial_CheckedChanged);
            // 
            // rdoPerpetual
            // 
            this.rdoPerpetual.AutoSize = true;
            this.rdoPerpetual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPerpetual.Location = new System.Drawing.Point(365, 28);
            this.rdoPerpetual.Name = "rdoPerpetual";
            this.rdoPerpetual.Size = new System.Drawing.Size(169, 18);
            this.rdoPerpetual.TabIndex = 0;
            this.rdoPerpetual.Text = "نسخة مرخصة دائماً مدى الحياة";
            this.rdoPerpetual.UseVisualStyleBackColor = true;
            this.rdoPerpetual.CheckedChanged += new System.EventHandler(this.rdoPerpetual_CheckedChanged);
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.txtCustomerName.Location = new System.Drawing.Point(24, 88);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(420, 23);
            this.txtCustomerName.TabIndex = 3;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCustomer.Location = new System.Drawing.Point(450, 92);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(129, 14);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "اسم المنشأة/العميل:";
            // 
            // txtMachineId
            // 
            this.txtMachineId.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.txtMachineId.Location = new System.Drawing.Point(24, 46);
            this.txtMachineId.Name = "txtMachineId";
            this.txtMachineId.Size = new System.Drawing.Size(420, 25);
            this.txtMachineId.TabIndex = 1;
            this.txtMachineId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblMachineId
            // 
            this.lblMachineId.AutoSize = true;
            this.lblMachineId.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblMachineId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMachineId.Location = new System.Drawing.Point(450, 50);
            this.lblMachineId.Name = "lblMachineId";
            this.lblMachineId.Size = new System.Drawing.Size(130, 14);
            this.lblMachineId.TabIndex = 0;
            this.lblMachineId.Text = "كود الجهاز (Machine ID):";
            // 
            // frmKeyGen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(600, 560);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmKeyGen";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مولد تراخيص نظام إدارة البصمة - خاص بالمطور";
            this.Load += new System.EventHandler(this.frmKeyGen_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TextBox txtMachineId;
        private System.Windows.Forms.Label lblMachineId;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.GroupBox grpOptions;
        private System.Windows.Forms.RadioButton rdoPerpetual;
        private System.Windows.Forms.RadioButton rdoTrial;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown nudDays;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.TextBox txtGeneratedKey;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Button btnSaveFile;
        private System.Windows.Forms.Button btnCopyKey;
    }
}
