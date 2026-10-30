using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DF_Manager
{
    public static class ConfigHelper
    {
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

        public static void SaveDeviceSettings(string ip, string port)
        {
            SaveValue("DeviceIP", ip);
            SaveValue("DevicePort", port);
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
        public static string GetDBPassword() => GetValue("DB_Password", "");

        public static void SaveDBSettings(string server, string database, bool useWindowsAuth, string user, string password)
        {
            SaveValue("DB_Server", server);
            SaveValue("DB_Name", database);
            SaveValue("DB_UseWindowsAuth", useWindowsAuth.ToString());
            SaveValue("DB_User", user);
            SaveValue("DB_Password", password);
        }

        // ==========================================
        // 3. بناء نص الاتصال الموحد (Connection String)
        // ==========================================
        public static string GetConnectionString()
        {
            var builder = new SqlConnectionStringBuilder
            {
                DataSource = GetServerInstance(),
                InitialCatalog = GetDatabaseName(),
                IntegratedSecurity = GetUseWindowsAuth(),
                ConnectTimeout = 5 // مهلة قصيرة لا تعلق البرنامج
            };

            if (!builder.IntegratedSecurity)
            {
                builder.UserID = GetDBUser();
                builder.Password = GetDBPassword();
            }

            return builder.ConnectionString;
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