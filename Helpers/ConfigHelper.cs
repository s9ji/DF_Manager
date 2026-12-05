using System;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace DF_Manager
{
    public static class ConfigHelper
    {
        private const string ProtectedPrefix = "dpapi:";

        // ==========================================
        // 1. إعدادات جهاز البصمة
        // ==========================================
        public static string GetIP() => GetValue("DeviceIP", "192.168.1.201");

        public static string GetPort() => GetValue("DevicePort", "4370");

        // إرجاع المنفذ كـ رقم جاهز لمكتبة ZKTeco مع فحص الأمان
        public static int GetPortInt()
        {
            if (int.TryParse(GetPort(), out int port))
                return port;
            return 4370;
        }

        /// <summary>
        /// كلمة اتصال الجهاز (Comm Key) — القيمة الافتراضية صفر للأجهزة غير المحمية
        /// </summary>
        public static string GetCommKey() => GetValue("DeviceCommKey", "0");

        public static int GetCommKeyInt()
        {
            if (int.TryParse(GetCommKey(), out int commKey) && commKey >= 0)
                return commKey;
            return 0;
        }

        public static void SaveDeviceSettings(string ip, string port)
        {
            SaveDeviceSettings(ip, port, GetCommKey());
        }

        public static void SaveDeviceSettings(string ip, string port, string commKey)
        {
            SaveValue("DeviceIP", ip);
            SaveValue("DevicePort", port);
            SaveValue("DeviceCommKey", string.IsNullOrWhiteSpace(commKey) ? "0" : commKey.Trim());
        }

        // ==========================================
        // 2. إعدادات قاعدة بيانات SQL Server
        // ==========================================
        public static string GetServerInstance() => GetValue("DB_Server", @".\SQLEXPRESS");
        public static string GetDatabaseName() => GetValue("DB_Name", "");

        // قراءة آمنة لخيارات الدخول دون توقف البرنامج
        public static bool GetUseWindowsAuth()
        {
            if (bool.TryParse(GetValue("DB_UseWindowsAuth", "true"), out bool result))
                return result;
            return true;
        }

        public static string GetDBUser() => GetValue("DB_User", "sa");

        /// <summary>
        /// قراءة كلمة مرور قاعدة البيانات (تدعم القيم المشفرة بـ DPAPI والقيم القديمة النصية)
        /// </summary>
        public static string GetDBPassword()
        {
            string raw = GetValue("DB_Password", "");
            if (string.IsNullOrEmpty(raw)) return "";

            if (!raw.StartsWith(ProtectedPrefix, StringComparison.Ordinal))
                return raw; // توافق مع الإعدادات القديمة

            try
            {
                byte[] encrypted = Convert.FromBase64String(raw.Substring(ProtectedPrefix.Length));
                byte[] clear = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(clear);
            }
            catch
            {
                return "";
            }
        }

        public static void SaveDBSettings(string server, string database, bool useWindowsAuth, string user, string password)
        {
            SaveValue("DB_Server", server);
            SaveValue("DB_Name", database);
            SaveValue("DB_UseWindowsAuth", useWindowsAuth.ToString());
            SaveValue("DB_User", user);
            SaveValue("DB_Password", ProtectPassword(password));
        }

        /// <summary>
        /// تشفير كلمة المرور قبل حفظها في ملف الإعدادات
        /// </summary>
        private static string ProtectPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return "";

            try
            {
                byte[] clear = Encoding.UTF8.GetBytes(password);
                byte[] encrypted = ProtectedData.Protect(clear, null, DataProtectionScope.CurrentUser);
                return ProtectedPrefix + Convert.ToBase64String(encrypted);
            }
            catch
            {
                return password;
            }
        }

        // ==========================================
        // دوال القراءة والحفظ المباشر على القرص
        // ==========================================
        private static string GetValue(string key, string defaultValue)
        {
            try
            {
                return ConfigurationManager.AppSettings[key] ?? defaultValue;
            }
            catch
            {
                return defaultValue;
            }
        }

        private static void SaveValue(string key, string value)
        {
            try
            {
                Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

                if (config.AppSettings.Settings[key] != null)
                    config.AppSettings.Settings[key].Value = value;
                else
                    config.AppSettings.Settings.Add(key, value);

                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ أثناء حفظ المفتاح {key}: {ex.Message}", "خطأ حفظ الإعدادات", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
