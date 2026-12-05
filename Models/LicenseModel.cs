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
        /// هل يتضمن تاريخ الانتهاء وقتاً (ساعة/دقيقة/ثانية)؟
        /// يُضبط تلقائياً عند قراءة الترخيص إذا كان الحقل يحتوي على وقت،
        /// وذلك للحفاظ على نص التوقيع الأصلي للتراخيص القديمة (تاريخ فقط).
        /// </summary>
        public bool ExpiryHasTime { get; set; }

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

                // الترخيص الموقوت بالدقائق/الساعات: مقارنة كاملة بالوقت
                if (ExpiryHasTime) return DateTime.Now > ExpiryDate.Value;

                // التراخيص القديمة (تاريخ فقط): صالحة حتى نهاية يوم الانتهاء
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

                if (ExpiryHasTime)
                {
                    TimeSpan remaining = ExpiryDate.Value - DateTime.Now;
                    if (remaining <= TimeSpan.Zero) return 0;
                    return (int)Math.Ceiling(remaining.TotalDays);
                }

                int days = (ExpiryDate.Value.Date - DateTime.Now.Date).Days;
                return days < 0 ? 0 : days;
            }
        }

        /// <summary>
        /// وصف مقروء للمدة المتبقية (يدعم الدقائق والساعات والأيام)
        /// </summary>
        public string RemainingText
        {
            get
            {
                if (IsPerpetual) return "دائم";
                if (!ExpiryDate.HasValue) return "غير محدد";
                if (IsExpired) return "منتهي";

                if (!ExpiryHasTime)
                {
                    int legacyDays = RemainingDays;
                    return legacyDays == 0
                        ? "أقل من يوم"
                        : FormatArabicUnit(legacyDays, "يوم واحد", "يومان", "أيام", "يوم");
                }

                TimeSpan remaining = ExpiryDate.Value - DateTime.Now;

                if (remaining.TotalMinutes < 1) return "أقل من دقيقة";
                if (remaining.TotalHours < 1)
                    return FormatArabicUnit((int)remaining.TotalMinutes, "دقيقة واحدة", "دقيقتان", "دقائق", "دقيقة");
                if (remaining.TotalDays < 1)
                {
                    string hours = FormatArabicUnit((int)remaining.TotalHours, "ساعة واحدة", "ساعتان", "ساعات", "ساعة");
                    return remaining.Minutes > 0
                        ? hours + " و " + FormatArabicUnit(remaining.Minutes, "دقيقة واحدة", "دقيقتان", "دقائق", "دقيقة")
                        : hours;
                }

                string days = FormatArabicUnit((int)remaining.TotalDays, "يوم واحد", "يومان", "أيام", "يوم");
                return remaining.Hours > 0
                    ? days + " و " + FormatArabicUnit(remaining.Hours, "ساعة واحدة", "ساعتان", "ساعات", "ساعة")
                    : days;
            }
        }

        /// <summary>
        /// صياغة عربية سليمة للعدد مع الوحدة (مفرد/مثنى/جمع)
        /// </summary>
        private static string FormatArabicUnit(int value, string one, string two, string few, string many)
        {
            if (value == 1) return one;
            if (value == 2) return two;
            if (value <= 10) return $"{value} {few}";
            return $"{value} {many}";
        }

        /// <summary>
        /// نص تاريخ/وقت انتهاء الترخيص بصيغة مناسبة للعرض
        /// </summary>
        public string ExpiryText
        {
            get
            {
                if (IsPerpetual || !ExpiryDate.HasValue) return "دائم";
                return ExpiryDate.Value.ToString(ExpiryHasTime ? "yyyy-MM-dd HH:mm" : "yyyy-MM-dd");
            }
        }

        /// <summary>
        /// النص الموجه للتوقيع والتحقق الرقمي (البيانات بدون التوقيع)
        /// </summary>
        public string GetSigningPayload()
        {
            string exp;
            if (!ExpiryDate.HasValue)
            {
                exp = "PERPETUAL";
            }
            else if (ExpiryHasTime)
            {
                // تراخيص موقوتة بالدقائق/الساعات: وقت كامل لتطابق التوقيع الأصلي
                exp = ExpiryDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                // التراخيص القديمة: تاريخ فقط حتى يبقى توقيعها صالحاً
                exp = ExpiryDate.Value.ToString("yyyy-MM-dd");
            }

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
                    string expRaw = p[4].Trim();
                    lic.ExpiryDate = DateTime.Parse(expRaw);
                    // يحتوي على وقت (ساعة:دقيقة) → ترخيص موقوت بالدقائق/الساعات
                    lic.ExpiryHasTime = expRaw.Contains(":");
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
