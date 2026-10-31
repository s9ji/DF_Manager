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
        /// نقل بيانات المستخدمين وقوالب بصماتهم إلى الجهاز بأقصى سرعة وموثوقية
        /// </summary>
        public UploadTemplatesResult UploadEmployeesToDevice(CZKEMClass zk, List<DeviceEmployeeModel> safeToUpload, Action<int, int, string> progressCallback)
        {
            var result = new UploadTemplatesResult();

            try
            {
                zk.EnableDevice(1, false);

                int fastMethod = 0; // 0 = unknown, 1 = SSR_SetUserTmpStr, 2 = SetUserTmpExStr, 3 = SetUserTmpStr

                for (int i = 0; i < safeToUpload.Count; i++)
                {
                    var emp = safeToUpload[i];
                    string enroll = emp.EnrollNumber?.Trim() ?? "";
                    if (string.IsNullOrEmpty(enroll)) continue;

                    progressCallback?.Invoke(i + 1, safeToUpload.Count, enroll);

                    string targetDeviceName = !string.IsNullOrWhiteSpace(emp.NameOnDevice)
                        ? emp.NameOnDevice.Trim()
                        : (!string.IsNullOrWhiteSpace(emp.EmployeeName) ? emp.EmployeeName.Trim() : "");

                    // 1. تعيين رقم البطاقة قبل حفظ بيانات المستخدم (وفق تسلسل ZK SDK الرسمي)
                    if (!string.IsNullOrEmpty(emp.CardNumber))
                    {
                        try { zk.SetStrCardNumber(emp.CardNumber); } catch { }
                    }

                    // 2. إنشاء / تحديث بيانات المستخدم في الجهاز
                    bool userSetOk = false;
                    try
                    {
                        userSetOk = zk.SSR_SetUserInfo(1, enroll, targetDeviceName, emp.Password ?? "", emp.Privilege, emp.IsEnabled);
                    }
                    catch { }

                    if (!userSetOk && int.TryParse(enroll, out int nEnroll))
                    {
                        try
                        {
                            userSetOk = zk.SetUserInfo(1, nEnroll, targetDeviceName, emp.Password ?? "", emp.Privilege, emp.IsEnabled);
                        }
                        catch { }
                    }

                    // 3. كتابة قوالب البصمات للجهاز باستخدام أسرع مسار متوافق
                    int userFpUploaded = 0;
                    if (emp.FingerprintTemplates != null && emp.FingerprintTemplates.Count > 0)
                    {
                        foreach (var fp in emp.FingerprintTemplates)
                        {
                            if (string.IsNullOrEmpty(fp.Value)) continue;

                            bool uploaded = false;

                            // المحاولة السريعة المباشرة إذا تم التعرف على الطريقة المناسبة للجهاز
                            if (fastMethod == 1)
                            {
                                try { uploaded = zk.SSR_SetUserTmpStr(1, enroll, fp.Key, fp.Value); } catch { }
                            }
                            else if (fastMethod == 2)
                            {
                                try { uploaded = zk.SetUserTmpExStr(1, enroll, fp.Key, 1, fp.Value); } catch { }
                            }
                            else if (fastMethod == 3 && int.TryParse(enroll, out int intEnroll))
                            {
                                try { uploaded = zk.SetUserTmpStr(1, intEnroll, fp.Key, fp.Value); } catch { }
                            }

                            // إذا لم تنجح أو في أول بصمة، نفحص الطرق القياسية بالترتيب
                            if (!uploaded)
                            {
                                try
                                {
                                    if (zk.SSR_SetUserTmpStr(1, enroll, fp.Key, fp.Value))
                                    {
                                        uploaded = true;
                                        fastMethod = 1;
                                    }
                                }
                                catch { }
                            }

                            if (!uploaded)
                            {
                                try
                                {
                                    if (zk.SetUserTmpExStr(1, enroll, fp.Key, 1, fp.Value))
                                    {
                                        uploaded = true;
                                        fastMethod = 2;
                                    }
                                }
                                catch { }
                            }

                            if (!uploaded && int.TryParse(enroll, out int intEnroll2))
                            {
                                try
                                {
                                    if (zk.SetUserTmpStr(1, intEnroll2, fp.Key, fp.Value))
                                    {
                                        uploaded = true;
                                        fastMethod = 3;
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

                    if (userSetOk || userFpUploaded > 0)
                    {
                        result.SuccessUsersCount++;
                    }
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
                    bool deleted = zk.SSR_DeleteEnrollData(1, emp.EnrollNumber, 12);
                    if (!deleted && int.TryParse(emp.EnrollNumber, out int intEnroll))
                    {
                        deleted = zk.DeleteEnrollData(1, intEnroll, 1, 12);
                    }

                    if (deleted)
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
