using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DF_Manager
{
    public static class DbHelper
    {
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
        /// جلب جميع الموظفين من جدول TBL_SPE_EMPLOYEES في قاموس سريع للبحث
        /// </summary>
        public static Dictionary<string, string> GetEmployeesLookup(out string errorMessage)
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
                return employeesDict;
            }
        }
    }
}