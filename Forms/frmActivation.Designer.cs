namespace DF_Manager.Forms
{
    partial class frmActivation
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
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnActivate = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpLicenseInput = new System.Windows.Forms.GroupBox();
            this.btnBrowseFile = new System.Windows.Forms.Button();
            this.txtLicenseKey = new System.Windows.Forms.TextBox();
            this.lblPasteHint = new System.Windows.Forms.Label();
            this.grpMachineId = new System.Windows.Forms.GroupBox();
            this.btnCopyMachineId = new System.Windows.Forms.Button();
            this.txtMachineId = new System.Windows.Forms.TextBox();
            this.lblMachineHint = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.grpLicenseInput.SuspendLayout();
            this.grpMachineId.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblHeaderSubtitle);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(24, 14, 24, 12);
            this.pnlHeader.Size = new System.Drawing.Size(680, 85);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Tahoma", 8.5F);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(24, 46);
            this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            this.lblHeaderSubtitle.Size = new System.Drawing.Size(632, 24);
            this.lblHeaderSubtitle.TabIndex = 1;
            this.lblHeaderSubtitle.Text = "قم بنسخ كود هذا الجهاز وتزويده للمطور للحصول على ترخيص تشغيل النظام (تجريبي أو دائ" +
    "م)";
            this.lblHeaderSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Tahoma", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(24, 14);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(632, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "تفعيل وترخيص نظام إدارة البصمة";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlBody.Controls.Add(this.btnExit);
            this.pnlBody.Controls.Add(this.btnActivate);
            this.pnlBody.Controls.Add(this.lblStatus);
            this.pnlBody.Controls.Add(this.grpLicenseInput);
            this.pnlBody.Controls.Add(this.grpMachineId);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 85);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.pnlBody.Size = new System.Drawing.Size(680, 480);
            this.pnlBody.TabIndex = 1;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExit.Location = new System.Drawing.Point(24, 408);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnExit.Size = new System.Drawing.Size(150, 46);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "إغلاق التطبيق";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnActivate
            // 
            this.btnActivate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnActivate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActivate.FlatAppearance.BorderSize = 0;
            this.btnActivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivate.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnActivate.ForeColor = System.Drawing.Color.White;
            this.btnActivate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnActivate.Location = new System.Drawing.Point(186, 408);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.btnActivate.Size = new System.Drawing.Size(470, 46);
            this.btnActivate.TabIndex = 3;
            this.btnActivate.Text = "تفعيل وتشغيل النظام";
            this.btnActivate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnActivate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnActivate.UseVisualStyleBackColor = false;
            this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblStatus.Location = new System.Drawing.Point(24, 362);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(632, 34);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpLicenseInput
            // 
            this.grpLicenseInput.BackColor = System.Drawing.Color.White;
            this.grpLicenseInput.Controls.Add(this.btnBrowseFile);
            this.grpLicenseInput.Controls.Add(this.txtLicenseKey);
            this.grpLicenseInput.Controls.Add(this.lblPasteHint);
            this.grpLicenseInput.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpLicenseInput.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpLicenseInput.Location = new System.Drawing.Point(24, 134);
            this.grpLicenseInput.Name = "grpLicenseInput";
            this.grpLicenseInput.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.grpLicenseInput.Size = new System.Drawing.Size(632, 220);
            this.grpLicenseInput.TabIndex = 1;
            this.grpLicenseInput.TabStop = false;
            this.grpLicenseInput.Text = " 2. إدخال كود التفعيل أو استيراد ملف الترخيص ";
            // 
            // btnBrowseFile
            // 
            this.btnBrowseFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnBrowseFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseFile.FlatAppearance.BorderSize = 0;
            this.btnBrowseFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseFile.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnBrowseFile.ForeColor = System.Drawing.Color.White;
            this.btnBrowseFile.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBrowseFile.Location = new System.Drawing.Point(16, 172);
            this.btnBrowseFile.Name = "btnBrowseFile";
            this.btnBrowseFile.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnBrowseFile.Size = new System.Drawing.Size(230, 36);
            this.btnBrowseFile.TabIndex = 2;
            this.btnBrowseFile.Text = "استيراد ملف الترخيص (.lic)";
            this.btnBrowseFile.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnBrowseFile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBrowseFile.UseVisualStyleBackColor = false;
            this.btnBrowseFile.Click += new System.EventHandler(this.btnBrowseFile_Click);
            // 
            // txtLicenseKey
            // 
            this.txtLicenseKey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtLicenseKey.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtLicenseKey.Location = new System.Drawing.Point(16, 52);
            this.txtLicenseKey.Multiline = true;
            this.txtLicenseKey.Name = "txtLicenseKey";
            this.txtLicenseKey.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLicenseKey.Size = new System.Drawing.Size(600, 110);
            this.txtLicenseKey.TabIndex = 1;
            // 
            // lblPasteHint
            // 
            this.lblPasteHint.Font = new System.Drawing.Font("Tahoma", 8.5F);
            this.lblPasteHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblPasteHint.Location = new System.Drawing.Point(16, 26);
            this.lblPasteHint.Name = "lblPasteHint";
            this.lblPasteHint.Size = new System.Drawing.Size(600, 20);
            this.lblPasteHint.TabIndex = 0;
            this.lblPasteHint.Text = "الصق كود التفعيل المستلم في المربع أدناه أو اختر ملف الترخيص:";
            this.lblPasteHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // grpMachineId
            // 
            this.grpMachineId.BackColor = System.Drawing.Color.White;
            this.grpMachineId.Controls.Add(this.btnCopyMachineId);
            this.grpMachineId.Controls.Add(this.txtMachineId);
            this.grpMachineId.Controls.Add(this.lblMachineHint);
            this.grpMachineId.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpMachineId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpMachineId.Location = new System.Drawing.Point(24, 14);
            this.grpMachineId.Name = "grpMachineId";
            this.grpMachineId.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.grpMachineId.Size = new System.Drawing.Size(632, 108);
            this.grpMachineId.TabIndex = 0;
            this.grpMachineId.TabStop = false;
            this.grpMachineId.Text = " 1. كود جهازك الفريد (Machine ID) ";
            // 
            // btnCopyMachineId
            // 
            this.btnCopyMachineId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnCopyMachineId.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyMachineId.FlatAppearance.BorderSize = 0;
            this.btnCopyMachineId.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyMachineId.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopyMachineId.ForeColor = System.Drawing.Color.White;
            this.btnCopyMachineId.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCopyMachineId.Location = new System.Drawing.Point(16, 52);
            this.btnCopyMachineId.Name = "btnCopyMachineId";
            this.btnCopyMachineId.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.btnCopyMachineId.Size = new System.Drawing.Size(155, 36);
            this.btnCopyMachineId.TabIndex = 2;
            this.btnCopyMachineId.Text = "نسخ كود الجهاز";
            this.btnCopyMachineId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCopyMachineId.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopyMachineId.UseVisualStyleBackColor = false;
            this.btnCopyMachineId.Click += new System.EventHandler(this.btnCopyMachineId_Click);
            // 
            // txtMachineId
            // 
            this.txtMachineId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.txtMachineId.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.txtMachineId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtMachineId.Location = new System.Drawing.Point(180, 56);
            this.txtMachineId.Name = "txtMachineId";
            this.txtMachineId.ReadOnly = true;
            this.txtMachineId.Size = new System.Drawing.Size(436, 26);
            this.txtMachineId.TabIndex = 1;
            this.txtMachineId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblMachineHint
            // 
            this.lblMachineHint.Font = new System.Drawing.Font("Tahoma", 8.5F);
            this.lblMachineHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblMachineHint.Location = new System.Drawing.Point(16, 26);
            this.lblMachineHint.Name = "lblMachineHint";
            this.lblMachineHint.Size = new System.Drawing.Size(600, 20);
            this.lblMachineHint.TabIndex = 0;
            this.lblMachineHint.Text = "هذا الكود يمثل بصمة عتاد هذا الكمبيوتر؛ انسخه لتوليد ترخيص مخصص له:";
            this.lblMachineHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmActivation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(680, 565);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(680, 565);
            this.Name = "frmActivation";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تفعيل وترخيص النظام";
            this.Load += new System.EventHandler(this.frmActivation_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.grpLicenseInput.ResumeLayout(false);
            this.grpLicenseInput.PerformLayout();
            this.grpMachineId.ResumeLayout(false);
            this.grpMachineId.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.GroupBox grpMachineId;
        private System.Windows.Forms.Button btnCopyMachineId;
        private System.Windows.Forms.TextBox txtMachineId;
        private System.Windows.Forms.Label lblMachineHint;
        private System.Windows.Forms.GroupBox grpLicenseInput;
        private System.Windows.Forms.Button btnBrowseFile;
        private System.Windows.Forms.TextBox txtLicenseKey;
        private System.Windows.Forms.Label lblPasteHint;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnActivate;
        private System.Windows.Forms.Label lblStatus;
    }
}
