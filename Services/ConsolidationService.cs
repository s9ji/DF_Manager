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

                Dictionary<string, DateTime> lastPunchByEmp = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, int> punchCountByEmp = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                // نقرأ الحركات التاريخية دائماً لتحديد آخر حركة وحالة نشاط كل موظف
                statusCallback?.Invoke(totalDeviceLogs > 0
                    ? $"⏳ جاري قراءة سجلات الحركات ({totalDeviceLogs} حركة)..."
                    : "⏳ جاري قراءة الحركات وسجلات الحضور لحساب النشاط وتاريخ آخر حركة...");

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

                statusCallback?.Invoke(totalDeviceUsers > 0
                    ? $"⏳ جاري سحب بيانات المستخدمين ({totalDeviceUsers} مستخدم)..."
                    : "⏳ جاري سحب بيانات المستخدمين وقوالب البصمات من ذاكرة الجهاز...");

                zk.ReadAllUserID(1);
                if (totalDeviceFp > 0 || totalDeviceFp == 0 && totalDeviceUsers == 0)
                {
                    zk.ReadAllTemplate(1);
                }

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

                    if (totalDeviceUsers > 0)
                    {
                        statusCallback?.Invoke($"⏳ جاري معالجة الموظف ({result.TotalScanned} من {totalDeviceUsers}) - [{enrollNum}]...");
                    }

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

                    // سحب قوالب البصمات فقط إذا كان الجهاز يحتوي على بصمات
                    if (totalDeviceFp > 0 || totalDeviceFp == 0 && totalDeviceUsers == 0)
                    {
                        for (int finger = 0; finger < 10; finger++)
                        {
                            string tmpData = "";
                            int tmpLength = 0;
                            int flag = 0;
                            bool gotTmp = false;

                            // المسار السريع لخوارزمية Biokey 10 (الافتراضية لأغلب الأجهزة الحديثة)
                            if (detectedAlgo == 10)
                            {
                                try
                                {
                                    if (zk.GetUserTmpExStr(1, enrollNum, finger, out flag, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                    {
                                        gotTmp = true;
                                    }
                                }
                                catch { }
                            }
                            // المسار السريع لخوارزمية Biokey 9
                            else if (detectedAlgo == 9)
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
                            // فحص أولي لاكتشاف وتثبيت الخوارزمية تلقائياً
                            else
                            {
                                try
                                {
                                    if (zk.GetUserTmpExStr(1, enrollNum, finger, out flag, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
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
                                        if (zk.SSR_GetUserTmpStr(1, enrollNum, finger, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                        {
                                            gotTmp = true;
                                            detectedAlgo = 9;
                                        }
                                    }
                                    catch { }
                                }

                                if (!gotTmp && int.TryParse(enrollNum, out int intEnroll))
                                {
                                    try
                                    {
                                        if (zk.GetUserTmpStr(1, intEnroll, finger, ref tmpData, ref tmpLength) && !string.IsNullOrEmpty(tmpData))
                                        {
                                            gotTmp = true;
                                            detectedAlgo = 1;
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

                // كشف خوارزمية البصمة للجهاز مسبقاً لتسريع عملية الرفع
                int uploadAlgo = 0;
                try
                {
                    string fpVer = "";
                    if (zk.GetSysOption(1, "~ZKFPVersion", out fpVer) && !string.IsNullOrEmpty(fpVer))
                    {
                        if (fpVer.Trim().StartsWith("10")) uploadAlgo = 10;
                        else if (fpVer.Trim().StartsWith("9")) uploadAlgo = 9;
                    }
                }
                catch { }

                for (int i = 0; i < safeToUpload.Count; i++)
                {
                    var emp = safeToUpload[i];
                    progressCallback?.Invoke(i + 1, safeToUpload.Count, emp.EnrollNumber);

                    bool alreadyExists = existingEnrollNumbers.Contains(emp.EnrollNumber.Trim());

                    // إذا لم يكن الموظف مسجلاً على الجهاز مطلقاً، ننشئ له السجل حتى يرتبط به قالب البصمة
                    // أما إذا كان مسجلاً مسبقاً، فنحافظ على بياناته بالكامل دون تعديل أو تحديث
                    if (!alreadyExists)
                    {
                        if (!string.IsNullOrEmpty(emp.CardNumber))
                        {
                            zk.SetStrCardNumber(emp.CardNumber);
                        }

                        string targetDeviceName = !string.IsNullOrWhiteSpace(emp.NameOnDevice) ? emp.NameOnDevice.Trim() : "";
                        zk.SSR_SetUserInfo(1, emp.EnrollNumber, targetDeviceName, emp.Password ?? "", emp.Privilege, emp.IsEnabled);
                    }

                    int userFpUploaded = 0;
                    if (emp.FingerprintTemplates != null)
                    {
                        foreach (var fp in emp.FingerprintTemplates)
                        {
                            bool uploaded = false;

                            if (uploadAlgo == 10)
                            {
                                try
                                {
                                    if (zk.SetUserTmpExStr(1, emp.EnrollNumber, fp.Key, 1, fp.Value))
                                        uploaded = true;
                                }
                                catch { }
                            }
                            else if (uploadAlgo == 9)
                            {
                                try
                                {
                                    if (zk.SSR_SetUserTmpStr(1, emp.EnrollNumber, fp.Key, fp.Value))
                                        uploaded = true;
                                }
                                catch { }
                            }
                            else
                            {
                                // فحص أولي لتحديد وتثبيت خوارزمية الرفع للجهاز
                                try
                                {
                                    if (zk.SetUserTmpExStr(1, emp.EnrollNumber, fp.Key, 1, fp.Value))
                                    {
                                        uploaded = true;
                                        uploadAlgo = 10;
                                    }
                                }
                                catch { }

                                if (!uploaded)
                                {
                                    try
                                    {
                                        if (zk.SSR_SetUserTmpStr(1, emp.EnrollNumber, fp.Key, fp.Value))
                                        {
                                            uploaded = true;
                                            uploadAlgo = 9;
                                        }
                                    }
                                    catch { }
                                }

                                if (!uploaded && int.TryParse(emp.EnrollNumber, out int intEnroll))
                                {
                                    try
                                    {
                                        if (zk.SetUserTmpStr(1, intEnroll, fp.Key, fp.Value))
                                        {
                                            uploaded = true;
                                            uploadAlgo = 1;
                                        }
                                    }
                                    catch { }
                                }
                            }

                            if (uploaded)
                            {
                                userFpUploaded++;
                                result.TotalTemplatesUploaded++;
                            }
                        }
                    }

                    // محاولة إرسال وقت الحركة للجهاز (إن وجد)
                    if (emp.LastPunchTime.HasValue)
                    {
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

        #endregion
    }
}
