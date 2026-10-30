using System;
using System.Net.NetworkInformation;

namespace DF_Manager
{
    public static class ZkDeviceHelper
    {
        // الكائن الثابت الموحد للتعامل مع جهاز البصمة على مستوى التطبيق بالكامل
        public static zkemkeeper.CZKEMClass zk = new zkemkeeper.CZKEMClass();
        public static bool IsConnected { get; set; } = false;

        // 1. فحص اتصال الشبكة (Ping)
        public static bool PingDevice(string ip, out string resultMessage, out long roundtripMs)
        {
            roundtripMs = 0;
            try
            {
                using (Ping pingSender = new Ping())
                {
                    PingReply reply = pingSender.Send(ip, 2000);
                    if (reply != null && reply.Status == IPStatus.Success)
                    {
                        roundtripMs = reply.RoundtripTime;
                        resultMessage = $"الجهاز متصل ويستجيب بنجاح. زمن الاستجابة: {roundtripMs} ms";
                        return true;
                    }
                    resultMessage = $"فشل الاستجابة: {reply?.Status}";
                    return false;
                }
            }
            catch (Exception ex)
            {
                resultMessage = "خطأ أثناء إجراء الفحص: " + ex.Message;
                return false;
            }
        }

        // 2. الاتصال بجهاز البصمة
        public static bool Connect(string ip, int port, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (IsConnected) return true;

            try
            {
                zk.SetCommPassword(0);

                IsConnected = zk.Connect_Net(ip, port);
                if (IsConnected)
                {
                    zk.RegEvent(1, 65535);
                    return true;
                }

                int err = 0;
                zk.GetLastError(ref err);
                errorMessage = $"رمز الخطأ: {err}";
                return false;
            }
            catch (Exception ex)
            {
                IsConnected = false;
                errorMessage = ex.Message;
                return false;
            }
        }

        // 3. قطع الاتصال
        public static void Disconnect()
        {
            try
            {
                if (IsConnected)
                {
                    zk.Disconnect();
                }
            }
            catch { }
            finally
            {
                IsConnected = false;
            }
        }

        // 4. تغيير عنوان IP داخل ذاكرة جهاز البصمة
        public static bool ChangeDeviceIP(string newIp, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!IsConnected)
            {
                errorMessage = "الجهاز غير متصل حالياً.";
                return false;
            }

            if (zk.SetDeviceIP(1, newIp))
            {
                zk.RefreshData(1); // تثبيت التغيير بالذاكرة الدائمة
                return true;
            }

            int err = 0;
            zk.GetLastError(ref err);
            errorMessage = $"فشل التغيير. رمز الخطأ: {err}";
            return false;
        }

        // 5. قراءة وقت وتاريخ الجهاز الحالي
        public static bool GetDeviceTime(out DateTime deviceTime, out string errorMessage)
        {
            deviceTime = DateTime.MinValue;
            errorMessage = string.Empty;

            if (!IsConnected)
            {
                errorMessage = "الجهاز غير متصل.";
                return false;
            }

            int y = 0, m = 0, d = 0, h = 0, min = 0, s = 0;
            if (zk.GetDeviceTime(1, ref y, ref m, ref d, ref h, ref min, ref s))
            {
                deviceTime = new DateTime(y, m, d, h, min, s);
                return true;
            }

            int err = 0;
            zk.GetLastError(ref err);
            errorMessage = $"تعذر قراءة الوقت. رمز الخطأ: {err}";
            return false;
        }

        // 6. مزامنة وقت الجهاز مع وقت الكمبيوتر الحالي
        public static bool SyncWithComputerTime(out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!IsConnected)
            {
                errorMessage = "الجهاز غير متصل.";
                return false;
            }

            if (zk.SetDeviceTime(1))
            {
                zk.RefreshData(1);
                return true;
            }

            int err = 0;
            zk.GetLastError(ref err);
            errorMessage = $"فشلت المزامنة. رمز الخطأ: {err}";
            return false;
        }

        // 7. إرسال وقت وتاريخ مخصص للجهاز
        public static bool SetCustomTime(DateTime customTime, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!IsConnected)
            {
                errorMessage = "الجهاز غير متصل.";
                return false;
            }

            bool ok = zk.SetDeviceTime2(1, customTime.Year, customTime.Month, customTime.Day,
                                          customTime.Hour, customTime.Minute, customTime.Second);
            if (ok)
            {
                zk.RefreshData(1);
                return true;
            }

            int err = 0;
            zk.GetLastError(ref err);
            errorMessage = $"فشل إرسال الوقت. رمز الخطأ: {err}";
            return false;
        }
    }
}
