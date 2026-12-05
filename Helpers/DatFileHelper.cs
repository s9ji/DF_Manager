using System;
using System.Collections.Generic;
using System.IO;
using DF_Manager.Models;

namespace DF_Manager.Helpers
{
    /// <summary>
    /// أداة مساعدة لتصدير قوالب وحركات بصمات الدخول والخروج إلى ملفات DAT النصية
    /// </summary>
    public static class DatFileHelper
    {
        /// <summary>
        /// تصدير قوالب وحركات بصمات الدخول والخروج إلى ملف نصي (.dat)
        /// </summary>
        public static void ExportTemplatesToDat(List<DeviceEmployeeModel> employees, string filePath)
        {
            if (employees == null || string.IsNullOrEmpty(filePath)) return;

            using (StreamWriter sw = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                foreach (var emp in employees)
                {
                    string timeStr = emp.LastPunchTime.HasValue ? emp.LastPunchTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";

                    if (emp.FingerprintTemplates != null && emp.FingerprintTemplates.Count > 0)
                    {
                        foreach (var fp in emp.FingerprintTemplates)
                        {
                            sw.WriteLine($"{emp.EnrollNumber}|{fp.Key}|{fp.Value}|{emp.NameOnDevice}|{emp.Privilege}|{emp.CardNumber}|{emp.Password}|{timeStr}");
                        }
                    }
                    else
                    {
                        // تصدير بيانات الموظف ووقت حركة البصمة حتى لو لم يكن لديه قالب مستشعر مسجل
                        sw.WriteLine($"{emp.EnrollNumber}|0||{emp.NameOnDevice}|{emp.Privilege}|{emp.CardNumber}|{emp.Password}|{timeStr}");
                    }
                }
            }
        }
        /// <summary>
        /// استيراد قوالب البصمات والمستخدمين من ملف حزمة DAT
        /// </summary>
        public static List<DeviceEmployeeModel> ImportTemplatesFromDat(string filePath)
        {
            var list = new List<DeviceEmployeeModel>();
            if (!File.Exists(filePath)) return list;

            var empDict = new Dictionary<string, DeviceEmployeeModel>(StringComparer.OrdinalIgnoreCase);

            string dbError;
            Dictionary<string, string> hrLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var lookup = DbHelper.GetEmployeesLookup(out dbError);
                if (lookup != null) hrLookup = lookup;
            }
            catch { }

            using (StreamReader sr = new StreamReader(filePath, System.Text.Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split('|');
                    if (parts.Length < 2) continue;

                    string enroll = parts[0].Trim();
                    if (string.IsNullOrEmpty(enroll)) continue;

                    int fingerIndex = 0;
                    string template = "";
                    if (parts.Length >= 3)
                    {
                        int.TryParse(parts[1].Trim(), out fingerIndex);
                        template = parts[2].Trim();
                    }

                    DeviceEmployeeModel emp;
                    if (!empDict.TryGetValue(enroll, out emp))
                    {
                        string nameOnDev = parts.Length > 3 ? parts[3].Trim() : "";
                        int priv = parts.Length > 4 && int.TryParse(parts[4].Trim(), out int p) ? p : 0;
                        string card = parts.Length > 5 ? parts[5].Trim() : "";
                        string pwd = parts.Length > 6 ? parts[6].Trim() : "";
                        DateTime? lastPunch = null;
                        if (parts.Length > 7 && DateTime.TryParse(parts[7].Trim(), out DateTime dt))
                        {
                            lastPunch = dt;
                        }

                        string hrName = Services.AttendanceService.FindNameInLookup(hrLookup, enroll);
                        if (string.IsNullOrEmpty(hrName))
                        {
                            hrName = !string.IsNullOrEmpty(nameOnDev) ? nameOnDev : $"موظف [{enroll}]";
                        }

                        emp = new DeviceEmployeeModel
                        {
                            IsSelected = false,
                            EnrollNumber = enroll,
                            NameOnDevice = !string.IsNullOrEmpty(nameOnDev) ? nameOnDev : hrName,
                            EmployeeName = hrName,
                            Privilege = priv,
                            Password = pwd,
                            CardNumber = card,
                            IsEnabled = true,
                            LastPunchTime = lastPunch,
                            StatusText = "مستورد من DAT",
                            ExistsInHR = !string.IsNullOrEmpty(Services.AttendanceService.FindNameInLookup(hrLookup, enroll)),
                            FingerprintTemplates = new Dictionary<int, string>()
                        };
                        empDict.Add(enroll, emp);
                    }

                    if (!string.IsNullOrEmpty(template) && fingerIndex >= 0 && fingerIndex <= 9)
                    {
                        emp.FingerprintTemplates[fingerIndex] = template;
                        emp.FingerprintCount = emp.FingerprintTemplates.Count;
                    }
                }
            }

            return new List<DeviceEmployeeModel>(empDict.Values);
        }
    }
}
