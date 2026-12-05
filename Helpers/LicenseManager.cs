using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using DF_Manager.Models;

namespace DF_Manager.Helpers
{
    /// <summary>
    /// نتيجة فحص وتدقيق ترخيص النظام
    /// </summary>
    public class LicenseValidationResult
    {
        public bool IsValid { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public LicenseModel License { get; set; } = null;
    }

    /// <summary>
    /// مدير التراخيص والتحقق الأمني بالتشفير غير المتماثل (RSA 2048-bit)
    /// </summary>
    public static class LicenseManager
    {
        // المفتاح العام (Public Key) الخاص بالتحقق من التوقيع الرقمي داخل البرنامج
        // (لا يمكن استخدامه لتوليد أي ترخيص جديد، فقط للتحقق)
        private const string RSA_PUBLIC_KEY =
            "<RSAKeyValue><Modulus>rDvNRX3+okp4yWNCIwDZIYzhRZO3TpQoZazrQXoZzCcPd8kCg9WLlCkuvL8vS9630+OFjmHkYIulweDtE867+qjedVsltGpdWDhMk/L70BUF+hSRouMw7DYo2cFia5DuZXzJHV2r796r1GHwi9tntzHoRTPkah8G4HET5S+wp5Dpa+9Gn9LH+bP0PatcNt1i7CBSYpWzEEINeaEbTQ1FvN9Ch5s3e0Dmw1VM9wBxow28Lj6a5wYgZVprYOtD/EeIGc8lreJF9PLJog8PRz2vwEm/z1j/NOKLWk5BTHpH155QditITRZWJYx4gFvF5ESC9tCEQUqzy4G9A6WhXBIxLQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

        private static LicenseModel _currentLicense = null;

        public static LicenseModel CurrentLicense => _currentLicense;

        /// <summary>
        /// مسار ملف الترخيص داخل مجلد البرنامج أو مجلد البيانات العام
        /// </summary>
        public static string GetExistingLicensePath()
        {
            // 1. فحص مجلد ملف التشغيل أولاً (بجانب DF_Manager.exe)
            try
            {
                string exeDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                if (!string.IsNullOrEmpty(exeDir))
                {
                    string localLic = Path.Combine(exeDir, "license.lic");
                    if (File.Exists(localLic)) return localLic;
                }
            }
            catch { }

            // 2. فحص المجلد العام في ProgramData
            try
            {
                string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                string sharedLic = Path.Combine(programData, "DF_Manager", "license.lic");
                if (File.Exists(sharedLic)) return sharedLic;
            }
            catch { }

            // 3. فحص مجلد AppData المحلي للمستخدم
            try
            {
                string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string userLic = Path.Combine(localApp, "DF_Manager", "license.lic");
                if (File.Exists(userLic)) return userLic;
            }
            catch { }

            return null;
        }

        /// <summary>
        /// فحص وتدقيق الترخيص الحالي للنظام
        /// </summary>
        public static LicenseValidationResult ValidateCurrentInstallation()
        {
            var result = new LicenseValidationResult();

            string licensePath = GetExistingLicensePath();

            // 1. فحص وجود ملف الترخيص
            if (string.IsNullOrEmpty(licensePath) || !File.Exists(licensePath))
            {
                _currentLicense = null;
                result.IsValid = false;
                result.Message = "لا يوجد ملف ترخيص للنظام على هذا الجهاز.";
                return result;
            }

            try
            {
                string licenseContent = File.ReadAllText(licensePath, Encoding.UTF8);
                return ValidateLicenseCode(licenseContent);
            }
            catch (Exception ex)
            {
                _currentLicense = null;
                result.IsValid = false;
                result.Message = "خطأ أثناء قراءة ملف الترخيص: " + ex.Message;
                return result;
            }
        }

        /// <summary>
        /// فحص كود ترخيص معين والتحقق من صحته وربطه بالجهاز
        /// </summary>
        public static LicenseValidationResult ValidateLicenseCode(string keyString)
        {
            var result = new LicenseValidationResult();

            // إعادة تصفير الترخيص الحالي قبل أي فحص (حتى لا يبقى ترخيص قديم صالحاً بالذاكرة)
            _currentLicense = null;

            var license = LicenseModel.FromEncryptedString(keyString);
            if (license == null)
            {
                result.IsValid = false;
                result.Message = "كود الترخيص غير صالح أو تالف.";
                return result;
            }

            // 1. التحقق من التوقيع الرقمي عبر المفتاح العام (RSA Verification)
            bool isSignatureValid = VerifySignature(license.GetSigningPayload(), license.Signature);
            if (!isSignatureValid)
            {
                result.IsValid = false;
                result.Message = "فشل التحقق الرقمي: تم التلاعب ببيانات الترخيص أو توليده بمفتاح غير معتمد.";
                return result;
            }

            // 2. التحقق من مطابقة كود عتاد الجهاز (Machine ID)
            string currentMachineId = HardwareHelper.GetMachineId();
            if (!license.MachineId.Equals(currentMachineId, StringComparison.OrdinalIgnoreCase))
            {
                result.IsValid = false;
                result.Message = $"هذا الترخيص مخصص لجهاز آخر ({license.MachineId}) ولا يتطابق مع هذا الجهاز ({currentMachineId}).";
                return result;
            }

            // 3. التحقق من التلاعب بساعة وتاريخ النظام (Clock Tampering Protection)
            if (!CheckClockIntegrity(license))
            {
                result.IsValid = false;
                result.Message = "تم اكتشاف تلاعب في ساعة أو تاريخ نظام التشغيل. يرجى ضبط الوقت الحالي بشكل صحيح.";
                return result;
            }

            // 4. التحقق من تاريخ انتهاء الصلاحية
            if (license.IsExpired)
            {
                // حفظ وقت المحاولة حتى لو انتهت الصلاحية لمنع إرجاع الوقت لاحقاً
                UpdateClockIntegrity(license);
                result.IsValid = false;
                result.Message = $"انتهت صلاحية النسخة التجريبية في ({license.ExpiryText}). يرجى شراء النسخة الدائمة.";
                return result;
            }

            // تحديث وقت التشغيل الآمن في الملف والسجل
            UpdateClockIntegrity(license);

            _currentLicense = license;
            result.IsValid = true;
            result.License = license;

            if (license.IsPerpetual)
            {
                result.Message = $"الترخيص دائم ومفعل بنجاح باسم: {license.CustomerName}";
            }
            else
            {
                result.Message = $"نسخة تجريبية صالحة - متبقي {license.RemainingText} (تنتهي في {license.ExpiryText})";
            }

            return result;
        }

        /// <summary>
        /// تطبيق وحفظ كود ترخيص جديد في أفضل مسار متاح للكتابة
        /// </summary>
        public static bool ApplyAndSaveLicense(string keyString, out string message)
        {
            var validation = ValidateLicenseCode(keyString);
            if (!validation.IsValid)
            {
                message = validation.Message;
                return false;
            }

            bool saved = false;

            // 1. محاولة الحفظ بجانب ملف البرنامج DF_Manager.exe أولاً
            try
            {
                string exeDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                if (!string.IsNullOrEmpty(exeDir))
                {
                    string localPath = Path.Combine(exeDir, "license.lic");
                    File.WriteAllText(localPath, keyString.Trim(), Encoding.UTF8);
                    saved = true;
                }
            }
            catch { }

            // 2. إذا فشل لعدم وجود صلاحيات كتابة، نحفظه في مجلد ProgramData العام
            if (!saved)
            {
                try
                {
                    string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                    string targetDir = Path.Combine(programData, "DF_Manager");
                    if (!Directory.Exists(targetDir)) Directory.CreateDirectory(targetDir);

                    string targetPath = Path.Combine(targetDir, "license.lic");
                    File.WriteAllText(targetPath, keyString.Trim(), Encoding.UTF8);
                    saved = true;
                }
                catch { }
            }

            // 3. خيار احتياطي أخير: AppData المحلي
            if (!saved)
            {
                try
                {
                    string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    string targetDir = Path.Combine(localApp, "DF_Manager");
                    if (!Directory.Exists(targetDir)) Directory.CreateDirectory(targetDir);

                    string targetPath = Path.Combine(targetDir, "license.lic");
                    File.WriteAllText(targetPath, keyString.Trim(), Encoding.UTF8);
                    saved = true;
                }
                catch (Exception ex)
                {
                    message = "حدث خطأ أثناء حفظ ملف الترخيص: " + ex.Message;
                    return false;
                }
            }

            _currentLicense = validation.License;
            message = validation.Message;
            return true;
        }

        /// <summary>
        /// التحقق من التوقيع الرقمي RSA
        /// </summary>
        private static bool VerifySignature(string payload, string signatureBase64)
        {
            try
            {
                using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(2048))
                {
                    rsa.FromXmlString(RSA_PUBLIC_KEY);
                    byte[] dataBytes = Encoding.UTF8.GetBytes(payload);
                    byte[] signatureBytes = Convert.FromBase64String(signatureBase64);

                    return rsa.VerifyData(dataBytes, CryptoConfig.MapNameToOID("SHA256"), signatureBytes);
                }
            }
            catch
            {
                return false;
            }
        }

        #region حماية ساعة وتاريخ الجهاز ضد التلاعب (Anti-Tamper)

        private const string REG_SUBKEY = @"SOFTWARE\DF_Manager\Security";
        private const string REG_VAL_NAME = "SysTimeToken";

        /// <summary>
        /// سماحية الانحراف المسموح بها في ساعة الجهاز (تفادي القفل الدائم عند تصحيح الوقت)
        /// </summary>
        private static readonly TimeSpan ClockTolerance = TimeSpan.FromHours(48);

        private static string LocalTokenFilePath
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "DF_Manager");
                return Path.Combine(dir, ".sys_time.chk");
            }
        }

        private static string SharedTokenFilePath
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "DF_Manager");
                return Path.Combine(dir, ".sys_time.chk");
            }
        }

        /// <summary>
        /// قراءة وقت التشغيل السابق من جميع مواضع الحماية الأربعة واختيار الأحدث
        /// (ملف AppData + HKCU + ملف ProgramData + HKLM)
        /// </summary>
        private static DateTime ReadLastRecordedTime(out int sourcesFound)
        {
            DateTime latest = DateTime.MinValue;
            sourcesFound = 0;

            // 1. ملف AppData المحلي
            DateTime value;
            if (TryReadTokenFromFile(LocalTokenFilePath, out value))
            {
                sourcesFound++;
                if (value > latest) latest = value;
            }

            // 2. سجل المستخدم الحالي HKCU
            if (TryReadTokenFromRegistry(Microsoft.Win32.Registry.CurrentUser, out value))
            {
                sourcesFound++;
                if (value > latest) latest = value;
            }

            // 3. ملف ProgramData المشترك
            if (TryReadTokenFromFile(SharedTokenFilePath, out value))
            {
                sourcesFound++;
                if (value > latest) latest = value;
            }

            // 4. سجل الجهاز HKLM (يحتاج صلاحيات مدير للكتابة فقط)
            if (TryReadTokenFromRegistry(Microsoft.Win32.Registry.LocalMachine, out value))
            {
                sourcesFound++;
                if (value > latest) latest = value;
            }

            return latest;
        }

        private static bool TryReadTokenFromFile(string path, out DateTime value)
        {
            value = DateTime.MinValue;
            try
            {
                if (!File.Exists(path)) return false;
                string raw = File.ReadAllText(path);
                return TryDecodeToken(raw, out value);
            }
            catch
            {
                return false;
            }
        }

        private static bool TryReadTokenFromRegistry(Microsoft.Win32.RegistryKey root, out DateTime value)
        {
            value = DateTime.MinValue;
            try
            {
                using (Microsoft.Win32.RegistryKey key = root.OpenSubKey(REG_SUBKEY))
                {
                    if (key == null) return false;
                    object val = key.GetValue(REG_VAL_NAME);
                    if (val == null) return false;
                    return TryDecodeToken(val.ToString(), out value);
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool TryDecodeToken(string encoded, out DateTime value)
        {
            value = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(encoded)) return false;

            try
            {
                byte[] bytes = Convert.FromBase64String(encoded);
                byte[] clear = ProtectedData.Unprotect(bytes, null, DataProtectionScope.CurrentUser);
                return DateTime.TryParse(Encoding.UTF8.GetString(clear), out value);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// فحص سلامة ساعة الجهاز: يرفض فقط الإرجاع الكبير للوقت (أكثر من السماحية)
        /// </summary>
        private static bool CheckClockIntegrity(LicenseModel license)
        {
            try
            {
                int sourcesFound;
                DateTime lastRecordedTime = ReadLastRecordedTime(out sourcesFound);

                // لا يوجد أي أثر سابق: أول تشغيل فعلي
                if (sourcesFound == 0 || lastRecordedTime == DateTime.MinValue)
                {
                    if (license != null && license.IssueDate > DateTime.MinValue)
                    {
                        // تلاعب: تاريخ اليوم أقدم بكثير من تاريخ إصدار الترخيص
                        if (DateTime.Now < license.IssueDate.Subtract(ClockTolerance))
                            return false;
                    }
                    return true;
                }

                // تم إرجاع الساعة للخلف بأكثر من السماحية المسموحة → تلاعب
                if (DateTime.Now < lastRecordedTime.Subtract(ClockTolerance))
                    return false;
            }
            catch { }

            return true;
        }

        /// <summary>
        /// تحديث وقت التشغيل الآمن في المواضع الأربعة مع تقييد القيمة
        /// (Clamping) لمنع القفل الدائم إذا ضُبطت ساعة الجهاز مستقبلاً بالخطأ
        /// </summary>
        private static void UpdateClockIntegrity(LicenseModel license)
        {
            try
            {
                DateTime now = DateTime.Now;

                int sourcesFound;
                DateTime lastRecorded = ReadLastRecordedTime(out sourcesFound);

                DateTime stored = now;

                // لا نسمح بتراجع القيمة المخزنة (يمنع إعادة ضبط الوقت للخلف)
                if (lastRecorded > stored) stored = lastRecorded;

                // تقييد أعلى: أي قيمة مستقبلية بعيدة تُقصّ إلى (الآن + السماحية)
                DateTime ceiling = now.Add(ClockTolerance);
                if (stored > ceiling) stored = ceiling;

                byte[] protectedBytes = ProtectedData.Protect(
                    Encoding.UTF8.GetBytes(stored.ToString("o")), null, DataProtectionScope.CurrentUser);
                string b64 = Convert.ToBase64String(protectedBytes);

                // 1. ملف AppData المحلي
                WriteTokenToFile(LocalTokenFilePath, b64);

                // 2. سجل المستخدم الحالي HKCU
                WriteTokenToRegistry(Microsoft.Win32.Registry.CurrentUser, b64);

                // 3. ملف ProgramData المشترك
                WriteTokenToFile(SharedTokenFilePath, b64);

                // 4. سجل الجهاز HKLM (قد يفشل بدون صلاحيات مدير — وهذا مقبول)
                WriteTokenToRegistry(Microsoft.Win32.Registry.LocalMachine, b64);
            }
            catch { }
        }

        private static void WriteTokenToFile(string path, string value)
        {
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllText(path, value);
            }
            catch { }
        }

        private static void WriteTokenToRegistry(Microsoft.Win32.RegistryKey root, string value)
        {
            try
            {
                using (Microsoft.Win32.RegistryKey key = root.CreateSubKey(REG_SUBKEY))
                {
                    if (key != null)
                        key.SetValue(REG_VAL_NAME, value, Microsoft.Win32.RegistryValueKind.String);
                }
            }
            catch { }
        }

        #endregion
    }
}
