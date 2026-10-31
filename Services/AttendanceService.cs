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
        #region دوال مساعدة لتنظيف ومطابقة الأسماء

        /// <summary>
        /// تنظيف السلاسل النصية القادمة من أجهزة البصمة وإزالة الأحرف الصفرية (\0) والمسافات الزائدة
        /// </summary>
        private static string CleanZkString(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return s.Trim().Trim('\0', ' ', '\t', '\r', '\n');
        }

        /// <summary>
        /// التحقق من صلاحية الاسم (أنه ليس فارغاً ولا نصاً افتراضياً مثل "بدون اسم")
        /// </summary>
        private static bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            string cleaned = CleanZkString(name);
            if (string.IsNullOrWhiteSpace(cleaned)) return false;
            if (cleaned.Equals("بدون اسم", StringComparison.OrdinalIgnoreCase)) return false;
            if (cleaned.StartsWith("موظف [", StringComparison.OrdinalIgnoreCase) && cleaned.EndsWith("]")) return false;
            return true;
        }

        /// <summary>
        /// البحث الذكي عن اسم الموظف في القاموس مع دعم الأرقام ذات الأصفار على اليسار (Leading Zeros)
        /// </summary>
        public static string FindNameInLookup(Dictionary<string, string> dict, string enrollNumber)
        {
            if (dict == null || dict.Count == 0 || string.IsNullOrWhiteSpace(enrollNumber))
                return null;

            string clean = enrollNumber.Trim();

            // 1. مطابقة مباشرة
            if (dict.TryGetValue(clean, out string direct) && IsValidName(direct))
                return CleanZkString(direct);

            // 2. مطابقة بالرقم بعد إزالة الأصفار على اليسار (Leading Zeros)
            string unpadded = clean.TrimStart('0');
            if (string.IsNullOrEmpty(unpadded)) unpadded = "0";

            if (dict.TryGetValue(unpadded, out string unpaddedName) && IsValidName(unpaddedName))
                return CleanZkString(unpaddedName);

            // 3. مطابقة عددية رقمية (إذا كانت المفاتيح بأصفار تكميلية مثل 0001 و 1)
            if (int.TryParse(clean, out int intVal))
            {
                string intStr = intVal.ToString();
                if (dict.TryGetValue(intStr, out string intName) && IsValidName(intName))
                    return CleanZkString(intName);

                foreach (var kvp in dict)
                {
                    if (int.TryParse(kvp.Key, out int keyInt) && keyInt == intVal && IsValidName(kvp.Value))
                        return CleanZkString(kvp.Value);
                }
            }

            return null;
        }

        /// <summary>
        /// تحديد اسم الموظف بالأولوية: قاعدة بيانات SQL -> ذاكرة جهاز البصمة -> استعلام مباشر من الجهاز -> اسم افتراضي
        /// </summary>
        private static string ResolveEmployeeName(string enrollNumber, Dictionary<string, string> dbNames, Dictionary<string, string> deviceNames, CZKEMClass zk)
        {
            string cleanNum = enrollNumber?.Trim() ?? "";

            // 1. الفحص من قاعدة بيانات SQL Server أولاً
            string name = FindNameInLookup(dbNames, cleanNum);
            if (!string.IsNullOrEmpty(name)) return name;

            // 2. الفحص من أسماء جهاز البصمة المحملة مسبقاً
            name = FindNameInLookup(deviceNames, cleanNum);
            if (!string.IsNullOrEmpty(name)) return name;

            // 3. محاولة استعلام مباشر من جهاز البصمة للمستخدم المحدد كخيار إضافي
            if (zk != null && !string.IsNullOrWhiteSpace(cleanNum))
            {
                try
                {
                    string devName = "", devPwd = "";
                    int devPriv = 0;
                    bool devEn = false;
                    if (zk.SSR_GetUserInfo(1, cleanNum, out devName, out devPwd, out devPriv, out devEn))
                    {
                        string cleaned = CleanZkString(devName);
                        if (IsValidName(cleaned))
                        {
                            if (deviceNames != null) deviceNames[cleanNum] = cleaned;
                            return cleaned;
                        }
                    }
                }
                catch { }

                try
                {
                    if (int.TryParse(cleanNum, out int enrollInt))
                    {
                        string devName = "", devPwd = "";
                        int devPriv = 0;
                        bool devEn = false;
                        if (zk.GetUserInfo(1, enrollInt, ref devName, ref devPwd, ref devPriv, ref devEn))
                        {
                            string cleaned = CleanZkString(devName);
                            if (IsValidName(cleaned))
                            {
                                if (deviceNames != null) deviceNames[cleanNum] = cleaned;
                                return cleaned;
                            }
                        }
                    }
                }
                catch { }
            }

            // 4. في حال عدم وجود الاسم في أي مكان
            return $"موظف [{cleanNum}]";
        }

        #endregion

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
                Dictionary<string, string> dbNames = DbHelper.GetEmployeesLookup(out dbError);
                if (dbNames == null)
                    dbNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                Dictionary<string, string> deviceNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                zk.EnableDevice(1, false);

                // 2. سحب جميع المستخدمين والأسماء المسجلة على جهاز البصمة
                try
                {
                    zk.ReadAllUserID(1);
                    string devNum, devName, devPwd;
                    int devPriv;
                    bool devEn;
                    while (zk.SSR_GetAllUserInfo(1, out devNum, out devName, out devPwd, out devPriv, out devEn))
                    {
                        if (!string.IsNullOrWhiteSpace(devNum))
                        {
                            string cNum = devNum.Trim();
                            string cName = CleanZkString(devName);
                            if (IsValidName(cName))
                            {
                                deviceNames[cNum] = cName;
                            }
                        }
                    }

                    // دعم أجهزة البصمة القديمة (Black & White) إذا لم يتم جلب أسماء عبر SSR_GetAllUserInfo
                    if (deviceNames.Count == 0)
                    {
                        int enrollInt = 0;
                        string legacyName = "", legacyPwd = "";
                        int legacyPriv = 0;
                        bool legacyEn = false;
                        while (zk.GetAllUserInfo(1, ref enrollInt, ref legacyName, ref legacyPwd, ref legacyPriv, ref legacyEn))
                        {
                            string cNum = enrollInt.ToString();
                            string cName = CleanZkString(legacyName);
                            if (IsValidName(cName))
                            {
                                deviceNames[cNum] = cName;
                            }
                        }
                    }
                }
                catch { }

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

                        string empName = ResolveEmployeeName(enrollNumber, dbNames, deviceNames, zk);

                        allRawLogs.Add(new RawLogRecord
                        {
                            EnrollNumber = enrollNumber,
                            EmployeeName = empName,
                            PunchTime = punchTime,
                            VerifyMode = verifyMode
                        });
                    }

                    // في حال عدم جلب أي حركات بالدالة الحديثة، قراءة الحركات بالدالة المتوافقة (GetGeneralLogData)
                    if (allRawLogs.Count == 0)
                    {
                        int dwEnrollNumber = 0;
                        int dwVerifyMode = 0, dwInOutMode = 0, dwYear = 0, dwMonth = 0, dwDay = 0, dwHour = 0, dwMinute = 0, dwSecond = 0, dwWorkCode = 0;
                        while (zk.GetGeneralLogData(1, ref dwEnrollNumber, ref dwVerifyMode, ref dwInOutMode,
                                                    ref dwYear, ref dwMonth, ref dwDay, ref dwHour, ref dwMinute, ref dwSecond, ref dwWorkCode))
                        {
                            string enrollStr = dwEnrollNumber.ToString();
                            DateTime punchTime;
                            try
                            {
                                punchTime = new DateTime(dwYear, dwMonth, dwDay, dwHour, dwMinute, dwSecond);
                            }
                            catch { continue; }

                            string empName = ResolveEmployeeName(enrollStr, dbNames, deviceNames, zk);

                            allRawLogs.Add(new RawLogRecord
                            {
                                EnrollNumber = enrollStr,
                                EmployeeName = empName,
                                PunchTime = punchTime,
                                VerifyMode = dwVerifyMode
                            });
                        }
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

                var seenRecords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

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

                        DateTime punchDt = DateTime.MinValue;
                        bool isPunch = false;
                        int verifyMode = 1;
                        string empName = "";

                        // 1. صيغة ملف قوالب البصمات (8 أعمدة: الرقم | الإصبع | القالب | الاسم | الصلاحية | البطاقة | الرمز | التاريخ)
                        if (parts.Length >= 8)
                        {
                            if (DateTime.TryParse(parts[7].Trim(), out DateTime parsedDt))
                            {
                                punchDt = parsedDt;
                            }
                            else
                            {
                                // في حال خلو خانة التاريخ من ملف القوالب، يتم إدراجه بتاريخ اليوم لضمان ظهوره في الكشف وعدم استبعاده
                                punchDt = DateTime.Today.AddHours(8);
                            }

                            if (!string.IsNullOrWhiteSpace(parts[3]))
                            {
                                empName = CleanZkString(parts[3]);
                            }

                            isPunch = true;
                        }
                        // 2. صيغة قياسية: الرقم الوظيفي | التاريخ والوقت في عمود واحد
                        else if (DateTime.TryParse(parts[1].Trim(), out punchDt))
                        {
                            if (parts.Length >= 3 && DateTime.TryParse($"{parts[1].Trim()} {parts[2].Trim()}", out DateTime fullDt))
                            {
                                punchDt = fullDt;
                            }
                            isPunch = true;
                        }
                        // 3. صيغة التاريخ مقسم لعمودين (تاريخ في عمود 1 ووقت في عمود 2):
                        else if (parts.Length >= 3 && DateTime.TryParse($"{parts[1].Trim()} {parts[2].Trim()}", out punchDt))
                        {
                            isPunch = true;
                        }
                        else
                        {
                            // فحص مرن لكافة الأعمدة للعثور على أي تاريخ/وقت صالح
                            for (int i = 1; i < parts.Length; i++)
                            {
                                if (DateTime.TryParse(parts[i].Trim(), out punchDt))
                                {
                                    isPunch = true;
                                    break;
                                }
                                if (i + 1 < parts.Length && DateTime.TryParse($"{parts[i].Trim()} {parts[i + 1].Trim()}", out punchDt))
                                {
                                    isPunch = true;
                                    break;
                                }
                            }
                        }

                        if (isPunch && punchDt > DateTime.MinValue)
                        {
                            // منع تكرار نفس البصمة بنفس التوقيت لنفس الموظف (مثلاً إذا احتوى ملف القوالب على عدة أصابع لنفس الشخص)
                            string dedupeKey = $"{enroll}_{punchDt:yyyyMMddHHmmss}";
                            if (!seenRecords.Add(dedupeKey)) continue;

                            string matchedName = FindNameInLookup(employeeNames, enroll);
                            if (!string.IsNullOrEmpty(matchedName))
                            {
                                empName = matchedName;
                            }
                            else if (string.IsNullOrEmpty(empName))
                            {
                                if (parts.Length > 2 && !string.IsNullOrWhiteSpace(parts[2]) && !parts[2].Contains(":") && !DateTime.TryParse(parts[2], out _))
                                    empName = CleanZkString(parts[2]);
                                else if (parts.Length > 3 && !string.IsNullOrWhiteSpace(parts[3]) && !parts[3].Contains(":"))
                                    empName = CleanZkString(parts[3]);
                            }

                            if (string.IsNullOrEmpty(empName) || !IsValidName(empName))
                            {
                                empName = $"موظف [{enroll}]";
                            }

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
                    errorMessage = "الملف لا يحتوي على أي حركات بصمة أو مستخدمين صالحين للعرض.";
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
        /// تصدير وحفظ كامل سجل حركات البصمة في ملف نصي أو DAT خارجي
        /// </summary>
        public bool ExportAttendanceLogsToFile(List<RawLogRecord> rawLogs, string filePath, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (rawLogs == null || rawLogs.Count == 0)
            {
                errorMessage = "لا توجد حركات بصمة معروضة لتصديرها.";
                return false;
            }

            try
            {
                using (var sw = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    foreach (var log in rawLogs)
                    {
                        // صيغة قياسية واضحة ومتوافقة: الرقم الوظيفي | تاريخ ووقت البصمة | اسم الموظف | نوع التحقق
                        sw.WriteLine($"{log.EnrollNumber}|{log.PunchTime:yyyy-MM-dd HH:mm:ss}|{log.EmployeeName}|{log.VerifyMode}");
                    }
                }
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
