using System;

namespace DF_Manager.Models
{
    /// <summary>
    /// نموذج عرض مستخدم جهاز البصمة في جدول الإدارة
    /// </summary>
    public class UserGridModel
    {
        public string EnrollNumber { get; set; }
        public string Name { get; set; }
        public int Privilege { get; set; }
        public string PrivilegeText => Privilege == 3 ? "مشرف (Admin)" : "مستخدم عادي";
        public string Password { get; set; }
        public string CardNumber { get; set; }
        public bool IsEnabled { get; set; }
        public string EnabledText => IsEnabled ? "مفعل" : "معطل";

        public int FingerprintCount { get; set; }
        public string FingerprintStatus => FingerprintCount > 0 ? $"{FingerprintCount} بصمة" : "بدون بصمة";
    }
}
