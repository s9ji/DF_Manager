using System;
using System.Threading;
using System.Windows.Forms;
using DF_Manager.Helpers;

namespace DF_Manager
{
    internal static class Program
    {
        /// <summary>
        /// نقطة تشغيل النظام الرئيسية
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 1. اعتراض الأخطاء غير المتوقعة قبل أي عملية أخرى (تسجيل + رسالة واضحة بدل الإغلاق المفاجئ)
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnDomainException;
            System.Threading.Tasks.TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 2. فحص وتدقيق ترخيص النظام وصلاحية النسخة الحالية
            var licenseCheck = LicenseManager.ValidateCurrentInstallation();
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

            // 3. تحميل أسماء الموظفين مسبقاً في الخلفية لتسريع أول فحص للجهاز
            DbHelper.BeginWarmup();

            AppLogger.Info("تم تشغيل النظام.");

            // 4. تشغيل الشاشة الرئيسية للنظام
            Application.Run(new frmMain());

            AppLogger.Info("تم إغلاق النظام.");
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HandleException(e?.Exception);
        }

        private static void OnDomainException(object sender, UnhandledExceptionEventArgs e)
        {
            HandleException(e?.ExceptionObject as Exception);
        }

        private static void OnUnobservedTaskException(object sender, System.Threading.Tasks.UnobservedTaskExceptionEventArgs e)
        {
            AppLogger.Error("استثناء غير ملاحظ في مهمة خلفية", e?.Exception);
            e?.SetObserved();
        }

        /// <summary>
        /// عرض رسالة خطأ مفهومة للمستخدم وتسجيل التفاصيل في سجل النظام
        /// </summary>
        private static void HandleException(Exception ex)
        {
            if (ex == null) return;

            AppLogger.Error("خطأ غير متوقع في النظام", ex);

            try
            {
                MessageBox.Show(
                    "حدث خطأ غير متوقع في النظام.\n\n" +
                    "تم تسجيل تفاصيل الخطأ في ملف السجل، ويمكنك متابعة العمل بأمان.\n\n" +
                    "الرسالة: " + ex.Message,
                    "خطأ غير متوقع",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
            catch
            {
                // لا شيء يمكن فعله إذا فشل عرض الرسالة نفسه
            }
        }
    }
}
