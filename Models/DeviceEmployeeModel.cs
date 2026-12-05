using System;
using System.Collections.Generic;
using System.Linq;

namespace DF_Manager.Models
{
    public class DeviceEmployeeModel
    {
        public bool IsSelected { get; set; } = false;
        public string EnrollNumber { get; set; }
        public string NameOnDevice { get; set; }
        public string EmployeeName { get; set; }
        public int Privilege { get; set; }
        public string PrivilegeText => Privilege == 0 ? "مستخدم عادي" : (Privilege == 3 ? "مدير نظام (Admin)" : $"مسؤول ({Privilege})");
        public string Password { get; set; }
        public bool IsEnabled { get; set; } = true;
        public string CardNumber { get; set; }

        public int FingerprintCount { get; set; }
        public int PunchCountInPeriod { get; set; }
        public DateTime? LastPunchTime { get; set; }
        public bool IsActive { get; set; }
        public string StatusText { get; set; }
        public bool ExistsInHR { get; set; }

        /// <summary>
        /// ملخص معلومات وتفاصيل بصمات الأصابع المسجلة للموظف
        /// </summary>
        public string FingerprintSummary
        {
            get
            {
                if (FingerprintTemplates == null || FingerprintTemplates.Count == 0)
                {
                    return FingerprintCount > 0 ? $"{FingerprintCount} بصمة" : "لا توجد بصمات";
                }

                var fingers = FingerprintTemplates.Keys.OrderBy(k => k).Select(k => $"بصمة {k}");
                return $"{FingerprintTemplates.Count} بصمة ({string.Join("، ", fingers)})";
            }
        }

        // قاموس القوالب الخام
        public Dictionary<int, string> FingerprintTemplates { get; set; } = new Dictionary<int, string>();

        // خصائص ربط البصمات العشرة بأعمدة الـ DataGridView مباشرة
        public string FP_0 { get => GetTemplate(0); set => SetTemplate(0, value); }
        public string FP_1 { get => GetTemplate(1); set => SetTemplate(1, value); }
        public string FP_2 { get => GetTemplate(2); set => SetTemplate(2, value); }
        public string FP_3 { get => GetTemplate(3); set => SetTemplate(3, value); }
        public string FP_4 { get => GetTemplate(4); set => SetTemplate(4, value); }
        public string FP_5 { get => GetTemplate(5); set => SetTemplate(5, value); }
        public string FP_6 { get => GetTemplate(6); set => SetTemplate(6, value); }
        public string FP_7 { get => GetTemplate(7); set => SetTemplate(7, value); }
        public string FP_8 { get => GetTemplate(8); set => SetTemplate(8, value); }
        public string FP_9 { get => GetTemplate(9); set => SetTemplate(9, value); }

        private string GetTemplate(int finger)
        {
            return (FingerprintTemplates != null && FingerprintTemplates.ContainsKey(finger)) ? FingerprintTemplates[finger] : "";
        }

        private void SetTemplate(int finger, string value)
        {
            if (FingerprintTemplates == null)
                FingerprintTemplates = new Dictionary<int, string>();

            if (!string.IsNullOrWhiteSpace(value))
                FingerprintTemplates[finger] = value.Trim();
            else
                FingerprintTemplates.Remove(finger);
        }
    }
}
