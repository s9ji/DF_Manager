using System;
using System.Collections.Generic;
using zkemkeeper;

namespace DF_Manager.Services
{
    /// <summary>
    /// سجل مستخدم واحد كما هو مقروء من ذاكرة جهاز البصمة
    /// </summary>
    public sealed class DeviceUserRecord
    {
        public string EnrollNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int Privilege { get; set; }
        public bool Enabled { get; set; } = true;
        public string CardNumber { get; set; } = string.Empty;
        public Dictionary<int, string> Templates { get; set; } = new Dictionary<int, string>();

        public int FingerprintCount
        {
            get { return Templates == null ? 0 : Templates.Count; }
        }
    }

    /// <summary>
    /// قارئ موحّد لمستخدمي وقوالب بصمات جهاز البصمة (يمنع تكرار المنطق بين الشاشات)
    /// </summary>
    public static class ZkDeviceReader
    {
        /// <summary>
        /// تنظيف السلاسل القادمة من الجهاز (إزالة الأحرف الصفرية والمسافات)
        /// </summary>
        public static string CleanDeviceString(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Trim().Trim('\0', ' ', '\t', '\r', '\n');
        }

        /// <summary>
        /// كشف خوارزمية قوالب البصمة المدعومة على الجهاز (10 أو 9 أو 1 للطراز القديم)
        /// </summary>
        public static int DetectFingerprintAlgorithm(CZKEMClass zk)
        {
            if (zk == null) return 0;
            try
            {
                string fpVersion = string.Empty;
                if (zk.GetSysOption(1, "~ZKFPVersion", out fpVersion) && !string.IsNullOrEmpty(fpVersion))
                {
                    string trimmed = fpVersion.Trim();
                    if (trimmed.StartsWith("10")) return 10;
                    if (trimmed.StartsWith("9")) return 9;
                }
            }
            catch { }
            return 0;
        }

        /// <summary>
        /// قراءة كافة المستخدمين مع بياناتهم وقوالب بصماتهم من ذاكرة الجهاز
        /// </summary>
        public static List<DeviceUserRecord> ReadAllUsers(CZKEMClass zk, Action<string> statusCallback = null)
        {
            var result = new List<DeviceUserRecord>();
            if (zk == null) return result;

            int totalUsers = 0;
            int totalTemplates = 0;
            try { zk.GetDeviceStatus(1, 2, ref totalUsers); } catch { }
            try { zk.GetDeviceStatus(1, 1, ref totalTemplates); } catch { }

            // إذا تعذّر معرفة عدد القوالب نقرأها دائمًا (أأمن من إسقاط البصمات)
            bool readTemplates = totalTemplates > 0 || totalUsers == 0;
            int algorithm = DetectFingerprintAlgorithm(zk);

            statusCallback?.Invoke(totalUsers > 0
                ? $"⏳ جاري سحب بيانات وقوالب المستخدمين ({totalUsers} مستخدم)..."
                : "⏳ جاري سحب بيانات وقوالب المستخدمين من ذاكرة الجهاز...");

            try { zk.ReadAllUserID(1); } catch { }
            if (readTemplates)
            {
                try { zk.ReadAllTemplate(1); } catch { }
            }

            var seenEnrolls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string enrollNumber, nameOnDevice, password;
            int privilege;
            bool enabled;

            while (true)
            {
                bool hasUser;
                try
                {
                    hasUser = zk.SSR_GetAllUserInfo(1, out enrollNumber, out nameOnDevice, out password, out privilege, out enabled);
                }
                catch
                {
                    break;
                }

                if (!hasUser) break;
                if (string.IsNullOrWhiteSpace(enrollNumber)) continue;

                string cleanEnroll = enrollNumber.Trim();
                if (!seenEnrolls.Add(cleanEnroll)) continue;

                var record = new DeviceUserRecord
                {
                    EnrollNumber = cleanEnroll,
                    Name = CleanDeviceString(nameOnDevice),
                    Password = CleanDeviceString(password),
                    Privilege = privilege,
                    Enabled = enabled
                };

                // قراءة رقم البطاقة الخاص بالمستخدم الحالي من ذاكرة SDK
                try
                {
                    string cardNumber = string.Empty;
                    if (zk.GetStrCardNumber(out cardNumber))
                        record.CardNumber = CleanDeviceString(cardNumber);
                }
                catch { }

                if (readTemplates)
                {
                    record.Templates = ReadUserTemplates(zk, cleanEnroll, ref algorithm);
                }

                result.Add(record);
            }

            // دعم الأجهزة القديمة التي لا تدعم SSR_GetAllUserInfo
            if (totalUsers > 0 && result.Count < totalUsers)
            {
                int legacyEnroll = 0;
                string legacyName = string.Empty;
                string legacyPassword = string.Empty;
                int legacyPrivilege = 0;
                bool legacyEnabled = false;

                while (true)
                {
                    bool hasUser;
                    try
                    {
                        hasUser = zk.GetAllUserInfo(1, ref legacyEnroll, ref legacyName, ref legacyPassword, ref legacyPrivilege, ref legacyEnabled);
                    }
                    catch
                    {
                        break;
                    }

                    if (!hasUser) break;

                    string cleanEnroll = legacyEnroll.ToString();
                    if (!seenEnrolls.Add(cleanEnroll)) continue;

                    var record = new DeviceUserRecord
                    {
                        EnrollNumber = cleanEnroll,
                        Name = CleanDeviceString(legacyName),
                        Password = CleanDeviceString(legacyPassword),
                        Privilege = legacyPrivilege,
                        Enabled = legacyEnabled
                    };

                    if (readTemplates)
                    {
                        record.Templates = ReadUserTemplates(zk, cleanEnroll, ref algorithm);
                    }

                    result.Add(record);
                }
            }

            return result;
        }

        /// <summary>
        /// قراءة قوالب بصمات مستخدم واحد (0-9) مع تثبيت أنجح دالة للجهاز
        /// </summary>
        public static Dictionary<int, string> ReadUserTemplates(CZKEMClass zk, string enrollNumber, ref int algorithm)
        {
            var templates = new Dictionary<int, string>();
            if (zk == null || string.IsNullOrWhiteSpace(enrollNumber)) return templates;

            for (int finger = 0; finger < 10; finger++)
            {
                string templateData = string.Empty;
                int templateLength = 0;
                int flag = 0;
                bool found = false;

                if (algorithm == 10)
                {
                    try
                    {
                        if (zk.GetUserTmpExStr(1, enrollNumber, finger, out flag, out templateData, out templateLength)
                            && !string.IsNullOrEmpty(templateData))
                            found = true;
                    }
                    catch { }
                }
                else if (algorithm == 9)
                {
                    try
                    {
                        if (zk.SSR_GetUserTmpStr(1, enrollNumber, finger, out templateData, out templateLength)
                            && !string.IsNullOrEmpty(templateData))
                            found = true;
                    }
                    catch { }
                }
                else if (algorithm == 1)
                {
                    if (int.TryParse(enrollNumber, out int legacyEnroll))
                    {
                        try
                        {
                            if (zk.GetUserTmpStr(1, legacyEnroll, finger, ref templateData, ref templateLength)
                                && !string.IsNullOrEmpty(templateData))
                                found = true;
                        }
                        catch { }
                    }
                }

                // لم تُكتشف الخوارزمية بعد أو فشلت الطريقة المثبتة → تجربة بقية الطرق
                if (!found)
                {
                    try
                    {
                        if (zk.GetUserTmpExStr(1, enrollNumber, finger, out flag, out templateData, out templateLength)
                            && !string.IsNullOrEmpty(templateData))
                        {
                            found = true;
                            algorithm = 10;
                        }
                    }
                    catch { }
                }

                if (!found)
                {
                    try
                    {
                        if (zk.SSR_GetUserTmpStr(1, enrollNumber, finger, out templateData, out templateLength)
                            && !string.IsNullOrEmpty(templateData))
                        {
                            found = true;
                            algorithm = 9;
                        }
                    }
                    catch { }
                }

                if (!found && int.TryParse(enrollNumber, out int legacyEnrollNumber))
                {
                    try
                    {
                        if (zk.GetUserTmpStr(1, legacyEnrollNumber, finger, ref templateData, ref templateLength)
                            && !string.IsNullOrEmpty(templateData))
                        {
                            found = true;
                            algorithm = 1;
                        }
                    }
                    catch { }
                }

                if (found && !string.IsNullOrEmpty(templateData))
                {
                    templates[finger] = templateData;
                }
            }

            return templates;
        }

        /// <summary>
        /// حذف كافة قوالب بصمات مستخدم من الجهاز (قبل استبدالها بقوالب جديدة)
        /// </summary>
        public static bool DeleteUserTemplates(CZKEMClass zk, string enrollNumber)
        {
            if (zk == null || string.IsNullOrWhiteSpace(enrollNumber)) return false;

            bool anyDeleted = false;
            int legacyEnroll = 0;
            bool hasLegacy = int.TryParse(enrollNumber, out legacyEnroll);

            for (int finger = 0; finger < 10; finger++)
            {
                bool deleted = false;

                try { deleted = zk.SSR_DelUserTmp(1, enrollNumber, finger); } catch { }

                if (!deleted && hasLegacy)
                {
                    try { deleted = zk.DelUserTmp(1, legacyEnroll, finger); } catch { }
                }

                if (deleted) anyDeleted = true;
            }

            return anyDeleted;
        }
    }
}
