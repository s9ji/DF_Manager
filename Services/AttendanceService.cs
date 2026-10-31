using System;
using System.Collections.Generic;
using System.Linq;
using DF_Manager.Models;
using zkemkeeper;

namespace DF_Manager.Services
{
    /// <summary>
    /// خدمة جلب ومعالجة حركات وسجلات الحضور والانصراف مباشرة من جهاز البصمة وتطبيق خوارزمية FIFO
    /// </summary>
    public class AttendanceService
    {
        /// <summary>
        /// سحب الحركات الحية مباشرة من ذاكرة جهاز البصمة ومطابقة الأسماء واستبعاد التكرارات وحساب دورات الدوام
        /// </summary>
        public bool FetchAndProcessAttendanceLogs(CZKEMClass zk, int duplicateThresholdMinutes,
            out List<RawLogRecord> allRawLogs, out List<DailyAttendanceModel> processedRecords, out string errorMessage)
        {
            allRawLogs = new List<RawLogRecord>();
            processedRecords = new List<DailyAttendanceModel>();
            errorMessage = string.Empty;

            if (zk == null)
            {
                errorMessage = "جهاز البصمة غير متصل.";
                return false;
            }

            try
            {
                // 1. جلب الأسماء الرسمية من قاعدة بيانات SQL Server
                string dbError;
                Dictionary<string, string> employeeNames = DbHelper.GetEmployeesLookup(out dbError);
                if (employeeNames == null)
                    employeeNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                zk.EnableDevice(1, false);

                // 2. فحص الأسماء المخزنة في جهاز البصمة كخيار احتياطي لمن لم يوجد في SQL
                zk.ReadAllUserID(1);
                string devNum, devName, devPwd;
                int devPriv;
                bool devEn;
                while (zk.SSR_GetAllUserInfo(1, out devNum, out devName, out devPwd, out devPriv, out devEn))
                {
                    if (!string.IsNullOrWhiteSpace(devNum))
                    {
                        string cleanNum = devNum.Trim();
                        if (!employeeNames.ContainsKey(cleanNum))
                        {
                            employeeNames[cleanNum] = !string.IsNullOrWhiteSpace(devName) ? devName.Trim() : $"موظف [{cleanNum}]";
                        }
                    }
                }

                // 3. سحب حركات البصمة المسجلة من ذاكرة الجهاز مباشرة
                if (zk.ReadGeneralLogData(1))
                {
                    string enrollNumber;
                    int verifyMode, inOutMode, year, month, day, hour, minute, second, workCode = 0;

                    while (zk.SSR_GetGeneralLogData(1, out enrollNumber, out verifyMode, out inOutMode,
                                                    out year, out month, out day, out hour, out minute, out second, ref workCode))
                    {
                        if (string.IsNullOrWhiteSpace(enrollNumber)) continue;
                        enrollNumber = enrollNumber.Trim();

                        DateTime punchTime;
                        try
                        {
                            punchTime = new DateTime(year, month, day, hour, minute, second);
                        }
                        catch
                        {
                            continue;
                        }

                        string empName = employeeNames.ContainsKey(enrollNumber) ? employeeNames[enrollNumber] : $"موظف [{enrollNumber}]";

                        allRawLogs.Add(new RawLogRecord
                        {
                            EnrollNumber = enrollNumber,
                            EmployeeName = empName,
                            PunchTime = punchTime,
                            VerifyMode = verifyMode
                        });
                    }
                }

                // 4. تطبيق الفرز والتجميع التتابعي (FIFO Matching)
                processedRecords = ProcessRawLogsToDaily(allRawLogs, duplicateThresholdMinutes);

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }
        }

        /// <summary>
        /// استيراد ومعالجة حركات البصمة من ملف خارجي (DAT / TXT / CSV) وعرضها في الكشف
        /// </summary>
        public bool ImportAndProcessFromPunchFile(string filePath, int duplicateThresholdMinutes,
            out List<RawLogRecord> allRawLogs, out List<DailyAttendanceModel> processedRecords, out string errorMessage)
        {
            allRawLogs = new List<RawLogRecord>();
            processedRecords = new List<DailyAttendanceModel>();
            errorMessage = string.Empty;

            if (!System.IO.File.Exists(filePath))
            {
                errorMessage = "الملف المحدد غير موجود.";
                return false;
            }

            try
            {
                string dbError;
                Dictionary<string, string> employeeNames = DbHelper.GetEmployeesLookup(out dbError);
                if (employeeNames == null)
                    employeeNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                using (var sr = new System.IO.StreamReader(filePath, System.Text.Encoding.UTF8, true))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string[] parts;
                        if (line.Contains("|")) parts = line.Split('|');
                        else if (line.Contains("\t")) parts = line.Split('\t');
                        else if (line.Contains(",")) parts = line.Split(',');
                        else parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                        if (parts.Length < 2) continue;

                        string enroll = parts[0].Trim();
                        if (string.IsNullOrEmpty(enroll)) continue;

                        DateTime punchDt;
                        bool isPunch = false;
                        int verifyMode = 1;

                        // 1. صيغة قياسية: الرقم الوظيفي | التاريخ والوقت
                        if (DateTime.TryParse(parts[1].Trim(), out punchDt))
                        {
                            if (parts.Length >= 3 && DateTime.TryParse($"{parts[1].Trim()} {parts[2].Trim()}", out DateTime fullDt))
                            {
                                punchDt = fullDt;
                            }
                            isPunch = true;
                        }
                        // 2. صيغة ملف DAT الخاص بقوالب البصمات (حيث وقت الحركة بالعمود الأخير رقم 7)
                        else if (parts.Length >= 8 && DateTime.TryParse(parts[7].Trim(), out punchDt))
                        {
                            isPunch = true;
                        }
                        else if (parts.Length >= 3 && DateTime.TryParse($"{parts[1].Trim()} {parts[2].Trim()}", out punchDt))
                        {
                            isPunch = true;
                        }

                        if (isPunch)
                        {
                            string empName = employeeNames.ContainsKey(enroll)
                                ? employeeNames[enroll]
                                : (parts.Length > 3 && !string.IsNullOrWhiteSpace(parts[3]) && !parts[3].Contains(":") ? parts[3].Trim() : $"موظف [{enroll}]");

                            allRawLogs.Add(new RawLogRecord
                            {
                                EnrollNumber = enroll,
                                EmployeeName = empName,
                                PunchTime = punchDt,
                                VerifyMode = verifyMode
                            });
                        }
                    }
                }

                if (allRawLogs.Count == 0)
                {
                    errorMessage = "الملف لا يحتوي على أي حركات بصمة أو تواريخ صالحة للعرض.";
                    return false;
                }

                // حساب دورات الدوام المجمعة بخوارزمية FIFO
                processedRecords = ProcessRawLogsToDaily(allRawLogs, duplicateThresholdMinutes);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// تطبيق خوارزمية FIFO لربط كل حركتين بحالة (حضور - انصراف)
        /// </summary>
        public List<DailyAttendanceModel> ProcessRawLogsToDaily(List<RawLogRecord> rawLogs, int duplicateThresholdMinutes)
        {
            var processedRecords = new List<DailyAttendanceModel>();
            if (rawLogs == null) return processedRecords;

            var groupedByEmp = rawLogs.GroupBy(l => l.EnrollNumber);

            foreach (var empGroup in groupedByEmp)
            {
                var sortedPunches = empGroup.OrderBy(p => p.PunchTime).ToList();

                var cleanPunches = new List<RawLogRecord>();
                foreach (var punch in sortedPunches)
                {
                    if (cleanPunches.Count == 0)
                    {
                        cleanPunches.Add(punch);
                    }
                    else
                    {
                        var last = cleanPunches[cleanPunches.Count - 1];
                        if ((punch.PunchTime - last.PunchTime).TotalMinutes >= duplicateThresholdMinutes)
                        {
                            cleanPunches.Add(punch);
                        }
                    }
                }

                for (int i = 0; i < cleanPunches.Count; i += 2)
                {
                    var checkIn = cleanPunches[i];
                    RawLogRecord checkOut = (i + 1 < cleanPunches.Count) ? cleanPunches[i + 1] : null;

                    processedRecords.Add(new DailyAttendanceModel
                    {
                        EnrollNumber = checkIn.EnrollNumber,
                        EmployeeName = checkIn.EmployeeName,
                        CheckInTime = checkIn.PunchTime,
                        CheckOutTime = checkOut?.PunchTime
                    });
                }
            }

            return processedRecords;
        }

        /// <summary>
        /// تصفية دورات الدوام المجمعة بحسب التاريخ والبحث
        /// </summary>
        public List<DailyAttendanceModel> FilterDailyRecords(List<DailyAttendanceModel> records, DateTime fromDate, DateTime toDate, string search)
        {
            if (records == null) return new List<DailyAttendanceModel>();

            var query = records.Where(t =>
                ((t.CheckInTime >= fromDate && t.CheckInTime <= toDate) ||
                 (t.CheckOutTime.HasValue && t.CheckOutTime.Value >= fromDate && t.CheckOutTime.Value <= toDate)));

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(t =>
                    t.EnrollNumber.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (t.EmployeeName != null && t.EmployeeName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            return query.OrderByDescending(t => t.CheckInTime).ToList();
        }

        /// <summary>
        /// تصفية حركات البصمة الخام بحسب التاريخ والبحث
        /// </summary>
        public List<RawLogRecord> FilterRawLogs(List<RawLogRecord> records, DateTime fromDate, DateTime toDate, string search)
        {
            if (records == null) return new List<RawLogRecord>();

            var query = records.Where(l => l.PunchTime >= fromDate && l.PunchTime <= toDate);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(l =>
                    l.EnrollNumber.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (l.EmployeeName != null && l.EmployeeName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            return query.OrderByDescending(l => l.PunchTime).ToList();
        }
    }
}
