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
            this.SuspendLayout();
            // 
            // frmConsolidation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 611);
            this.Name = "frmConsolidation";
            this.Text = "فلترة وتطهير جهاز البصمة وتصدير النشطين";
            this.Load += new System.EventHandler(this.frmConsolidation_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}