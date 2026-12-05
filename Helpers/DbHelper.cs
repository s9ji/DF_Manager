using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace DF_Manager
{
    public static class DbHelper
    {
        private static readonly object SyncRoot = new object();
        private static readonly TimeSpan SuccessCacheDuration = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan FailureCacheDuration = TimeSpan.FromSeconds(60);

        private static Dictionary<string, string> _cachedLookup;
        private static DateTime _cacheTime = DateTime.MinValue;
        private static string _cachedError = string.Empty;

        // بناء نص الاتصال ديناميكياً
        public static string BuildConnectionString(string server, string database, bool isWindowsAuth, string user, string password)
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = server,
                InitialCatalog = database,
                ConnectTimeout = 5
            };

            if (isWindowsAuth)
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.IntegratedSecurity = false;
                builder.UserID = user;
                builder.Password = password;
            }

            return builder.ConnectionString;
        }

        // جلب نص الاتصال المحفوظ مسبقاً في ConfigHelper
        public static string GetActiveConnectionString()
        {
            return BuildConnectionString(
                ConfigHelper.GetServerInstance(),
                ConfigHelper.GetDatabaseName(),
                ConfigHelper.GetUseWindowsAuth(),
                ConfigHelper.GetDBUser(),
                ConfigHelper.GetDBPassword()
            );
        }

        // اختبار الاتصال بالـ SQL Server
        public static bool TestConnection(string server, string database, bool isWindowsAuth, string user, string password, out string errorMessage)
        {
            errorMessage = string.Empty;
            string connStr = BuildConnectionString(server, database, isWindowsAuth, user, password);

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// تحميل أسماء الموظفين مسبقاً في الخلفية عند بدء التشغيل لتقليل انتظار أول فحص
        /// </summary>
        public static void BeginWarmup()
        {
            try
            {
                Task.Run(() =>
                {
                    try
                    {
                        GetEmployeesLookup(out _);
                    }
                    catch (Exception ex)
                    {
                        Helpers.AppLogger.Warn("فشل التحميل المسبق لبيانات الموظفين: " + ex.Message);
                    }
                });
            }
            catch (Exception ex)
            {
                Helpers.AppLogger.Warn("تعذر بدء التحميل المسبق لبيانات الموظفين: " + ex.Message);
            }
        }

        /// <summary>
        /// إبطال الذاكرة المؤقتة لإجبار النظام على إعادة القراءة من قاعدة البيانات
        /// </summary>
        public static void InvalidateCache()
        {
            lock (SyncRoot)
            {
                _cachedLookup = null;
                _cacheTime = DateTime.MinValue;
                _cachedError = string.Empty;
            }
        }

        /// <summary>
        /// جلب جميع الموظفين من جدول tblSPE_EMPLOYEES في قاموس سريع للبحث
        /// (يُعاد استخدام النسخة المخزنة مؤقتاً لمدة 5 دقائق لتسريع العمليات)
        /// </summary>
        public static Dictionary<string, string> GetEmployeesLookup(out string errorMessage)
        {
            lock (SyncRoot)
            {
                if (_cachedLookup != null && _cacheTime != DateTime.MinValue)
                {
                    TimeSpan age = DateTime.Now - _cacheTime;
                    TimeSpan maxAge = string.IsNullOrEmpty(_cachedError) ? SuccessCacheDuration : FailureCacheDuration;

                    if (age < maxAge)
                    {
                        errorMessage = _cachedError;
                        return _cachedLookup;
                    }
                }
            }

            Dictionary<string, string> employeesDict = LoadEmployeesLookup(out errorMessage);

            lock (SyncRoot)
            {
                _cachedLookup = employeesDict;
                _cacheTime = DateTime.Now;
                _cachedError = errorMessage ?? string.Empty;
            }

            return employeesDict;
        }

        private static Dictionary<string, string> LoadEmployeesLookup(out string errorMessage)
        {
            errorMessage = string.Empty;
            Dictionary<string, string> employeesDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // استخدام نص الاتصال المحفوظ مسبقاً
            string connStr = GetActiveConnectionString();

            // ملاحظة: وضعنا [Number] بين أقواس مربعة لأن Number كلمة محجوزة في SQL Server
            string query = "SELECT [TheNumber], [EmployeeName] FROM [tblSPE_EMPLOYEES] WHERE [TheNumber] IS NOT NULL";

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string empNum = reader["TheNumber"]?.ToString().Trim();
                            string empName = reader["EmployeeName"]?.ToString().Trim();

                            if (!string.IsNullOrEmpty(empNum) && !employeesDict.ContainsKey(empNum))
                            {
                                employeesDict.Add(empNum, empName ?? "بدون اسم");
                            }
                        }
                    }
                }
                return employeesDict;
            }
            catch (Exception ex)
            {
                errorMessage = "خطأ أثناء قراءة بيانات الموظفين من قاعدة البيانات:\n" + ex.Message;
                Helpers.AppLogger.Warn(errorMessage);
                return employeesDict;
            }
        }
    }
}
