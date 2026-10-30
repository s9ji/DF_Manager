using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DF_Manager.Models;
using zkemkeeper;

namespace DF_Manager.Services
{
    /// <summary>
    /// خدمة جلب ومعالجة حركات وسجلات الحضور والانصراف وتطبيق خوارزمية FIFO ودعم كاش الحركات المستوردة
    /// </summary>
    public class AttendanceService
    {
        private static readonly string CacheFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "attendance_cache.dat");
        private static readonly object _fileLock = new object();

        #region إدارة كاش حركات البصمة المحلي

        /// <summary>
        /// حفظ وتخزين حركات البصمة في كاش النظام المحلي لضمان بقائها حتى لو فُرغ الجهاز
        /// </summary>
        public static void SavePunchesToCache(IEnumerable<RawLogRecord> punches)
        {
            if (punches == null) return;
            lock (_fileLock)
            {
                try
                {
                    var existing = LoadCachedPunches();
                    var existingKeys = new HashSet<string>(existing.Select(x => $"{x.EnrollNumber}_{x.PunchTime:yyyyMMddHHmmss}"));

                    using (var sw = new StreamWriter(CacheFilePath, true, System.Text.Encoding.UTF8))
                    {
                        foreach (var p in punches)
                        {
                            string key = $"{p.EnrollNumber}_{p.PunchTime:yyyyMMddHHmmss}";
                            if (!existingKeys.Contains(key))
                            {
                                existingKeys.Add(key);
                                sw.WriteLine($"{p.EnrollNumber}|{p.PunchTime:yyyy-MM-dd HH:mm:ss}|{p.VerifyMode}|{p.EmployeeName}");
                            }
                        }
                    }
                }
                catch { }
            }
        }

        /// <summary>
        /// قراءة حركات البصمة المخزنة في كاش النظام المحلي
        /// </summary>
        public static List<RawLogRecord> LoadCachedPunches()
        {
            var list = new List<RawLogRecord>();
            lock (_fileLock)
            {
                if (!File.Exists(CacheFilePath)) return list;
                try
                {
                    using (var sr = new StreamReader(CacheFilePath, System.Text.Encoding.UTF8))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (string.IsNullOrWhiteSpace(line)) continue;
                            var parts = line.Split('|');
                            if (parts.Length >= 2)
                            {
                                string enroll = parts[0].Trim();
                                if (DateTime.TryParse(parts[1].Trim(), out DateTime dt))
                                {
                                    int vm = (parts.Length >= 3 && int.TryParse(parts[2].Trim(), out int v)) ? v : 1;
                                    string name = parts.Length >= 4 ? parts[3].Trim() : "";
                                    list.Add(new RawLogRecord
                                    {
                                        EnrollNumber = enroll,
                                        PunchTime = dt,
                                        VerifyMode = vm,
                                        EmployeeName = name
                                    });
                                }
                            }
                        }
                    }
                }
                catch { }
            }
            return list;
        }

        /// <summary>
        /// مسح وتصفير كاش حركات البصمة المحلي بالكامل
        /// </summary>
        public static void ClearCachedPunches()
        {
            lock (_fileLock)
            {
                try
                {
                    if (File.Exists(CacheFilePath))
                        File.Delete(CacheFilePath);
                }
                catch { }
            }
        }

        #endregion

        #region سحب ومعالجة الحركات

        /// <summary>
        /// سحب الحركات من جهاز البصمة ودمجها مع الحركات المستوردة في الكاش وحساب دورات الدوام
        /// </summary>
        public bool FetchAndProcessAttendanceLogs(CZKEMClass zk, int duplicateThresholdMinutes,
            out List<RawLogRecord> allRawLogs, out List<DailyAttendanceModel> processedRecords, out string errorMessage)
        {
            allRawLogs = new List<RawLogRecord>();
            processedRecords = new List<DailyAttendanceModel>();
            errorMessage = string.Empty;

            try
            {
                // 1. جلب الأسماء الرسمية من قاعدة بيانات SQL Server
                string dbError;
                Dictionary<string, string> employeeNames = DbHelper.GetEmployeesLookup(out dbError);
                if (employeeNames == null)
                    employeeNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                // 2. فحص الأسماء المخزنة في جهاز البصمة كخيار احتياطي لمن لم يوجد في SQL
                if (zk != null)
                {
                    try
                    {
                        zk.EnableDevice(1, false);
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
                    }
                    catch { }
                }

                // 3. سحب حركات البصمة المسجلة من ذاكرة الجهاز
                if (zk != null)
                {
                    try
                    {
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
                    }
                    catch { }
                }

                // 4. دمج الحركات المحفوظة والمستوردة من كاش النظام المحلي
                var cachedLogs = LoadCachedPunches();
                if (cachedLogs.Count > 0)
                {
                    var existingKeys = new HashSet<string>(allRawLogs.Select(x => $"{x.EnrollNumber}_{x.PunchTime:yyyyMMddHHmm}"));
                    foreach (var c in cachedLogs)
                    {
                        string key = $"{c.EnrollNumber}_{c.PunchTime:yyyyMMddHHmm}";
                        if (!existingKeys.Contains(key))
                        {
                            existingKeys.Add(key);
                            if (employeeNames.ContainsKey(c.EnrollNumber))
                                c.EmployeeName = employeeNames[c.EnrollNumber];
                            else if (string.IsNullOrEmpty(c.EmployeeName))
                                c.EmployeeName = $"موظف [{c.EnrollNumber}]";

                            allRawLogs.Add(c);
                        }
                    }
                }

                // حفظ الحركات في الكاش لضمان بقائها
                if (allRawLogs.Count > 0)
                {
                    SavePunchesToCache(allRawLogs);
                }

                // 5. تطبيق الفرز والتجميع التتابعي (FIFO Matching)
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
                if (zk != null)
                {
                    try { zk.EnableDevice(1, true); } catch { }
                }
            }
        }

        /// <summary>
        /// استيراد ومعالجة حركات الحضور والانصراف من أي ملف DAT خارجي مباشرة
        /// </summary>
        public bool ImportAndProcessFromDatFile(string filePath, int duplicateThresholdMinutes,
            out List<RawLogRecord> allRawLogs, out List<DailyAttendanceModel> processedRecords, out string errorMessage)
        {
            allRawLogs = new List<RawLogRecord>();
            processedRecords = new List<DailyAttendanceModel>();
            errorMessage = string.Empty;

            if (!File.Exists(filePath))
            {
                errorMessage = "الملف المحدد غير موجود.";
                return false;
            }

            try
            {
                string dbError;
                var employeeNames = DbHelper.GetEmployeesLookup(out dbError) ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                using (var sr = new StreamReader(filePath, System.Text.Encoding.UTF8))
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

                        if (DateTime.TryParse(parts[1].Trim(), out punchDt))
                        {
                            if (parts.Length >= 3 && DateTime.TryParse($"{parts[1].Trim()} {parts[2].Trim()}", out DateTime fullDt))
                                punchDt = fullDt;
                            isPunch = true;
                        }
                        else if (parts.Length >= 3 && DateTime.TryParse($"{parts[1].Trim()} {parts[2].Trim()}", out punchDt))
                        {
                            isPunch = true;
                        }
                        else if (parts.Length >= 8 && DateTime.TryParse(parts[7].Trim(), out punchDt))
                        {
                            isPunch = true;
                        }

                        if (isPunch)
                        {
                            string empName = employeeNames.ContainsKey(enroll)
                                ? employeeNames[enroll]
                                : (parts.Length > 3 && !string.IsNullOrWhiteSpace(parts[3]) ? parts[3].Trim() : $"موظف [{enroll}]");

                            allRawLogs.Add(new RawLogRecord
                            {
                                EnrollNumber = enroll,
                                EmployeeName = empName,
                                PunchTime = punchDt,
                                VerifyMode = 1
                            });
                        }
                    }
                }

                if (allRawLogs.Count == 0)
                {
                    errorMessage = "الملف لا يحتوي على أي حركات دخول أو خروج صالحة.";
                    return false;
                }

                // حفظ الحركات المستوردة في الكاش
                SavePunchesToCache(allRawLogs);

                // معالجة دورات الدوام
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

        #endregion

        #region التصفية والفرز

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

        #endregion
    }
}
