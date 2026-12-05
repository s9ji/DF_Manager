using System;

namespace DF_Manager.Models
{
    /// <summary>
    /// نموذج سجل حركة البصمة الخام كما سُجلت على الجهاز
    /// </summary>
    public class RawLogRecord
    {
        public string EnrollNumber { get; set; }
        public string EmployeeName { get; set; }
        public DateTime PunchTime { get; set; }
        public string PunchDateStr => PunchTime.ToString("yyyy/MM/dd");
        public string PunchTimeStr => PunchTime.ToString("hh:mm:ss tt");
        public int VerifyMode { get; set; }
    }
}
