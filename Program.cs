using System;
using System.Windows.Forms;

namespace DF_Manager
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. فحص وتدقيق ترخيص النظام وصلاحية النسخة الحالية
            var licenseCheck = DF_Manager.Helpers.LicenseManager.ValidateCurrentInstallation();
            if (!licenseCheck.IsValid)
            {
                // إذا لم يكن هناك ترخيص صالح أو انتهت النسخة التجريبية، تفتح نافذة التفعيل فوراً
                using (var actForm = new DF_Manager.Forms.frmActivation())
                {
                    if (actForm.ShowDialog() != DialogResult.OK)
                    {
                        // تم إغلاق نافذة التفعيل دون إدخال ترخيص صالح
                        return;
                    }
                }
            }

            // 2. تشغيل الشاشة الرئيسية للنظام
            Application.Run(new frmMain());
        }
    }
}
