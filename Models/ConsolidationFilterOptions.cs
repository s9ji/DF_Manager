using System;

namespace DF_Manager.Models
{
    /// <summary>
    /// خيارات وفلاتر قراءة وفرز مستخدمي جهاز البصمة
    /// </summary>
    public class ConsolidationFilterOptions
    {
        /// <summary>
        /// عرض كافة المستخدمين المسجلين في ذاكرة الجهاز دون استبعاد
        /// </summary>
        public bool ShowAllUsers { get; set; } = false;

        /// <summary>
        /// التصفية بحسب عدد أيام الانقطاع عن البصمة
        /// </summary>
        public bool FilterByDays { get; set; } = true;

        /// <summary>
        /// عدد أيام الخمول المعتمدة (الافتراضي: 300 يوم)
        /// </summary>
        public int InactiveDays { get; set; } = 300;

        /// <summary>
        /// التصفية بحسب تاريخ آخر حركة بصمة
        /// </summary>
        public bool FilterByDateRange { get; set; } = false;

        /// <summary>
        /// بداية نطاق التاريخ
        /// </summary>
        public DateTime DateFrom { get; set; } = DateTime.Now.Date.AddYears(-2);

        /// <summary>
        /// نهاية نطاق التاريخ
        /// </summary>
        public DateTime DateTo { get; set; } = DateTime.Now.Date.AddDays(-300);
    }
}
