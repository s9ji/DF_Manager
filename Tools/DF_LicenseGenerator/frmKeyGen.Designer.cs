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
            this.picHeaderIcon = new System.Windows.Forms.PictureBox();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.btnSaveFile = new System.Windows.Forms.Button();
            this.btnCopyKey = new System.Windows.Forms.Button();
            this.txtGeneratedKey = new System.Windows.Forms.TextBox();
            this.lblOutput = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.lblExpiryPreview = new System.Windows.Forms.Label();
            this.nudHours = new System.Windows.Forms.NumericUpDown();
            this.lblHours = new System.Windows.Forms.Label();
            this.nudMinutes = new System.Windows.Forms.NumericUpDown();
            this.lblMinutes = new System.Windows.Forms.Label();
            this.nudDays = new System.Windows.Forms.NumericUpDown();
            this.lblDays = new System.Windows.Forms.Label();
            this.rdoTrial = new System.Windows.Forms.RadioButton();
            this.rdoPerpetual = new System.Windows.Forms.RadioButton();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtMachineId = new System.Windows.Forms.TextBox();
            this.lblMachineId = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderIcon)).BeginInit();
            this.pnlBody.SuspendLayout();
            this.grpOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.picHeaderIcon);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 14, 20, 12);
            this.pnlHeader.Size = new System.Drawing.Size(680, 85);
            this.pnlHeader.TabIndex = 0;
            // 
            // picHeaderIcon
            // 
            this.picHeaderIcon.Dock = System.Windows.Forms.DockStyle.Right;
            this.picHeaderIcon.Location = new System.Drawing.Point(604, 14);
            this.picHeaderIcon.Name = "picHeaderIcon";
            this.picHeaderIcon.Size = new System.Drawing.Size(56, 59);
            this.picHeaderIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picHeaderIcon.TabIndex = 2;
            this.picHeaderIcon.TabStop = false;
            // 
            // lblSub
            // 
            this.lblSub.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSub.Font = new System.Drawing.Font("Tahoma", 8.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSub.Location = new System.Drawing.Point(20, 46);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(584, 24);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "أداة توليد وتوقيع تراخيص النظام المشفرة رقمياً بتقنية RSA 2048-bit وربط العتاد";
            this.lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(584, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "مولد تراخيص نظام إدارة البصمة (خاص بالمطور)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            this.pnlBody.Location = new System.Drawing.Point(0, 85);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.pnlBody.Size = new System.Drawing.Size(680, 536);
            this.pnlBody.TabIndex = 1;
            // 
            // btnSaveFile
            // 
            this.btnSaveFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnSaveFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveFile.FlatAppearance.BorderSize = 0;
            this.btnSaveFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveFile.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveFile.ForeColor = System.Drawing.Color.White;
            this.btnSaveFile.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSaveFile.Location = new System.Drawing.Point(24, 471);
            this.btnSaveFile.Name = "btnSaveFile";
            this.btnSaveFile.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnSaveFile.Size = new System.Drawing.Size(311, 40);
            this.btnSaveFile.TabIndex = 9;
            this.btnSaveFile.Text = "حفظ كملف ترخيص (license.lic)";
            this.btnSaveFile.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSaveFile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSaveFile.UseVisualStyleBackColor = false;
            this.btnSaveFile.Click += new System.EventHandler(this.btnSaveFile_Click);
            // 
            // btnCopyKey
            // 
            this.btnCopyKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnCopyKey.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyKey.FlatAppearance.BorderSize = 0;
            this.btnCopyKey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyKey.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCopyKey.ForeColor = System.Drawing.Color.White;
            this.btnCopyKey.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCopyKey.Location = new System.Drawing.Point(345, 471);
            this.btnCopyKey.Name = "btnCopyKey";
            this.btnCopyKey.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnCopyKey.Size = new System.Drawing.Size(311, 40);
            this.btnCopyKey.TabIndex = 8;
            this.btnCopyKey.Text = "نسخ كود الترخيص للحافظة";
            this.btnCopyKey.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCopyKey.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopyKey.UseVisualStyleBackColor = false;
            this.btnCopyKey.Click += new System.EventHandler(this.btnCopyKey_Click);
            // 
            // txtGeneratedKey
            // 
            this.txtGeneratedKey.BackColor = System.Drawing.Color.White;
            this.txtGeneratedKey.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtGeneratedKey.Location = new System.Drawing.Point(24, 344);
            this.txtGeneratedKey.Multiline = true;
            this.txtGeneratedKey.Name = "txtGeneratedKey";
            this.txtGeneratedKey.ReadOnly = true;
            this.txtGeneratedKey.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGeneratedKey.Size = new System.Drawing.Size(632, 115);
            this.txtGeneratedKey.TabIndex = 7;
            // 
            // lblOutput
            // 
            this.lblOutput.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblOutput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblOutput.Location = new System.Drawing.Point(24, 318);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(632, 22);
            this.lblOutput.TabIndex = 6;
            this.lblOutput.Text = "كود الترخيص الرقمي الناتج (جاهز للنسخ والإرسال للعميل):";
            this.lblOutput.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnGenerate
            // 
            this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnGenerate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerate.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGenerate.Location = new System.Drawing.Point(24, 262);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.btnGenerate.Size = new System.Drawing.Size(632, 44);
            this.btnGenerate.TabIndex = 5;
            this.btnGenerate.Text = "توليد وتوقيع كود الترخيص الرقمي";
            this.btnGenerate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnGenerate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGenerate.UseVisualStyleBackColor = false;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // grpOptions
            // 
            this.grpOptions.BackColor = System.Drawing.Color.White;
            this.grpOptions.Controls.Add(this.lblExpiryPreview);
            this.grpOptions.Controls.Add(this.nudDays);
            this.grpOptions.Controls.Add(this.lblDays);
            this.grpOptions.Controls.Add(this.nudHours);
            this.grpOptions.Controls.Add(this.lblHours);
            this.grpOptions.Controls.Add(this.nudMinutes);
            this.grpOptions.Controls.Add(this.lblMinutes);
            this.grpOptions.Controls.Add(this.rdoTrial);
            this.grpOptions.Controls.Add(this.rdoPerpetual);
            this.grpOptions.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpOptions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpOptions.Location = new System.Drawing.Point(24, 96);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.grpOptions.Size = new System.Drawing.Size(632, 152);
            this.grpOptions.TabIndex = 4;
            this.grpOptions.TabStop = false;
            this.grpOptions.Text = " نوع وصلاحية الترخيص ";
            // 
            // lblExpiryPreview
            // 
            this.lblExpiryPreview.Font = new System.Drawing.Font("Tahoma", 8.5F);
            this.lblExpiryPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblExpiryPreview.Location = new System.Drawing.Point(24, 120);
            this.lblExpiryPreview.Name = "lblExpiryPreview";
            this.lblExpiryPreview.Size = new System.Drawing.Size(576, 20);
            this.lblExpiryPreview.TabIndex = 8;
            this.lblExpiryPreview.Text = "ينتهي في: -";
            this.lblExpiryPreview.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMinutes
            // 
            this.lblMinutes.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblMinutes.Location = new System.Drawing.Point(245, 91);
            this.lblMinutes.Name = "lblMinutes";
            this.lblMinutes.Size = new System.Drawing.Size(85, 20);
            this.lblMinutes.TabIndex = 5;
            this.lblMinutes.Text = "دقائق:";
            this.lblMinutes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudMinutes
            // 
            this.nudMinutes.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.nudMinutes.Location = new System.Drawing.Point(175, 89);
            this.nudMinutes.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nudMinutes.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudMinutes.Name = "nudMinutes";
            this.nudMinutes.Size = new System.Drawing.Size(70, 23);
            this.nudMinutes.TabIndex = 6;
            this.nudMinutes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudMinutes.ValueChanged += new System.EventHandler(this.nudMinutes_ValueChanged);
            // 
            // lblHours
            // 
            this.lblHours.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblHours.Location = new System.Drawing.Point(395, 91);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(80, 20);
            this.lblHours.TabIndex = 4;
            this.lblHours.Text = "ساعات:";
            this.lblHours.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudHours
            // 
            this.nudHours.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.nudHours.Location = new System.Drawing.Point(330, 89);
            this.nudHours.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudHours.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudHours.Name = "nudHours";
            this.nudHours.Size = new System.Drawing.Size(65, 23);
            this.nudHours.TabIndex = 7;
            this.nudHours.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudHours.ValueChanged += new System.EventHandler(this.nudHours_ValueChanged);
            // 
            // nudDays
            // 
            this.nudDays.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.nudDays.Location = new System.Drawing.Point(475, 89);
            this.nudDays.Maximum = new decimal(new int[] {
            3650,
            0,
            0,
            0});
            this.nudDays.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.nudDays.Name = "nudDays";
            this.nudDays.Size = new System.Drawing.Size(65, 23);
            this.nudDays.TabIndex = 3;
            this.nudDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudDays.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            this.nudDays.ValueChanged += new System.EventHandler(this.nudDays_ValueChanged);
            // 
            // lblDays
            // 
            this.lblDays.Font = new System.Drawing.Font("Tahoma", 9F);
            this.lblDays.Location = new System.Drawing.Point(540, 91);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(60, 20);
            this.lblDays.TabIndex = 2;
            this.lblDays.Text = "أيام:";
            this.lblDays.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // rdoTrial
            // 
            this.rdoTrial.Checked = true;
            this.rdoTrial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoTrial.Location = new System.Drawing.Point(430, 56);
            this.rdoTrial.Name = "rdoTrial";
            this.rdoTrial.Size = new System.Drawing.Size(170, 24);
            this.rdoTrial.TabIndex = 1;
            this.rdoTrial.TabStop = true;
            this.rdoTrial.Text = "نسخة تجريبية مؤقتة:";
            this.rdoTrial.UseVisualStyleBackColor = true;
            this.rdoTrial.CheckedChanged += new System.EventHandler(this.rdoTrial_CheckedChanged);
            // 
            // rdoPerpetual
            // 
            this.rdoPerpetual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPerpetual.Location = new System.Drawing.Point(380, 24);
            this.rdoPerpetual.Name = "rdoPerpetual";
            this.rdoPerpetual.Size = new System.Drawing.Size(220, 24);
            this.rdoPerpetual.TabIndex = 0;
            this.rdoPerpetual.Text = "نسخة مرخصة دائماً مدى الحياة";
            this.rdoPerpetual.UseVisualStyleBackColor = true;
            this.rdoPerpetual.CheckedChanged += new System.EventHandler(this.rdoPerpetual_CheckedChanged);
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.txtCustomerName.Location = new System.Drawing.Point(24, 54);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(450, 23);
            this.txtCustomerName.TabIndex = 3;
            // 
            // lblCustomer
            // 
            this.lblCustomer.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCustomer.Location = new System.Drawing.Point(480, 56);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(176, 22);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "اسم المنشأة / العميل:";
            this.lblCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtMachineId
            // 
            this.txtMachineId.Font = new System.Drawing.Font("Consolas", 11.5F, System.Drawing.FontStyle.Bold);
            this.txtMachineId.Location = new System.Drawing.Point(24, 16);
            this.txtMachineId.Name = "txtMachineId";
            this.txtMachineId.Size = new System.Drawing.Size(450, 25);
            this.txtMachineId.TabIndex = 1;
            this.txtMachineId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblMachineId
            // 
            this.lblMachineId.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblMachineId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblMachineId.Location = new System.Drawing.Point(480, 18);
            this.lblMachineId.Name = "lblMachineId";
            this.lblMachineId.Size = new System.Drawing.Size(176, 22);
            this.lblMachineId.TabIndex = 0;
            this.lblMachineId.Text = "كود الجهاز (Machine ID):";
            this.lblMachineId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmKeyGen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(680, 621);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(680, 621);
            this.Name = "frmKeyGen";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مولد تراخيص نظام إدارة البصمة - خاص بالمطور";
            this.Load += new System.EventHandler(this.frmKeyGen_Load);
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderIcon)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.grpOptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picHeaderIcon;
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
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.NumericUpDown nudHours;
        private System.Windows.Forms.Label lblMinutes;
        private System.Windows.Forms.NumericUpDown nudMinutes;
        private System.Windows.Forms.Label lblExpiryPreview;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.TextBox txtGeneratedKey;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Button btnSaveFile;
        private System.Windows.Forms.Button btnCopyKey;
    }
}
