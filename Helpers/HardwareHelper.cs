using System;
using System.IO;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace DF_Manager.Helpers
{
    /// <summary>
    /// فئة مساعدة لاستخراج وتوليد بصمة عتاد الجهاز (Hardware ID) للترخيص
    /// </summary>
    public static class HardwareHelper
    {
        private static string _cachedMachineId = null;

        /// <summary>
        /// الحصول على كود الجهاز المشفر والفريد بتنسيق أنيق (مثل: DF-A4B7-992C-5581)
        /// </summary>
        public static string GetMachineId()
        {
            if (!string.IsNullOrEmpty(_cachedMachineId))
                return _cachedMachineId;

            string rawHardwareInfo = CollectHardwareData();
            string hash = ComputeSha256Hash(rawHardwareInfo);

            // نأخذ 16 حرفاً مقسمة إلى 4 مقاطع مميزة
            string part1 = hash.Substring(0, 4);
            string part2 = hash.Substring(4, 4);
            string part3 = hash.Substring(8, 4);
            string part4 = hash.Substring(12, 4);

            _cachedMachineId = $"DF-{part1}-{part2}-{part3}-{part4}".ToUpperInvariant();
            return _cachedMachineId;
        }

        private static string CollectHardwareData()
        {
            StringBuilder sb = new StringBuilder();

            // 1. الرقم التسلسلي للوحة الأم (Motherboard Serial Number)
            sb.Append("MB:").Append(GetWmiProperty("Win32_BaseBoard", "SerialNumber"));

            // 2. معرّف المعالج (Processor ID)
            sb.Append("|CPU:").Append(GetWmiProperty("Win32_Processor", "ProcessorId"));

            // 3. الرقم التسلسلي للبيوس (BIOS Serial)
            sb.Append("|BIOS:").Append(GetWmiProperty("Win32_BIOS", "SerialNumber"));

            // 4. الرقم التسلسلي لأول قرص صلب (Hard Drive Serial)
            sb.Append("|DISK:").Append(GetWmiProperty("Win32_DiskDrive", "SerialNumber"));

            // 5. في حال فشل الـ WMI لأي سبب، ندمج معرّف نظام التشغيل الفريد من السجل (Registry MachineGuid)
            sb.Append("|GUID:").Append(GetRegistryMachineGuid());

            return sb.ToString();
        }

        private static string GetWmiProperty(string table, string property)
        {
            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher($"SELECT {property} FROM {table}"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        var val = obj[property]?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(val) && !val.Equals("None", StringComparison.OrdinalIgnoreCase))
                        {
                            return val;
                        }
                    }
                }
            }
            catch
            {
                // تجاوز الخطأ في حال قيود الصلاحيات
            }
            return "DEFAULT";
        }

        private static string GetRegistryMachineGuid()
        {
            try
            {
                using (RegistryKey localMachine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                using (RegistryKey key = localMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography"))
                {
                    if (key != null)
                    {
                        object guid = key.GetValue("MachineGuid");
                        if (guid != null) return guid.ToString();
                    }
                }
            }
            catch { }

            // خيار احتياطي إضافي
            return Environment.MachineName + "_" + Environment.ProcessorCount;
        }

        private static string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("X2"));
                }
                return builder.ToString();
            }
        }
    }
}
