using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using DF_Manager.Models;
using zkemkeeper;

namespace DF_Manager.Services
{
    /// <summary>
    /// خدمة معالجة عمليات تطهير البصمات، فحص خمول المستخدمين، استيراد وتصدير النسخ الاحتياطية
    /// </summary>
    public class ConsolidationService
    {
        #region 1. قراءة وفحص الجهاز وفرز الخاملين

        /// <summary>
        /// فحص وقراءة مستخدمي الجهاز وتطبيق شروط خمول البصمات ومطابقة الأسماء مع قاعدة بيانات HR
        /// </summary>
        public ConsolidationScanResult ScanDeviceEmployees(CZKEMClass zk, ConsolidationFilterOptions options, Action<string> statusCallback = null)
        {
            var result = new ConsolidationScanResult();
            var timer = System.Diagnostics.Stopwatch.StartNew();

            statusCallback?.Invoke("⏳ جاري الاستعلام من قاعدة بيانات نظام الموارد البشرية (HR)...");

            string dbError;
            Dictionary<string, string> hrLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var lookup = DbHelper.GetEmployeesLookup(out dbError);
                if (lookup != null) hrLookup = lookup;
            }
            catch { }

            try
            {
                zk.EnableDevice(1, false);

                Dictionary<string, DateTime> lastPunchByEmp = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, int> punchCountByEmp = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                // نقرأ الحركات التاريخية دائماً لتحديد آخر حركة وحالة نشاط كل موظف
                statusCallback?.Invoke("⏳ جاري قراءة الحركات وسجلات الحضور لحساب النشاط وتاريخ آخر حركة...");

                try
                {
                    if (zk.ReadGeneralLogData(1))
                    {
                        string logEnrollNumber;
                        int verifyMode, inOutMode, year, month, day, hour, minute, second, workcode = 0;

                        while (zk.SSR_GetGeneralLogData(1, out logEnrollNumber, out verifyMode, out inOutMode,
                                                        out year, out month, out day, out hour, out minute, out second, ref workcode))
                        {
                            if (string.IsNullOrWhiteSpace(logEnrollNumber)) continue;
                            logEnrollNumber = logEnrollNumber.Trim();

                            DateTime punchDate;
                            try
                            {
                                punchDate = new DateTime(year, month, day, hour, minute, second);
                            }
                            catch
                            {
                                continue;
                            }

                            DateTime previousPunch;
                            if (lastPunchByEmp.TryGetValue(logEnrollNumber, out previousPunch))
                            {
                                if (punchDate > previousPunch)
                                    lastPunchByEmp[logEnrollNumber] = punchDate;

                                punchCountByEmp[logEnrollNumber]++;
                            }
                            else
                            {
                                lastPunchByEmp.Add(logEnrollNumber, punchDate);
                                punchCountByEmp.Add(logEnrollNumber, 1);
                            }
                        }
                    }
                }
                catch { }

                statusCallback?.Invoke("⏳ جاري سحب بيانات المستخدمين وقوالب البصمات من ذاكرة الجهاز...");

                zk.ReadAllUserID(1);
                zk.ReadAllTemplate(1);

                string enrollNum, nameOnDevice, password;
                int privilege;
                bool enabled;

                DateTime today = DateTime.Now.Date;
                DateTime cutoffDate = today.AddDays(-options.InactiveDays);
                DateTime rangeStart = options.DateFrom.Date;
                DateTime rangeEnd = options.DateTo.Date;

                while (zk.SSR_GetAllUserInfo(1, out enrollNum, out nameOnDevice, out password, out privilege, out enabled))
                {
                    result.TotalScanned++;
                    if (string.IsNullOrWhiteSpace(enrollNum)) continue;
                    enrollNum = enrollNum.Trim();

                    DateTime punchValue;
                    DateTime? lastPunch = lastPunchByEmp.TryGetValue(enrollNum, out punchValue) ? punchValue : (DateTime?)null;

                    int punchCount;
                    if (!punchCountByEmp.TryGetValue(enrollNum, out punchCount)) punchCount = 0;

                    bool isCandidate = false;
                    string statusDisplay = "";

                    // تطبيق منطق الفرز
                    if (options.ShowAllUsers)
                    {
                        isCandidate = true;
                        if (lastPunch == null)
                        {
                            statusDisplay = "لم يبصم إطلاقاً";
                        }
                        else
                        {
                            int daysInactive = (today - lastPunch.Value.Date).Days;
                            if (daysInactive == 0) statusDisplay = "بصم اليوم";
                            else if (daysInactive == 1) statusDisplay = "بصم أمس";
                            else statusDisplay = $"منذ {daysInactive} يوم";
                        }
                    }
                    else if (options.FilterByDays)
                    {
                        if (lastPunch == null)
                        {
                            isCandidate = true;
                            statusDisplay = "لم يبصم إطلاقاً";
                        }
                        else if (lastPunch.Value.Date <= cutoffDate)
                        {
                            isCandidate = true;
                            int daysInactive = (today - lastPunch.Value.Date).Days;
                            statusDisplay = $"غير نشط منذ {daysInactive} يوم";
                        }
                        else
                        {
                            result.ActiveExcludedCount++;
                            continue;
                        }
                    }
                    else // options.FilterByDateRange
                    {
                        if (lastPunch != null && lastPunch.Value.Date >= rangeStart && lastPunch.Value.Date <= rangeEnd)
                        {
                            isCandidate = true;
                            statusDisplay = $"آخر حركة: {lastPunch.Value:yyyy/MM/dd}";
                        }
                        else
                        {
                            continue;
                        }
                    }

                    if (!isCandidate) continue;

                    string cardNumber = "";
                    zk.GetStrCardNumber(out cardNumber);

                    string officialName = "غير مسجل بنظام الموارد البشرية";
                    bool existsInHr = false;

                    string hrName;
                    if (hrLookup.TryGetValue(enrollNum, out hrName))
                    {
                        officialName = hrName;
                        existsInHr = true;
                    }

                    int fpCount = 0;
                    Dictionary<int, string> userTemplates = new Dictionary<int, string>();

                    for (int finger = 0; finger < 10; finger++)
                    {
                        string tmpData = "";
                        int tmpLength = 0;
                        int flag = 0;
                        bool gotTmp = false;

                        // 1. دعم خوارزمية Biokey 10.0 الحديثة عبر GetUserTmpExStr
                        try
                        {
                            if (zk.GetUserTmpExStr(1, enrollNum, finger, out flag, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                            {
                                gotTmp = true;
                            }
                        }
                        catch { }

                        // 2. دعم خوارزمية Biokey 9.0 عبر SSR_GetUserTmpStr
                        if (!gotTmp)
                        {
                            try
                            {
                                if (zk.SSR_GetUserTmpStr(1, enrollNum, finger, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                {
                                    gotTmp = true;
                                }
                            }
                            catch { }
                        }

                        // 3. دعم الأجهزة القديمة عبر GetUserTmpStr
                        if (!gotTmp && int.TryParse(enrollNum, out int intEnroll))
                        {
                            try
                            {
                                if (zk.GetUserTmpStr(1, intEnroll, finger, ref tmpData, ref tmpLength) && !string.IsNullOrEmpty(tmpData))
                                {
                                    gotTmp = true;
                                }
                            }
                            catch { }
                        }

                        if (gotTmp && !string.IsNullOrEmpty(tmpData))
                        {
                            fpCount++;
                            userTemplates[finger] = tmpData;
                        }
                    }

                    result.Employees.Add(new DeviceEmployeeModel
                    {
                        IsSelected = false,
                        EnrollNumber = enrollNum,
                        NameOnDevice = nameOnDevice?.Trim() ?? "",
                        EmployeeName = officialName,
                        Privilege = privilege,
                        Password = password,
                        IsEnabled = enabled,
                        CardNumber = cardNumber,
                        ExistsInHR = existsInHr,
                        FingerprintCount = fpCount,
                        PunchCountInPeriod = punchCount,
                        LastPunchTime = lastPunch,
                        IsActive = (lastPunch != null && (today - lastPunch.Value.Date).Days < 30),
                        StatusText = statusDisplay,
                        FingerprintTemplates = userTemplates
                    });
                }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
                timer.Stop();
                result.ElapsedTime = timer.Elapsed;
            }

            return result;
        }

        #endregion

        #region 2. فحص التعارضات ونقل قوالب البصمات للجهاز

        /// <summary>
        /// فحص الأرقام الوظيفية على الجهاز للتأكد من عدم وجود تضارب قبل النقل
        /// </summary>
        public UploadTemplatesResult CheckConflicts(CZKEMClass zk, List<DeviceEmployeeModel> selectedEmployees)
        {
            var result = new UploadTemplatesResult();

            HashSet<string> existingEnrollNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            zk.ReadAllUserID(1);
            string chkEnroll, chkDevName, chkPwd;
            int chkPriv;
            bool chkEnabled;

            while (zk.SSR_GetAllUserInfo(1, out chkEnroll, out chkDevName, out chkPwd, out chkPriv, out chkEnabled))
            {
                if (!string.IsNullOrEmpty(chkEnroll))
                {
                    existingEnrollNumbers.Add(chkEnroll.Trim());
                }
            }

            foreach (var emp in selectedEmployees)
            {
                if (existingEnrollNumbers.Contains(emp.EnrollNumber))
                {
                    string displayName = !string.IsNullOrEmpty(emp.NameOnDevice)
                        ? emp.NameOnDevice
                        : (!string.IsNullOrEmpty(emp.EmployeeName) ? emp.EmployeeName : "بدون اسم");

                    result.ConflictedUsers.Add($"• الرقم الوظيفي: [{emp.EnrollNumber}] - {displayName}");
                }
                else
                {
                    result.SafeToUpload.Add(emp);
                }
            }

            return result;
        }

        /// <summary>
        /// نقل بيانات المستخدمين وقوالب بصماتهم إلى الجهاز
        /// </summary>
        public UploadTemplatesResult UploadEmployeesToDevice(CZKEMClass zk, List<DeviceEmployeeModel> safeToUpload, Action<int, int, string> progressCallback)
        {
            var result = new UploadTemplatesResult();

            try
            {
                zk.EnableDevice(1, false);

                // فحص المستخدمين المسجلين مسبقاً على الجهاز
                var existingEnrollNumbers = GetDeviceExistingUsers(zk);
                var punchesToCache = new List<RawLogRecord>();

                for (int i = 0; i < safeToUpload.Count; i++)
                {
                    var emp = safeToUpload[i];
                    progressCallback?.Invoke(i + 1, safeToUpload.Count, emp.EnrollNumber);

                    bool alreadyExists = existingEnrollNumbers.Contains(emp.EnrollNumber.Trim());

                    // إذا لم يكن الموظف مسجلاً على الجهاز مطلقاً، ننشئ له السجل حتى يرتبط به قالب البصمة
                    // أما إذا كان مسجلاً مسبقاً، فنحافظ على بياناته بالكامل دون تعديل أو تحديث
                    if (!alreadyExists)
                    {
                        string targetDeviceName = !string.IsNullOrWhiteSpace(emp.NameOnDevice) ? emp.NameOnDevice.Trim() : "";
                        zk.SSR_SetUserInfo(1, emp.EnrollNumber, targetDeviceName, emp.Password ?? "", emp.Privilege, emp.IsEnabled);

                        if (!string.IsNullOrEmpty(emp.CardNumber))
                        {
                            zk.SetStrCardNumber(emp.CardNumber);
                        }
                    }

                    int userFpUploaded = 0;
                    if (emp.FingerprintTemplates != null)
                    {
                        foreach (var fp in emp.FingerprintTemplates)
                        {
                            bool uploaded = false;

                            // 1. تجربة الرفع بخوارزمية Biokey 10
                            try
                            {
                                if (zk.SetUserTmpExStr(1, emp.EnrollNumber, fp.Key, 1, fp.Value))
                                {
                                    uploaded = true;
                                }
                            }
                            catch { }

                            // 2. تجربة الرفع بخوارزمية Biokey 9 القياسية
                            if (!uploaded)
                            {
                                try
                                {
                                    if (zk.SSR_SetUserTmpStr(1, emp.EnrollNumber, fp.Key, fp.Value))
                                    {
                                        uploaded = true;
                                    }
                                }
                                catch { }
                            }

                            // 3. تجربة الرفع للأجهزة القديمة
                            if (!uploaded && int.TryParse(emp.EnrollNumber, out int intEnroll))
                            {
                                try
                                {
                                    if (zk.SetUserTmpStr(1, intEnroll, fp.Key, fp.Value))
                                    {
                                        uploaded = true;
                                    }
                                }
                                catch { }
                            }

                            if (uploaded)
                            {
                                userFpUploaded++;
                                result.TotalTemplatesUploaded++;
                            }
                        }
                    }

                    // حفظ أوقات حركات البصمة في كاش النظام ومحاولة إرسالها للجهاز
                    if (emp.LastPunchTime.HasValue)
                    {
                        punchesToCache.Add(new RawLogRecord
                        {
                            EnrollNumber = emp.EnrollNumber,
                            EmployeeName = !string.IsNullOrWhiteSpace(emp.EmployeeName) ? emp.EmployeeName : emp.NameOnDevice,
                            PunchTime = emp.LastPunchTime.Value,
                            VerifyMode = 1
                        });

                        try
                        {
                            string attData = $"{emp.EnrollNumber}\t{emp.LastPunchTime.Value:yyyy-MM-dd HH:mm:ss}\t1\t0\t1\t0\r\n";
                            int outCount = 0;
                            zk.SetDeviceTableData(1, "attlog", attData, "", out outCount);
                        }
                        catch { }
                    }

                    result.SuccessUsersCount++;
                }

                if (punchesToCache.Count > 0)
                {
                    AttendanceService.SavePunchesToCache(punchesToCache);
                }

                zk.RefreshData(1);
                try { zk.Beep(1); } catch { }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }

            return result;
        }

        #endregion

        #region 3. حذف وتطهير بيانات المستخدمين المحددين من الجهاز

        /// <summary>
        /// حذف المستخدمين المحددين نهائياً من ذاكرة الجهاز (مع الاحتفاظ بالحركات التاريخية)
        /// </summary>
        public int DeleteEmployeesFromDevice(CZKEMClass zk, List<DeviceEmployeeModel> selectedEmployees, Action<int, int, string> progressCallback, out List<string> deletedIds)
        {
            deletedIds = new List<string>();
            int deletedCount = 0;

            try
            {
                zk.EnableDevice(1, false);

                for (int i = 0; i < selectedEmployees.Count; i++)
                {
                    var emp = selectedEmployees[i];
                    progressCallback?.Invoke(i + 1, selectedEmployees.Count, emp.EnrollNumber);

                    // 12 تعني حذف بيانات المستخدم وبصماته من الذاكرة
                    if (zk.SSR_DeleteEnrollData(1, emp.EnrollNumber, 12))
                    {
                        deletedCount++;
                        deletedIds.Add(emp.EnrollNumber);
                    }
                }

                zk.RefreshData(1);
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }

            return deletedCount;
        }

        #endregion

        #region 4. تصدير واستيراد ملفات Excel مع قوالب البصمات العشرة

        /// <summary>
        /// تصدير المستخدمين المحددين مع قوالب البصمات العشرة إلى ملف Excel شامل
        /// </summary>
        public void ExportConsolidationToExcel(List<DeviceEmployeeModel> employees, string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var wsUsers = workbook.Worksheets.Add("المستخدمين والبصمات");
                wsUsers.RightToLeft = true;

                string[] headers = new string[]
                {
                    "الرقم الوظيفي",
                    "اسم المستخدم على الجهاز",
                    "اسم الموظف في نظام الموارد البشرية",
                    "كود الصلاحية",
                    "نوع الصلاحية",
                    "كلمة المرور",
                    "رقم البطاقة",
                    "حالة التفعيل",
                    "عدد البصمات",
                    "تاريخ آخر حركة",
                    "مدة عدم النشاط",
                    "قالب بصمة 0", "قالب بصمة 1", "قالب بصمة 2", "قالب بصمة 3", "قالب بصمة 4",
                    "قالب بصمة 5", "قالب بصمة 6", "قالب بصمة 7", "قالب بصمة 8", "قالب بصمة 9"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = wsUsers.Cell(1, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontName = "Tahoma";
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(30, 41, 59);
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                }

                int rowIdx = 2;
                foreach (var emp in employees)
                {
                    wsUsers.Cell(rowIdx, 1).SetValue(emp.EnrollNumber);
                    wsUsers.Cell(rowIdx, 2).SetValue(emp.NameOnDevice ?? "");
                    wsUsers.Cell(rowIdx, 3).SetValue(emp.EmployeeName ?? "");
                    wsUsers.Cell(rowIdx, 4).SetValue(emp.Privilege);
                    wsUsers.Cell(rowIdx, 5).SetValue(emp.PrivilegeText);
                    wsUsers.Cell(rowIdx, 6).SetValue(emp.Password ?? "");
                    wsUsers.Cell(rowIdx, 7).SetValue(emp.CardNumber ?? "");
                    wsUsers.Cell(rowIdx, 8).SetValue(emp.IsEnabled ? "مفعل" : "معطل");
                    wsUsers.Cell(rowIdx, 9).SetValue(emp.FingerprintCount);
                    wsUsers.Cell(rowIdx, 10).SetValue(emp.LastPunchTime.HasValue ? emp.LastPunchTime.Value.ToString("yyyy/MM/dd HH:mm") : "لا يوجد");
                    wsUsers.Cell(rowIdx, 11).SetValue(emp.StatusText ?? "");

                    for (int finger = 0; finger < 10; finger++)
                    {
                        string template = emp.FingerprintTemplates != null && emp.FingerprintTemplates.ContainsKey(finger)
                            ? emp.FingerprintTemplates[finger]
                            : "";
                        wsUsers.Cell(rowIdx, 12 + finger).SetValue(template);
                    }

                    rowIdx++;
                }

                wsUsers.Columns().AdjustToContents();
                if (wsUsers.RangeUsed() != null)
                {
                    wsUsers.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    wsUsers.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    wsUsers.RangeUsed().Style.Border.OutsideBorderColor = XLColor.FromArgb(203, 213, 225);
                    wsUsers.RangeUsed().Style.Border.InsideBorderColor = XLColor.FromArgb(226, 232, 240);
                }

                workbook.SaveAs(filePath);
            }
        }

        /// <summary>
        /// استيراد المستخدمين وقوالب بصماتهم من ملف Excel
        /// </summary>
        public List<DeviceEmployeeModel> ImportEmployeesFromExcel(string filePath)
        {
            var list = new List<DeviceEmployeeModel>();

            using (var workbook = new XLWorkbook(filePath))
            {
                var ws = workbook.Worksheets.FirstOrDefault();
                if (ws == null) return list;

                var rows = ws.RangeUsed().RowsUsed().Skip(1).ToList();

                foreach (var row in rows)
                {
                    string enroll = row.Cell(1).GetString().Trim();
                    if (string.IsNullOrEmpty(enroll)) continue;

                    string devName = row.Cell(2).GetString().Trim();
                    string hrName = row.Cell(3).GetString().Trim();

                    int privilege = 0;
                    int.TryParse(row.Cell(4).GetString().Trim(), out privilege);

                    string pwd = row.Cell(6).GetString().Trim();
                    string card = row.Cell(7).GetString().Trim();
                    string enabledStr = row.Cell(8).GetString().Trim();
                    bool isEnabled = (enabledStr != "معطل");

                    Dictionary<int, string> templates = new Dictionary<int, string>();
                    int fpCount = 0;

                    for (int finger = 0; finger < 10; finger++)
                    {
                        string tmp = row.Cell(12 + finger).GetString().Trim();
                        if (!string.IsNullOrEmpty(tmp))
                        {
                            templates[finger] = tmp;
                            fpCount++;
                        }
                    }

                    list.Add(new DeviceEmployeeModel
                    {
                        IsSelected = false,
                        EnrollNumber = enroll,
                        NameOnDevice = devName,
                        EmployeeName = hrName,
                        Privilege = privilege,
                        Password = pwd,
                        CardNumber = card,
                        IsEnabled = isEnabled,
                        FingerprintCount = fpCount,
                        StatusText = "مستورد من Excel",
                        FingerprintTemplates = templates
                    });
                }
            }

            return list;
        }

        /// <summary>
        /// تصدير قوالب وحركات بصمات الدخول والخروج إلى ملف نصي (.dat)
        /// </summary>
        public void ExportTemplatesToDat(List<DeviceEmployeeModel> employees, string filePath)
        {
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

        /// <summary>
        /// استيراد قوالب البصمات وحركات الدخول والخروج من ملف DAT (يدعم تنسيق الحركات القياسي وقوالب البصمات)
        /// </summary>
        public List<DeviceEmployeeModel> ImportTemplatesFromDat(string filePath)
        {
            var list = new List<DeviceEmployeeModel>();
            if (!File.Exists(filePath)) return list;

            var empDict = new Dictionary<string, DeviceEmployeeModel>(StringComparer.OrdinalIgnoreCase);

            string dbError;
            Dictionary<string, string> hrLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var lookup = DbHelper.GetEmployeesLookup(out dbError);
                if (lookup != null) hrLookup = lookup;
            }
            catch { }

            using (StreamReader sr = new StreamReader(filePath))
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

                    // 1. فحص إذا كان السطر يمثل حركة حضور وانصراف (رقم الموظف + تاريخ ووقت البصمة)
                    DateTime punchDt;
                    bool isPunch = false;
                    if (DateTime.TryParse(parts[1].Trim(), out punchDt))
                    {
                        if (parts.Length >= 3 && DateTime.TryParse($"{parts[1].Trim()} {parts[2].Trim()}", out DateTime fullDt))
                        {
                            punchDt = fullDt;
                        }
                        isPunch = true;
                    }
                    else if (parts.Length >= 3 && DateTime.TryParse($"{parts[1].Trim()} {parts[2].Trim()}", out punchDt))
                    {
                        isPunch = true;
                    }

                    if (isPunch)
                    {
                        DeviceEmployeeModel emp;
                        if (!empDict.TryGetValue(enroll, out emp))
                        {
                            string hrName = hrLookup.ContainsKey(enroll) ? hrLookup[enroll] : $"موظف [{enroll}]";
                            emp = new DeviceEmployeeModel
                            {
                                IsSelected = false,
                                EnrollNumber = enroll,
                                NameOnDevice = hrName,
                                EmployeeName = hrName,
                                IsEnabled = true,
                                LastPunchTime = punchDt,
                                StatusText = "حركة دخول وخروج (DAT)",
                                ExistsInHR = hrLookup.ContainsKey(enroll),
                                FingerprintTemplates = new Dictionary<int, string>()
                            };
                            empDict.Add(enroll, emp);
                        }
                        else
                        {
                            if (!emp.LastPunchTime.HasValue || punchDt > emp.LastPunchTime.Value)
                                emp.LastPunchTime = punchDt;
                        }
                        continue;
                    }

                    // 2. فحص إذا كان السطر يمثل قالب بصمة بيومترية (رقم الموظف | رقم الإصبع | كود القالب | ...)
                    if (parts.Length >= 3 && int.TryParse(parts[1].Trim(), out int fingerIndex) && fingerIndex >= 0 && fingerIndex <= 9)
                    {
                        string template = parts[2].Trim();

                        DeviceEmployeeModel emp;
                        if (!empDict.TryGetValue(enroll, out emp))
                        {
                            string nameOnDev = parts.Length > 3 ? parts[3].Trim() : "";
                            int priv = parts.Length > 4 && int.TryParse(parts[4].Trim(), out int p) ? p : 0;
                            string card = parts.Length > 5 ? parts[5].Trim() : "";
                            string pwd = parts.Length > 6 ? parts[6].Trim() : "";

                            DateTime? lastPunch = null;
                            if (parts.Length > 7 && !string.IsNullOrWhiteSpace(parts[7]))
                            {
                                if (DateTime.TryParse(parts[7].Trim(), out DateTime dt))
                                    lastPunch = dt;
                            }

                            string hrName = hrLookup.ContainsKey(enroll) ? hrLookup[enroll] : (string.IsNullOrEmpty(nameOnDev) ? $"موظف [{enroll}]" : nameOnDev);

                            emp = new DeviceEmployeeModel
                            {
                                IsSelected = false,
                                EnrollNumber = enroll,
                                NameOnDevice = string.IsNullOrEmpty(nameOnDev) ? hrName : nameOnDev,
                                EmployeeName = hrName,
                                Privilege = priv,
                                Password = pwd,
                                CardNumber = card,
                                IsEnabled = true,
                                LastPunchTime = lastPunch,
                                StatusText = "مستورد من DAT",
                                ExistsInHR = hrLookup.ContainsKey(enroll),
                                FingerprintTemplates = new Dictionary<int, string>()
                            };
                            empDict.Add(enroll, emp);
                        }

                        if (!string.IsNullOrEmpty(template))
                        {
                            emp.FingerprintTemplates[fingerIndex] = template;
                            emp.FingerprintCount = emp.FingerprintTemplates.Count;
                        }
                    }
                }
            }

            return empDict.Values.ToList();
        }

        /// <summary>
        /// مسح وحذف كافة سجلات وحركات بصمات الدخول والخروج من ذاكرة جهاز البصمة
        /// </summary>
        public bool ClearDeviceAttendanceLogs(CZKEMClass zk, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (zk == null)
            {
                errorMessage = "جهاز البصمة غير متصل.";
                return false;
            }

            try
            {
                zk.EnableDevice(1, false);

                // مسح كامل سجلات حركات الحضور والانصراف (بصمات الدخول والخروج)
                bool cleared = zk.ClearGLog(1);
                zk.RefreshData(1);

                try { zk.Beep(1); } catch { }

                return cleared;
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
        /// استخراج كافة الأرقام الوظيفية المسجلة حالياً على جهاز البصمة
        /// </summary>
        public HashSet<string> GetDeviceExistingUsers(CZKEMClass zk)
        {
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (zk == null) return existing;

            try
            {
                zk.ReadAllUserID(1);
                string eNum, dName, pwd;
                int priv;
                bool en;

                while (zk.SSR_GetAllUserInfo(1, out eNum, out dName, out pwd, out priv, out en))
                {
                    if (!string.IsNullOrWhiteSpace(eNum))
                        existing.Add(eNum.Trim());
                }
            }
            catch { }

            return existing;
        }

        /// <summary>
        /// استخراج قائمة بأرقام الموظفين الذين يملكون بصمات مسجلة مسبقاً على الجهاز
        /// </summary>
        public Dictionary<string, HashSet<int>> GetDeviceUsersWithFingerprints(CZKEMClass zk)
        {
            var userFingers = new Dictionary<string, HashSet<int>>(StringComparer.OrdinalIgnoreCase);
            if (zk == null) return userFingers;

            try
            {
                zk.ReadAllUserID(1);
                zk.ReadAllTemplate(1);

                string eNum, dName, pwd;
                int priv;
                bool en;

                while (zk.SSR_GetAllUserInfo(1, out eNum, out dName, out pwd, out priv, out en))
                {
                    if (string.IsNullOrWhiteSpace(eNum)) continue;
                    eNum = eNum.Trim();

                    for (int f = 0; f < 10; f++)
                    {
                        string tmpData = "";
                        int tmpLen = 0, flag = 0;
                        bool hasFp = false;

                        try
                        {
                            if (zk.GetUserTmpExStr(1, eNum, f, out flag, out tmpData, out tmpLen))
                                hasFp = !string.IsNullOrEmpty(tmpData);
                        }
                        catch { }

                        if (!hasFp)
                        {
                            try
                            {
                                if (zk.SSR_GetUserTmpStr(1, eNum, f, out tmpData, out tmpLen))
                                    hasFp = !string.IsNullOrEmpty(tmpData);
                            }
                            catch { }
                        }

                        if (!hasFp && int.TryParse(eNum, out int numericId))
                        {
                            try
                            {
                                if (zk.GetUserTmpStr(1, numericId, f, ref tmpData, ref tmpLen))
                                    hasFp = !string.IsNullOrEmpty(tmpData);
                            }
                            catch { }
                        }

                        if (hasFp)
                        {
                            if (!userFingers.ContainsKey(eNum))
                                userFingers[eNum] = new HashSet<int>();
                            userFingers[eNum].Add(f);
                        }
                    }
                }
            }
            catch { }

            return userFingers;
        }

        /// <summary>
        /// حذف قوالب البصمات فقط من ذاكرة الجهاز مع الإبقاء على حسابات المستخدمين
        /// </summary>
        public int DeleteTemplatesOnlyFromDevice(CZKEMClass zk, List<DeviceEmployeeModel> employees, Action<int, int, string> progressCallback, out List<string> processedIds)
        {
            processedIds = new List<string>();
            int count = 0;

            try
            {
                zk.EnableDevice(1, false);

                for (int i = 0; i < employees.Count; i++)
                {
                    var emp = employees[i];
                    progressCallback?.Invoke(i + 1, employees.Count, emp.EnrollNumber);

                    for (int finger = 0; finger < 10; finger++)
                    {
                        zk.SSR_DelUserTmpExt(1, emp.EnrollNumber, finger);
                    }

                    if (emp.FingerprintTemplates != null)
                        emp.FingerprintTemplates.Clear();
                    emp.FingerprintCount = 0;

                    processedIds.Add(emp.EnrollNumber);
                    count++;
                }

                zk.RefreshData(1);
                try { zk.Beep(1); } catch { }
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }

            return count;
        }

        #endregion
    }
}
