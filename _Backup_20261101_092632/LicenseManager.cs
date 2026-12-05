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
            if (!CheckClockIntegrity())
            {
                result.IsValid = false;
                result.Message = "تم اكتشاف تلاعب في ساعة أو تاريخ نظام التشغيل. يرجى ضبط الوقت الحالي بشكل صحيح.";
                return result;
            }

            // 4. التحقق من تاريخ انتهاء الصلاحية
            if (license.IsExpired)
            {
                result.IsValid = false;
                result.Message = $"انتهت صلاحية النسخة التجريبية في ({license.ExpiryDate.Value:yyyy-MM-dd}). يرجى شراء النسخة الدائمة.";
                return result;
            }

            // تحديث وقت التشغيل الآمن
            UpdateClockIntegrity();

            _currentLicense = license;
            result.IsValid = true;
            result.License = license;

            if (license.IsPerpetual)
            {
                result.Message = $"الترخيص دائم ومفعل بنجاح باسم: {license.CustomerName}";
            }
            else
            {
                result.Message = $"نسخة تجريبية صالحة - متبقي {license.RemainingDays} يوماً (تنتهي في {license.ExpiryDate.Value:yyyy-MM-dd})";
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

        private static string TamperProofFilePath
        {
            get
            {
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string dir = Path.Combine(appData, "DF_Manager");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return Path.Combine(dir, ".sys_time.chk");
            }
        }

        private static bool CheckClockIntegrity()
        {
            try
            {
                string path = TamperProofFilePath;
                if (!File.Exists(path)) return true;

                string raw = File.ReadAllText(path);
                byte[] bytes = Convert.FromBase64String(raw);
                byte[] unprotected = ProtectedData.Unprotect(bytes, null, DataProtectionScope.CurrentUser);
                string dateStr = Encoding.UTF8.GetString(unprotected);

                if (DateTime.TryParse(dateStr, out DateTime lastRunTime))
                {
                    // إذا كان التاريخ الحالي أقدم من آخر تاريخ تم تسجيله بيوم أو أكثر -> تلاعب!
                    if (DateTime.Now < lastRunTime.AddHours(-1))
                    {
                        return false;
                    }
                }
            }
            catch { }

            return true;
        }

        private static void UpdateClockIntegrity()
        {
            try
            {
                string path = TamperProofFilePath;
                byte[] bytes = Encoding.UTF8.GetBytes(DateTime.Now.ToString("o"));
                byte[] protectedBytes = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
                File.WriteAllText(path, Convert.ToBase64String(protectedBytes));
            }
            catch { }
        }

        #endregion
    }
}
