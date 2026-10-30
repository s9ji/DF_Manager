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
    }
}
