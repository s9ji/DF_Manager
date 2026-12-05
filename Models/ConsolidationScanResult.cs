using System;
using System.Collections.Generic;

namespace DF_Manager.Models
{
    /// <summary>
    /// نتيجة فحص وقراءة مستخدمي جهاز البصمة مع الإحصائيات
    /// </summary>
    public class ConsolidationScanResult
    {
        public List<DeviceEmployeeModel> Employees { get; set; } = new List<DeviceEmployeeModel>();
        public int TotalScanned { get; set; }
        public int ActiveExcludedCount { get; set; }
        public TimeSpan ElapsedTime { get; set; }
        public string ErrorMessage { get; set; }

        /// <summary>
        /// تحذير غير حاسم عند تعذر قراءة أسماء الموظفين من قاعدة البيانات
        /// (لا يوقف الفحص، لكن يجب عرضه للمستخدم)
        /// </summary>
        public string DatabaseWarning { get; set; }
        public bool IsSuccess => string.IsNullOrEmpty(ErrorMessage);
    }

    /// <summary>
    /// نتيجة نقل قوالب البصمات إلى جهاز البصمة وفحص التعارضات
    /// </summary>
    public class UploadTemplatesResult
    {
        public int SuccessUsersCount { get; set; }
        public int TotalTemplatesUploaded { get; set; }
        public List<string> ConflictedUsers { get; set; } = new List<string>();
        public List<string> FailedUsers { get; set; } = new List<string>();
        public List<DeviceEmployeeModel> SafeToUpload { get; set; } = new List<DeviceEmployeeModel>();
        public string ErrorMessage { get; set; }
        public bool IsSuccess => string.IsNullOrEmpty(ErrorMessage);
    }
}
