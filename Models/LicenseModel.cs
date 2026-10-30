using System;
using System.Text;

namespace DF_Manager.Models
{
    /// <summary>
    /// نموذج بيانات ترخيص النظام الرقمي
    /// </summary>
    public class LicenseModel
    {
        /// <summary>
        /// كود بصمة عتاد الجهاز المرخص له (Machine ID)
        /// </summary>
        public string MachineId { get; set; } = string.Empty;

        /// <summary>
        /// اسم المنشأة أو العميل المرخص له
        /// </summary>
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// نوع الترخيص (Trial أو Perpetual)
        /// </summary>
        public string LicenseType { get; set; } = "Trial";

        /// <summary>
        /// تاريخ إصدار الترخيص
        /// </summary>
        public DateTime IssueDate { get; set; } = DateTime.Now;

        /// <summary>
        /// تاريخ انتهاء الترخيص (null في حال النسخة الدائمة)
        /// </summary>
        public DateTime? ExpiryDate { get; set; }

        /// <summary>
        /// التوقيع الرقمي المشفر عبر مفتاح RSA الخاص
        /// </summary>
        public string Signature { get; set; } = string.Empty;

        /// <summary>
        /// هل الترخيص دائم مدى الحياة؟
        /// </summary>
        public bool IsPerpetual => LicenseType.Equals("Perpetual", StringComparison.OrdinalIgnoreCase) || !ExpiryDate.HasValue;

        /// <summary>
        /// هل انتهت صلاحية الترخيص؟
        /// </summary>
        public bool IsExpired
        {
            get
            {
                if (IsPerpetual) return false;
                return DateTime.Now.Date > ExpiryDate.Value.Date;
            }
        }

        /// <summary>
        /// الأيام المتبقية في الفترة التجريبية
        /// </summary>
        public int RemainingDays
        {
            get
            {
                if (IsPerpetual) return 999999;
                if (!ExpiryDate.HasValue) return 0;
                int days = (ExpiryDate.Value.Date - DateTime.Now.Date).Days;
                return days < 0 ? 0 : days;
            }
        }

        /// <summary>
        /// النص الموجه للتوقيع والتحقق الرقمي (البيانات بدون التوقيع)
        /// </summary>
        public string GetSigningPayload()
        {
            string exp = ExpiryDate.HasValue ? ExpiryDate.Value.ToString("yyyy-MM-dd") : "PERPETUAL";
            return $"{MachineId.Trim()}|{CustomerName.Trim()}|{LicenseType.Trim()}|{IssueDate:yyyy-MM-dd}|{exp}";
        }

        /// <summary>
        /// تحويل بيانات الترخيص إلى كود مشفر مجمع جاهز للنسخ واللصق
        /// </summary>
        public string ToEncryptedString()
        {
            string payload = GetSigningPayload();
            string combined = $"{payload}#{Signature}";
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(combined));
        }

        /// <summary>
        /// استرجاع بيانات الترخيص من كود التفعيل
        /// </summary>
        public static LicenseModel FromEncryptedString(string keyString)
        {
            if (string.IsNullOrWhiteSpace(keyString)) return null;

            try
            {
                string raw = Encoding.UTF8.GetString(Convert.FromBase64String(keyString.Trim()));
                var parts = raw.Split('#');
                if (parts.Length < 2) return null;

                string payload = parts[0];
                string sig = parts[1];

                var p = payload.Split('|');
                if (p.Length < 5) return null;

                var lic = new LicenseModel
                {
                    MachineId = p[0].Trim(),
                    CustomerName = p[1].Trim(),
                    LicenseType = p[2].Trim(),
                    IssueDate = DateTime.Parse(p[3].Trim()),
                    Signature = sig.Trim()
                };

                if (p[4].Trim().Equals("PERPETUAL", StringComparison.OrdinalIgnoreCase))
                {
                    lic.ExpiryDate = null;
                    lic.LicenseType = "Perpetual";
                }
                else
                {
                    lic.ExpiryDate = DateTime.Parse(p[4].Trim());
                }

                return lic;
            }
            catch
            {
                return null;
            }
        }
    }
}
