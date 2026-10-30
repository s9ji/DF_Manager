using System;

namespace DF_Manager.Models
{
    /// <summary>
    /// نموذج دورة الحضور والانصراف المجمعة (ربط حركة الدخول بحركة الخروج المقابلة)
    /// </summary>
    public class DailyAttendanceModel
    {
        public string EnrollNumber { get; set; }
        public string EmployeeName { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }

        public string CheckInDateStr => CheckInTime.ToString("yyyy/MM/dd");
        public string CheckInTimeStr => CheckInTime.ToString("hh:mm tt");

        public string CheckOutDateStr => CheckOutTime.HasValue ? CheckOutTime.Value.ToString("yyyy/MM/dd") : "---";
        public string CheckOutTimeStr => CheckOutTime.HasValue ? CheckOutTime.Value.ToString("hh:mm tt") : "---";

        public string WorkDuration
        {
            get
            {
                if (!CheckOutTime.HasValue) return "دوام مفتوح";
                TimeSpan span = CheckOutTime.Value - CheckInTime;
                int totalHours = (int)span.TotalHours;
                return $"{totalHours} ساعة و {span.Minutes} دقيقة";
            }
        }

        public double TotalHours => CheckOutTime.HasValue ? (CheckOutTime.Value - CheckInTime).TotalHours : 0;
        public string DutyType => !CheckOutTime.HasValue ? "مفتوح" : (CheckOutTime.Value.Date == CheckInTime.Date ? "دوام اعتيادي" : "دوام عابر لليوم التالي");
        public string Status => CheckOutTime.HasValue ? "مكتمل" : "بدون بصمة انصراف";
    }
}
