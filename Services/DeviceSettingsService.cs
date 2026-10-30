using System;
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
        /// </summary>
        public bool FormatDevice(string ip, int port, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                bool isConnected = ZkDeviceHelper.Connect(ip, port, out errorMessage);
                if (!isConnected) return false;

                ZkDeviceHelper.zk.EnableDevice(1, false);

                // أ. مسح المستخدمين وقوالب البصمات والكروت وكلمات المرور
                ZkDeviceHelper.zk.ClearData(1, 5);

                // ب. مسح قوالب البصمات من الذاكرة الاحتياطية
                ZkDeviceHelper.zk.ClearData(1, 1);

                // ج. مسح كامل سجلات حركات الحضور والانصراف
                ZkDeviceHelper.zk.ClearGLog(1);

                // د. مسح سجلات النظام والإداريين
                ZkDeviceHelper.zk.ClearSLog(1);

                // هـ. إلغاء صلاحيات المشرفين وتصفير الأدمن
                ZkDeviceHelper.zk.ClearKeeperData(1);

                // و. تحديث ذاكرة الماكينة لتنعكس التغييرات فوراً على شاشتها
                ZkDeviceHelper.zk.RefreshData(1);
                try { ZkDeviceHelper.zk.Beep(1); } catch { }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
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

                ZkDeviceHelper.zk.SetSysOption(1, "Language", langCode);
                ZkDeviceHelper.zk.SetSysOption(1, "~Language", langCode);

                ZkDeviceHelper.zk.RefreshData(1);
                try { ZkDeviceHelper.zk.Beep(1); } catch { }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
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

                return ZkDeviceHelper.zk.RestartDevice(1);
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }
    }
}
