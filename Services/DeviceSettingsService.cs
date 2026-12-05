using System;
using System.Collections.Generic;
using DF_Manager.Helpers;
using zkemkeeper;

namespace DF_Manager.Services
{
    /// <summary>
    /// خدمة إدارة إعدادات جهاز البصمة، ضبط اللغة، تصفير وتهيئة الجهاز، والاتصال بقواعد البيانات
    /// </summary>
    public class DeviceSettingsService
    {
        /// <summary>
        /// تهيئة وفرمتة جهاز البصمة بالكامل وتصفير سجلاته ومستخدميه
        /// (يتحقق من نتيجة كل عملية ولا يعتبر العملية ناجحة إلا إذا نجحت العمليات الأساسية)
        /// </summary>
        public bool FormatDevice(string ip, int port, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                // Connect يتحقق من أن الجهاز المطلوب هو نفسه المتصل حالياً ويفصل القديم عند الاختلاف
                if (!ZkDeviceHelper.Connect(ip, port, out errorMessage))
                    return false;

                ZkDeviceHelper.zk.EnableDevice(1, false);

                var criticalFailures = new List<string>();
                var secondaryFailures = new List<string>();

                if (!ZkDeviceHelper.zk.ClearData(1, 5))
                    criticalFailures.Add("حذف بيانات المستخدمين والقوالب");

                if (!ZkDeviceHelper.zk.ClearData(1, 1))
                    secondaryFailures.Add("حذف قوالب البصمات الاحتياطية");

                if (!ZkDeviceHelper.zk.ClearGLog(1))
                    criticalFailures.Add("حذف سجلات الحضور والانصراف");

                if (!ZkDeviceHelper.zk.ClearSLog(1))
                    secondaryFailures.Add("حذف سجلات النظام");

                if (!ZkDeviceHelper.zk.ClearKeeperData(1))
                    secondaryFailures.Add("إلغاء صلاحيات المشرفين");

                ZkDeviceHelper.zk.RefreshData(1);
                try { ZkDeviceHelper.zk.Beep(1); } catch { }

                if (criticalFailures.Count > 0)
                {
                    int errorCode = 0;
                    try { ZkDeviceHelper.zk.GetLastError(ref errorCode); } catch { }

                    errorMessage = "لم يكتمل مسح بيانات الجهاز. العمليات الفاشلة: "
                                   + string.Join("، ", criticalFailures)
                                   + (errorCode != 0 ? $"\nرمز الخطأ من الجهاز: {errorCode}" : string.Empty);

                    AppLogger.Warn("فشل جزئي في فرمتة الجهاز: " + errorMessage);
                    return false;
                }

                if (secondaryFailures.Count > 0)
                {
                    AppLogger.Warn("تمت الفرمتة الأساسية مع تعذر عمليات ثانوية: " + string.Join("، ", secondaryFailures));
                }

                AppLogger.Info($"تمت فرمتة جهاز البصمة {ip}:{port} بنجاح.");
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                AppLogger.Error("استثناء أثناء فرمتة الجهاز", ex);
                return false;
            }
            finally
            {
                try { ZkDeviceHelper.zk.EnableDevice(1, true); } catch { }
            }
        }

        /// <summary>
        /// قراءة كود لغة جهاز البصمة الحالية (66: عربية | 69: إنجليزية)
        /// </summary>
        public bool GetDeviceLanguage(string ip, int port, out string langCode, out string errorMessage)
        {
            langCode = string.Empty;
            errorMessage = string.Empty;

            try
            {
                if (!ZkDeviceHelper.Connect(ip, port, out errorMessage))
                    return false;

                string langVal = "";
                bool ok = ZkDeviceHelper.zk.GetSysOption(1, "Language", out langVal);
                if (!ok || string.IsNullOrWhiteSpace(langVal))
                {
                    ZkDeviceHelper.zk.GetSysOption(1, "~Language", out langVal);
                }

                langCode = langVal?.Trim() ?? "";
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                AppLogger.Error("استثناء أثناء قراءة لغة الجهاز", ex);
                return false;
            }
        }

        /// <summary>
        /// تعيين لغة جديدة لجهاز البصمة
        /// </summary>
        public bool SetDeviceLanguage(string ip, int port, string langCode, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                if (!ZkDeviceHelper.Connect(ip, port, out errorMessage))
                    return false;

                ZkDeviceHelper.zk.EnableDevice(1, false);

                bool primaryOk = ZkDeviceHelper.zk.SetSysOption(1, "Language", langCode);
                bool secondaryOk = ZkDeviceHelper.zk.SetSysOption(1, "~Language", langCode);

                if (!primaryOk && !secondaryOk)
                {
                    int errorCode = 0;
                    try { ZkDeviceHelper.zk.GetLastError(ref errorCode); } catch { }
                    errorMessage = $"رفض الجهاز تغيير اللغة (رمز الخطأ: {errorCode}).";
                    return false;
                }

                ZkDeviceHelper.zk.RefreshData(1);
                try { ZkDeviceHelper.zk.Beep(1); } catch { }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                AppLogger.Error("استثناء أثناء تغيير لغة الجهاز", ex);
                return false;
            }
            finally
            {
                try { ZkDeviceHelper.zk.EnableDevice(1, true); } catch { }
            }
        }

        /// <summary>
        /// إعادة تشغيل جهاز البصمة عن بُعد
        /// </summary>
        public bool RestartDevice(string ip, int port, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                if (!ZkDeviceHelper.Connect(ip, port, out errorMessage))
                    return false;

                bool ok = ZkDeviceHelper.zk.RestartDevice(1);
                if (!ok)
                {
                    int errorCode = 0;
                    try { ZkDeviceHelper.zk.GetLastError(ref errorCode); } catch { }
                    errorMessage = $"رفض الجهاز أمر إعادة التشغيل (رمز الخطأ: {errorCode}).";
                }
                return ok;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                AppLogger.Error("استثناء أثناء إعادة تشغيل الجهاز", ex);
                return false;
            }
        }
    }
}
