using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Security;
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
        [HandleProcessCorruptedStateExceptions]
        [SecurityCritical]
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

                // استعلام إحصائيات الجهاز مسبقاً لعرض التقدم بدقة وتفادي المعالجة غير الضرورية
                int totalDeviceUsers = 0;
                int totalDeviceFp = 0;
                int totalDeviceLogs = 0;
                try
                {
                    zk.GetDeviceStatus(1, 2, ref totalDeviceUsers); // إجمالي المستخدمين
                    zk.GetDeviceStatus(1, 1, ref totalDeviceFp);    // إجمالي قوالب البصمات
                    zk.GetDeviceStatus(1, 6, ref totalDeviceLogs);  // إجمالي سجلات الحركات
                }
                catch { }

                // كشف خوارزمية البصمة للجهاز مرة واحدة مسبقاً (Biokey 10 أو Biokey 9) لتسريع القراءة بنسبة 300%
                int detectedAlgo = 0;
                try
                {
                    string fpVer = "";
                    if (zk.GetSysOption(1, "~ZKFPVersion", out fpVer) && !string.IsNullOrEmpty(fpVer))
                    {
                        if (fpVer.Trim().StartsWith("10")) detectedAlgo = 10;
                        else if (fpVer.Trim().StartsWith("9")) detectedAlgo = 9;
                    }
                }
                catch { }

                // الخطوة 1: قراءة بيانات المستخدمين وقوالب البصمات فوراً إلى الذاكرة المحلية (أداء فائق السرعة)
                statusCallback?.Invoke(totalDeviceUsers > 0
                    ? $"⏳ جاري سحب بيانات وقوالب المستخدمين ({totalDeviceUsers} مستخدم)..."
                    : "⏳ جاري سحب بيانات وقوالب المستخدمين من ذاكرة الجهاز...");

                zk.ReadAllUserID(1);
                if (totalDeviceFp > 0 || (totalDeviceFp == 0 && totalDeviceUsers == 0))
                {
                    zk.ReadAllTemplate(1);
                }

                string enrollNum, nameOnDevice, password;
                int privilege;
                bool enabled;
                var scannedEmployees = new List<DeviceEmployeeModel>();
                var seenEnrolls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // 1.1 سحب المستخدمين وقوالب البصمات مباشرة أثناء وجودها في ذاكرة الـ RAM
                while (zk.SSR_GetAllUserInfo(1, out enrollNum, out nameOnDevice, out password, out privilege, out enabled))
                {
                    if (string.IsNullOrWhiteSpace(enrollNum)) continue;
                    string cEnroll = enrollNum.Trim();
                    if (!seenEnrolls.Add(cEnroll)) continue;

                    result.TotalScanned++;

                    string cardNumber = "";
                    zk.GetStrCardNumber(out cardNumber);

                    string officialName = "غير مسجل بنظام الموارد البشرية";
                    bool existsInHr = false;
                    string hrName = AttendanceService.FindNameInLookup(hrLookup, cEnroll);
                    if (!string.IsNullOrEmpty(hrName))
                    {
                        officialName = hrName;
                        existsInHr = true;
                    }

                    int fpCount = 0;
                    Dictionary<int, string> userTemplates = new Dictionary<int, string>();

                    if (totalDeviceFp > 0 || (totalDeviceFp == 0 && totalDeviceUsers == 0))
                    {
                        for (int finger = 0; finger < 10; finger++)
                        {
                            string tmpData = "";
                            int tmpLength = 0;
                            int flag = 0;
                            bool gotTmp = false;

                            if (detectedAlgo == 10)
                            {
                                try
                                {
                                    if (zk.GetUserTmpExStr(1, cEnroll, finger, out flag, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                        gotTmp = true;
                                }
                                catch { }
                            }
                            else if (detectedAlgo == 9)
                            {
                                try
                                {
                                    if (zk.SSR_GetUserTmpStr(1, cEnroll, finger, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                        gotTmp = true;
                                }
                                catch { }
                            }
                            else
                            {
                                try
                                {
                                    if (zk.GetUserTmpExStr(1, cEnroll, finger, out flag, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                    {
                                        gotTmp = true;
                                        detectedAlgo = 10;
                                    }
                                }
                                catch { }

                                if (!gotTmp)
                                {
                                    try
                                    {
                                        if (zk.SSR_GetUserTmpStr(1, cEnroll, finger, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                        {
                                            gotTmp = true;
                                            detectedAlgo = 9;
                                        }
                                    }
                                    catch { }
                                }
                            }

                            if (gotTmp && !string.IsNullOrEmpty(tmpData))
                            {
                                fpCount++;
                                userTemplates[finger] = tmpData;
                            }
                        }
                    }

                    scannedEmployees.Add(new DeviceEmployeeModel
                    {
                        IsSelected = false,
                        EnrollNumber = cEnroll,
                        NameOnDevice = nameOnDevice?.Trim().Trim('\0', ' ') ?? "",
                        EmployeeName = officialName,
                        Privilege = privilege,
                        Password = password,
                        IsEnabled = enabled,
                        CardNumber = cardNumber,
                        ExistsInHR = existsInHr,
                        FingerprintCount = fpCount,
                        PunchCountInPeriod = 0,
                        LastPunchTime = null,
                        IsActive = false,
                        StatusText = "لم يبصم إطلاقاً",
                        FingerprintTemplates = userTemplates
                    });
                }

                // 1.2 فحص تكميلي للأجهزة القديمة إذا كان هناك مستخدمون لم تلتقطهم الدالة الحديثة
                if (totalDeviceUsers > 0 && scannedEmployees.Count < totalDeviceUsers)
                {
                    int dwEnrollNumber = 0;
                    string sName = "", sPassword = "";
                    int iPrivilege = 0;
                    bool bEnabled = false;

                    while (zk.GetAllUserInfo(1, ref dwEnrollNumber, ref sName, ref sPassword, ref iPrivilege, ref bEnabled))
                    {
                        string cEnroll = dwEnrollNumber.ToString();
                        if (!seenEnrolls.Add(cEnroll)) continue;

                        result.TotalScanned++;
                        string officialName = "غير مسجل بنظام الموارد البشرية";
                        bool existsInHr = false;
                        string hrName = AttendanceService.FindNameInLookup(hrLookup, cEnroll);
                        if (!string.IsNullOrEmpty(hrName))
                        {
                            officialName = hrName;
                            existsInHr = true;
                        }

                        int fpCount = 0;
                        Dictionary<int, string> userTemplates = new Dictionary<int, string>();

                        if (totalDeviceFp > 0)
                        {
                            for (int finger = 0; finger < 10; finger++)
                            {
                                string tmpData = "";
                                int tmpLength = 0;
                                try
                                {
                                    if (zk.GetUserTmpStr(1, dwEnrollNumber, finger, ref tmpData, ref tmpLength) && !string.IsNullOrEmpty(tmpData))
                                    {
                                        fpCount++;
                                        userTemplates[finger] = tmpData;
                                    }
                                }
                                catch { }
                            }
                        }

                        scannedEmployees.Add(new DeviceEmployeeModel
                        {
                            IsSelected = false,
                            EnrollNumber = cEnroll,
                            NameOnDevice = sName?.Trim().Trim('\0', ' ') ?? "",
                            EmployeeName = officialName,
                            Privilege = iPrivilege,
                            Password = sPassword,
                            IsEnabled = bEnabled,
                            CardNumber = "",
                            ExistsInHR = existsInHr,
                            FingerprintCount = fpCount,
                            PunchCountInPeriod = 0,
                            LastPunchTime = null,
                            IsActive = false,
                            StatusText = "لم يبصم إطلاقاً",
                            FingerprintTemplates = userTemplates
                        });
                    }
                }

                // الخطوة 2: قراءة سجلات الحركات لتحديد آخر حركة وحالة النشاط (فقط إذا كانت الحركات > 0)
                Dictionary<string, DateTime> lastPunchByEmp = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, int> punchCountByEmp = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                if (totalDeviceLogs > 0)
                {
                    statusCallback?.Invoke($"⏳ جاري قراءة سجلات الحركات ({totalDeviceLogs} حركة)...");
                    try
                    {
                        if (zk.ReadGeneralLogData(1))
                        {
                            string logEnrollNumber;
                            int verifyMode, inOutMode, year, month, day, hour, minute, second, workcode = 0;
                            int logIndex = 0;

                            while (zk.SSR_GetGeneralLogData(1, out logEnrollNumber, out verifyMode, out inOutMode,
                                                            out year, out month, out day, out hour, out minute, out second, ref workcode))
                            {
                                logIndex++;
                                if (logIndex % 2500 == 0 && totalDeviceLogs > 0)
                                {
                                    statusCallback?.Invoke($"⏳ جاري قراءة سجلات الحركات ({logIndex} من {totalDeviceLogs})...");
                                }

                                if (string.IsNullOrWhiteSpace(logEnrollNumber)) continue;
                                logEnrollNumber = logEnrollNumber.Trim();

                                DateTime punchDate;
                                try
                                {
                                    punchDate = new DateTime(year, month, day, hour, minute, second);
                                }
                                catch { continue; }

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
                }

                // الخطوة 3: مطابقة الحركات وتطبيق الفلترة في الذاكرة (سريعة جداً)
                DateTime today = DateTime.Now.Date;
                DateTime cutoffDate = today.AddDays(-options.InactiveDays);
                DateTime rangeStart = options.DateFrom.Date;
                DateTime rangeEnd = options.DateTo.Date;

                foreach (var emp in scannedEmployees)
                {
                    DateTime punchValue;
                    if (lastPunchByEmp.TryGetValue(emp.EnrollNumber, out punchValue))
                    {
                        emp.LastPunchTime = punchValue;
                        emp.PunchCountInPeriod = punchCountByEmp.TryGetValue(emp.EnrollNumber, out int pc) ? pc : 0;
                        emp.IsActive = (today - punchValue.Date).Days < 30;

                        int daysInactive = (today - punchValue.Date).Days;
                        if (daysInactive == 0) emp.StatusText = "بصم اليوم";
                        else if (daysInactive == 1) emp.StatusText = "بصم أمس";
                        else emp.StatusText = $"منذ {daysInactive} يوم";
                    }
                    else
                    {
                        emp.LastPunchTime = null;
                        emp.PunchCountInPeriod = 0;
                        emp.IsActive = false;
                        emp.StatusText = "لم يبصم إطلاقاً";
                    }

                    // تطبيق معايير الفلترة
                    if (options.ShowAllUsers)
                    {
                        result.Employees.Add(emp);
                    }
                    else if (options.FilterByDays)
                    {
                        if (emp.LastPunchTime == null || emp.LastPunchTime.Value.Date <= cutoffDate)
                        {
                            result.Employees.Add(emp);
                        }
                        else
                        {
                            result.ActiveExcludedCount++;
                        }
                    }
                    else // options.FilterByDateRange
                    {
                        if (emp.LastPunchTime != null && emp.LastPunchTime.Value.Date >= rangeStart && emp.LastPunchTime.Value.Date <= rangeEnd)
                        {
                            result.Employees.Add(emp);
                        }
                    }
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
        /// حجم الدفعة الواحدة عند استخدام وضع الدفع الجماعي (BeginBatchUpdate)
        /// </summary>
        private const int UploadChunkSize = 100;

        /// <summary>
        /// نقل بيانات المستخدمين وقوالب بصماتهم إلى الجهاز بأقصى سرعة وموثوقية
        /// (دفعات جماعية لبيانات المستخدمين + تثبيت أسرع دالة للقوالب + تحديث واجهة محدود)
        /// </summary>
        public UploadTemplatesResult UploadEmployeesToDevice(CZKEMClass zk, List<DeviceEmployeeModel> safeToUpload, Action<int, int, string> progressCallback)
        {
            var result = new UploadTemplatesResult();

            if (zk == null)
            {
                result.ErrorMessage = "جهاز البصمة غير متصل.";
                return result;
            }
            if (safeToUpload == null || safeToUpload.Count == 0)
                return result;

            // 1) تجهيز القائمة: تجاهل الأرقام الفارغة والمكررة حتى لا يُرسل نفس الموظف مرتين
            var users = new List<DeviceEmployeeModel>(safeToUpload.Count);
            var seenEnroll = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var emp in safeToUpload)
            {
                if (emp == null) continue;
                string enroll = (emp.EnrollNumber ?? string.Empty).Trim();
                if (enroll.Length == 0) continue;
                emp.EnrollNumber = enroll;
                if (seenEnroll.Add(enroll)) users.Add(emp);
            }

            int total = users.Count;
            if (total == 0) return result;

            // وضع الدفع الجماعي مدعوم ومُتحقق منه على الجهاز (بما في ذلك البطاقات)،
            // ويُستخدم دائماً عند توفره مع رجوع تلقائي للكتابة المباشرة عند أي فشل
            bool batchActive = false;
            bool batchVerified = false; // هل تم التأكد من أن الجهاز يحفظ الدفعات فعلياً؟
            int templateMethod = 0; // 0 = غير محدد، 1 = SSR_SetUserTmpStr، 2 = SetUserTmpExStr، 3 = SetUserTmpStr
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            long lastProgressMs = -1000;

            // إبلاغ الواجهة بحد أقصى ~8 مرات في الثانية بدل استدعائها لكل مستخدم
            Action<int> reportProgress = index =>
            {
                if (progressCallback == null) return;
                long now = stopwatch.ElapsedMilliseconds;
                if (index >= total - 1 || now - lastProgressMs >= 120)
                {
                    lastProgressMs = now;
                    progressCallback(index + 1, total, users[index].EnrollNumber);
                }
            };

            try
            {
                try { zk.EnableDevice(1, false); } catch { }

                // 2) تفعيل الدفع الجماعي لبيانات المستخدمين إن كان الجهاز يدعمه
                try { batchActive = zk.BeginBatchUpdate(1, 1); }
                catch { batchActive = false; }

                for (int chunkStart = 0; chunkStart < total; chunkStart += UploadChunkSize)
                {
                    int chunkEnd = Math.Min(chunkStart + UploadChunkSize, total);
                    int chunkCount = chunkEnd - chunkStart;
                    var chunkErrors = new string[chunkCount];

                    if (batchActive)
                    {
                        // 3) تجميع بيانات المستخدمين لهذه الدفعة ثم إرسالها للجهاز مرة واحدة
                        for (int i = chunkStart; i < chunkEnd; i++)
                        {
                            string err;
                            if (!WriteUserInfoToDevice(zk, users[i], out err))
                                chunkErrors[i - chunkStart] = err;
                        }

                        bool committed = false;
                        try { committed = zk.BatchUpdate(1); } catch { committed = false; }

                        // التحقق أن الجهاز حفظ الدفعة فعلاً بقراءة جدول المستخدمين من الجهاز نفسه،
                        // لأن SSR_GetUserInfo تقرأ من ذاكرة SDK المحلية وتُظهر المستخدم حتى قبل حفظه فعلياً.
                        // يتم التحقق من أول دفعة فقط (تكلفة ~1 ثانية مرة واحدة) ثم يُعتمد على نتيجة BatchUpdate.
                        if (committed && !batchVerified)
                        {
                            committed = VerifyBatchCommittedOnDevice(zk, users[chunkStart], users[chunkEnd - 1]);
                            batchVerified = true;
                        }

                        if (!committed)
                        {
                            // الجهاز لا يدعم الدفع الجماعي فعلياً → كتابة مباشرة لهذه الدفعة فقط
                            batchActive = false;
                            try { zk.CancelBatchUpdate(1); } catch { }

                            for (int i = chunkStart; i < chunkEnd; i++)
                            {
                                string err;
                                if (!WriteUserInfoToDevice(zk, users[i], out err))
                                    chunkErrors[i - chunkStart] = err;
                                else
                                    chunkErrors[i - chunkStart] = null;
                            }
                        }

                        // 4) رفع قوالب البصمات بعد تثبيت بيانات الدفعة
                        for (int i = chunkStart; i < chunkEnd; i++)
                        {
                            CompleteUserUpload(zk, users[i], ref templateMethod, result, chunkErrors[i - chunkStart]);
                            reportProgress(i);
                        }
                    }
                    else
                    {
                        for (int i = chunkStart; i < chunkEnd; i++)
                        {
                            string err;
                            bool userOk = WriteUserInfoToDevice(zk, users[i], out err);
                            CompleteUserUpload(zk, users[i], ref templateMethod, result, userOk ? null : err);
                            reportProgress(i);
                        }
                    }
                }

                try { zk.RefreshData(1); } catch { }
                try { zk.Beep(1); } catch { }
            }
            catch (Exception ex)
            {
                result.ErrorMessage = ex.Message;
            }
            finally
            {
                // إنهاء أي وضع دفع جماعي معلّق حتى لا يبقى الجهاز في حالة غير مستقرة
                if (batchActive)
                {
                    try { zk.CancelBatchUpdate(1); } catch { }
                }
                try { zk.EnableDevice(1, true); } catch { }
            }

            return result;
        }

        /// <summary>
        /// كتابة بيانات مستخدم واحد في ذاكرة الجهاز مع ضبط رقم البطاقة الصحيح له
        /// </summary>
        private static bool WriteUserInfoToDevice(CZKEMClass zk, DeviceEmployeeModel emp, out string errorMessage)
        {
            errorMessage = null;

            string name = !string.IsNullOrWhiteSpace(emp.NameOnDevice)
                ? emp.NameOnDevice.Trim()
                : (!string.IsNullOrWhiteSpace(emp.EmployeeName) ? emp.EmployeeName.Trim() : "");
            string password = emp.Password ?? string.Empty;

            // ضبط البطاقة دائماً (حتى الفارغة) لمنع بقاء بطاقة المستخدم السابق في مخزن SDK
            try { zk.SetStrCardNumber((emp.CardNumber ?? string.Empty).Trim()); } catch { }

            try
            {
                if (zk.SSR_SetUserInfo(1, emp.EnrollNumber, name, password, emp.Privilege, emp.IsEnabled))
                    return true;
            }
            catch (Exception ex) { errorMessage = ex.Message; }

            if (int.TryParse(emp.EnrollNumber, out int intEnroll))
            {
                try
                {
                    if (zk.SetUserInfo(1, intEnroll, name, password, emp.Privilege, emp.IsEnabled))
                        return true;
                }
                catch (Exception ex) { errorMessage = ex.Message; }
            }

            if (string.IsNullOrEmpty(errorMessage))
                errorMessage = "لم يقبل الجهاز بيانات المستخدم.";
            return false;
        }

        /// <summary>
        /// رفع قوالب بصمات مستخدم واحد باستخدام الطريقة المثبتة، ثم تجربة البدائل عند الفشل فقط
        /// </summary>
        private static int UploadUserTemplates(CZKEMClass zk, DeviceEmployeeModel emp, ref int templateMethod)
        {
            if (emp.FingerprintTemplates == null || emp.FingerprintTemplates.Count == 0)
                return 0;

            int uploaded = 0;

            foreach (var fp in emp.FingerprintTemplates)
            {
                if (string.IsNullOrEmpty(fp.Value)) continue;
                if (fp.Key < 0 || fp.Key > 9) continue;

                bool ok = templateMethod != 0 && TryUploadTemplate(zk, emp.EnrollNumber, fp.Key, fp.Value, templateMethod);

                if (!ok)
                {
                    for (int method = 1; method <= 3; method++)
                    {
                        if (method == templateMethod) continue;
                        if (TryUploadTemplate(zk, emp.EnrollNumber, fp.Key, fp.Value, method))
                        {
                            ok = true;
                            templateMethod = method;
                            break;
                        }
                    }
                }

                if (ok) uploaded++;
            }

            return uploaded;
        }

        /// <summary>
        /// محاولة رفع قالب بصمة واحدة بطريقة محددة من طرق ZK SDK
        /// </summary>
        private static bool TryUploadTemplate(CZKEMClass zk, string enroll, int fingerIndex, string templateData, int method)
        {
            try
            {
                switch (method)
                {
                    case 1:
                        return zk.SSR_SetUserTmpStr(1, enroll, fingerIndex, templateData);
                    case 2:
                        return zk.SetUserTmpExStr(1, enroll, fingerIndex, 1, templateData);
                    case 3:
                        return int.TryParse(enroll, out int intEnroll) && zk.SetUserTmpStr(1, intEnroll, fingerIndex, templateData);
                }
            }
            catch { }
            return false;
        }

        /// <summary>
        /// التحقق من حفظ أول دفعة فعلياً على الجهاز: وجود المستخدم + مطابقة رقم البطاقة
        /// (يُعاد المحاولة مرتين لأن قراءة جدول الجهاز قد تُرجع نتيجة فارغة مؤقتاً)
        /// </summary>
        private static bool VerifyBatchCommittedOnDevice(CZKEMClass zk, DeviceEmployeeModel firstUser, DeviceEmployeeModel lastUser)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                if (attempt > 0)
                    System.Threading.Thread.Sleep(300);

                string cardOnDevice;
                if (!TryReadUserRowFromDevice(zk, firstUser.EnrollNumber, out cardOnDevice))
                    continue;

                if (!string.Equals((firstUser.CardNumber ?? string.Empty).Trim(), cardOnDevice, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.Equals(firstUser.EnrollNumber, lastUser.EnrollNumber, StringComparison.OrdinalIgnoreCase))
                {
                    if (!TryReadUserRowFromDevice(zk, lastUser.EnrollNumber, out cardOnDevice))
                        continue;

                    if (!string.Equals((lastUser.CardNumber ?? string.Empty).Trim(), cardOnDevice, StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// قراءة صف مستخدم واحد من جدول المستخدمين المحفوظ على الجهاز (قراءة حقيقية من الجهاز وليس من ذاكرة SDK)
        /// </summary>
        private static bool TryReadUserRowFromDevice(CZKEMClass zk, string enroll, out string cardNumber)
        {
            cardNumber = null;
            if (string.IsNullOrWhiteSpace(enroll)) return false;

            const int bufferSize = 262144;
            string data;

            try
            {
                if (!zk.SSR_GetDeviceData(1, out data, bufferSize, "user", "*", "Pin=" + enroll, string.Empty))
                    return false;
            }
            catch { return false; }

            data = (data ?? string.Empty).Trim('\0');
            if (data.Length == 0) return false;

            string[] lines = data.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < lines.Length; i++)
            {
                string[] columns = lines[i].Split(',');
                if (columns.Length > 4 && columns[1].Trim().Equals(enroll, StringComparison.OrdinalIgnoreCase))
                {
                    cardNumber = columns[4].Trim();
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// إكمال رفع مستخدم واحد: القوالب + تحديث العدادات وقائمة الفاشلين
        /// </summary>
        private static void CompleteUserUpload(CZKEMClass zk, DeviceEmployeeModel emp, ref int templateMethod,
            UploadTemplatesResult result, string userInfoError)
        {
            int uploadedTemplates = UploadUserTemplates(zk, emp, ref templateMethod);
            result.TotalTemplatesUploaded += uploadedTemplates;

            if (uploadedTemplates > 0 || string.IsNullOrEmpty(userInfoError))
            {
                result.SuccessUsersCount++;
            }
            else
            {
                string displayName = !string.IsNullOrWhiteSpace(emp.NameOnDevice)
                    ? emp.NameOnDevice
                    : (!string.IsNullOrWhiteSpace(emp.EmployeeName) ? emp.EmployeeName : "بدون اسم");
                result.FailedUsers.Add($"• [{emp.EnrollNumber}] {displayName}");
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

        #endregion

        #region 3. حذف وتطهير بيانات وسجلات البصمات من الجهاز

        /// <summary>
        /// حذف المستخدمين المحددين نهائياً من ذاكرة الجهاز (مع الاحتفاظ بالحركات التاريخية)
        /// </summary>
        public int DeleteEmployeesFromDevice(CZKEMClass zk, List<DeviceEmployeeModel> selectedEmployees, Action<int, int, string> progressCallback, out List<string> deletedIds)
        {
            List<string> failedIds;
            return DeleteEmployeesFromDevice(zk, selectedEmployees, progressCallback, out deletedIds, out failedIds);
        }

        /// <summary>
        /// حذف المستخدمين المحددين نهائياً مع إرجاع قائمة الناجحين والفاشلين
        /// (تجاهل التكرار + تثبيت أسرع دالة حذف + تحديث واجهة محدود + بدون إعادة تحميل كامل للجهاز)
        /// </summary>
        public int DeleteEmployeesFromDevice(CZKEMClass zk, List<DeviceEmployeeModel> selectedEmployees, Action<int, int, string> progressCallback,
            out List<string> deletedIds, out List<string> failedIds)
        {
            deletedIds = new List<string>();
            failedIds = new List<string>();

            if (zk == null || selectedEmployees == null || selectedEmployees.Count == 0)
                return 0;

            // 1) تنظيف القائمة: تجاهل الأرقام الفارغة والمكررة حتى لا يُحذف نفس المستخدم مرتين
            var enrollNumbers = new List<string>(selectedEmployees.Count);
            var seenEnrolls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var emp in selectedEmployees)
            {
                if (emp == null) continue;
                string enroll = (emp.EnrollNumber ?? string.Empty).Trim();
                if (enroll.Length == 0) continue;
                if (seenEnrolls.Add(enroll)) enrollNumbers.Add(enroll);
            }

            int total = enrollNumbers.Count;
            if (total == 0) return 0;

            int deletedCount = 0;
            int deleteMethod = 0; // 0 = غير محدد، 1 = SSR_DeleteEnrollData، 2 = DeleteEnrollData
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            long lastProgressMs = -1000;

            try
            {
                try { zk.EnableDevice(1, false); } catch { }

                for (int i = 0; i < total; i++)
                {
                    string enroll = enrollNumbers[i];

                    if (TryDeleteUserFromDevice(zk, enroll, ref deleteMethod))
                    {
                        deletedCount++;
                        deletedIds.Add(enroll);
                    }
                    else
                    {
                        failedIds.Add(enroll);
                    }

                    // إبلاغ الواجهة بحد أقصى ~8 مرات في الثانية بدل استدعائها لكل مستخدم
                    if (progressCallback != null)
                    {
                        long now = stopwatch.ElapsedMilliseconds;
                        if (i == total - 1 || now - lastProgressMs >= 120)
                        {
                            lastProgressMs = now;
                            progressCallback(i + 1, total, enroll);
                        }
                    }
                }

                // لا حاجة لـ RefreshData هنا: كل مسارات القراءة في النظام تستدعي
                // ReadAllUserID/ReadAllTemplate قبل القراءة، وإعادة تحميل كامل الجهاز تُبطئ العملية بلا داعٍ
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }

            return deletedCount;
        }

        /// <summary>
        /// محاولة حذف مستخدم واحد بأسرع دالة مدعومة، مع تجربة البديل عند الفشل فقط
        /// </summary>
        private static bool TryDeleteUserFromDevice(CZKEMClass zk, string enroll, ref int deleteMethod)
        {
            // نبدأ بالطريقة المثبتة سابقاً (رحلة شبكة واحدة فقط في الحالة الطبيعية)
            if (deleteMethod == 1 && TryDeleteViaSsr(zk, enroll)) return true;
            if (deleteMethod == 2 && TryDeleteViaLegacy(zk, enroll)) return true;

            // إذا لم تُثبت بعد أو فشلت المثبتة، نجرّب الطرق الأخرى
            if (deleteMethod != 1 && TryDeleteViaSsr(zk, enroll))
            {
                deleteMethod = 1;
                return true;
            }

            if (deleteMethod != 2 && TryDeleteViaLegacy(zk, enroll))
            {
                deleteMethod = 2;
                return true;
            }

            return false;
        }

        /// <summary>
        /// حذف مستخدم عبر الدالة الحديثة (تدعم الأرقام النصية الطويلة)
        /// </summary>
        private static bool TryDeleteViaSsr(CZKEMClass zk, string enroll)
        {
            try { return zk.SSR_DeleteEnrollData(1, enroll, 12); }
            catch { return false; }
        }

        /// <summary>
        /// حذف مستخدم عبر الدالة القديمة (للأجهزة التي لا تدعم الدالة الحديثة)
        /// </summary>
        private static bool TryDeleteViaLegacy(CZKEMClass zk, string enroll)
        {
            if (!int.TryParse(enroll, out int intEnroll)) return false;
            try { return zk.DeleteEnrollData(1, intEnroll, 1, 12); }
            catch { return false; }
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

        #endregion

        #region 4. تصدير واستيراد ملفات Excel و DAT

        /// <summary>
        /// تصدير المستخدمين المحددين مع قوالب البصمات العشرة إلى ملف Excel شامل
        /// </summary>
        public void ExportConsolidationToExcel(List<DeviceEmployeeModel> employees, string filePath)
        {
            Helpers.ConsolidationExcelHelper.ExportConsolidationToExcel(employees, filePath);
        }

        /// <summary>
        /// استيراد المستخدمين وقوالب بصماتهم من ملف Excel
        /// </summary>
        public List<DeviceEmployeeModel> ImportEmployeesFromExcel(string filePath)
        {
            return Helpers.ConsolidationExcelHelper.ImportEmployeesFromExcel(filePath);
        }

        /// <summary>
        /// تصدير قوالب وحركات بصمات الدخول والخروج إلى ملف نصي (.dat)
        /// </summary>
        public void ExportTemplatesToDat(List<DeviceEmployeeModel> employees, string filePath)
        {
            Helpers.DatFileHelper.ExportTemplatesToDat(employees, filePath);
        }

        /// <summary>
        /// استيراد المستخدمين وقوالب بصماتهم من ملف حزمة DAT
        /// </summary>
        public List<DeviceEmployeeModel> ImportTemplatesFromDat(string filePath)
        {
            return Helpers.DatFileHelper.ImportTemplatesFromDat(filePath);
        }

        #endregion
    }
}
