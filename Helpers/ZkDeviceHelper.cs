using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DF_Manager.Helpers;

namespace DF_Manager
{
    /// <summary>
    /// نموذج بيانات جهاز البصمة المكتشف عبر الشبكة
    /// </summary>
    public class DiscoveredDeviceInfo
    {
        public string IP { get; set; } = string.Empty;
        public int Port { get; set; } = 4370;
        public string MAC { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string SubnetMask { get; set; } = string.Empty;
        public string Gateway { get; set; } = string.Empty;
        public string Firmware { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public int CommKey { get; set; } = 0;
        public bool IsPasswordProtected { get; set; } = false;
    }

    public static class ZkDeviceHelper
    {
        // الكائن الثابت الموحد للتعامل مع جهاز البصمة على مستوى التطبيق بالكامل
        public static zkemkeeper.CZKEMClass zk = new zkemkeeper.CZKEMClass();

        public static bool IsConnected { get; private set; } = false;

        /// <summary>عنوان IP للجهاز المتصل فعلياً (وليس المحفوظ في الإعدادات)</summary>
        public static string ConnectedIP { get; private set; }

        /// <summary>منفذ الجهاز المتصل فعلياً</summary>
        public static int ConnectedPort { get; private set; }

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

        // 2. الاتصال بجهاز البصمة (يتحقق من مطابقة الجهاز المطلوب ويفصل الاتصال القديم عند الاختلاف)
        public static bool Connect(string ip, int port, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(ip))
            {
                errorMessage = "لم يتم ضبط عنوان IP لجهاز البصمة في الإعدادات.";
                return false;
            }

            if (IsConnected)
            {
                if (string.Equals(ConnectedIP, ip, StringComparison.OrdinalIgnoreCase) && ConnectedPort == port)
                    return true;

                // منع تنفيذ أي عملية على جهاز مختلف عن الجهاز المطلوب
                AppLogger.Warn($"تم طلب الاتصال بالجهاز {ip}:{port} بينما الاتصال الحالي بـ {ConnectedIP}:{ConnectedPort}. سيتم قطع الاتصال القديم أولاً.");
                Disconnect();
            }

            try
            {
                zk.SetCommPassword(ConfigHelper.GetCommKeyInt());

                IsConnected = zk.Connect_Net(ip, port);
                if (IsConnected)
                {
                    ConnectedIP = ip;
                    ConnectedPort = port;
                    zk.RegEvent(1, 65535);
                    AppLogger.Info($"تم الاتصال بجهاز البصمة {ip}:{port}.");
                    return true;
                }

                int err = 0;
                zk.GetLastError(ref err);

                // معالجة ذكية للخطأ -6 (كلمة مرور/اتصال خاطئة - Comm Key Mismatch)
                if (err == -6)
                {
                    int currentKey = ConfigHelper.GetCommKeyInt();
                    AppLogger.Warn($"فشل الاتصال برمز -6 (كلمة اتصال خاطئة). جاري فحص الكلمات الشائعة للجهاز {ip}:{port}...");

                    int[] commonKeys = new int[] { 0, 1234, 123456, 1, 888888, 9999, 1111, 4370, 123, 6666, 7777, 8888, 12345, 2000, 2024, 2025, 2026 };
                    foreach (var k in commonKeys)
                    {
                        if (k == currentKey) continue;
                        zk.SetCommPassword(k);
                        if (zk.Connect_Net(ip, port))
                        {
                            IsConnected = true;
                            ConnectedIP = ip;
                            ConnectedPort = port;
                            zk.RegEvent(1, 65535);
                            ConfigHelper.SaveDeviceSettings(ip, port.ToString(), k.ToString());
                            AppLogger.Info($"تم تجاوز الخطأ -6 وتحديد كلمة اتصال الجهاز Comm Key بنجاح: {k}");
                            errorMessage = $"تم كشف كلمة اتصال الجهاز الصحيحة ({k}) وحفظها والاتصال بنجاح!";
                            return true;
                        }
                    }

                    errorMessage = "رمز الخطأ (-6): كلمة اتصال الجهاز (Comm Key) غير متطابقة!\n\n" +
                                   "جهاز البصمة محمي بكلمة اتصال/سر تم تعيينها في إعدادات أمان الجهاز.\n" +
                                   "يرجى إدخال كلمة الاتصال الصحيحة في حقل (كلمة اتصال الجهاز) ثم الضغط على (حفظ الإعدادات والاتصال بالجهاز).";
                }
                else
                {
                    errorMessage = GetFriendlyErrorMessage(err);
                }

                AppLogger.Warn($"فشل الاتصال بجهاز البصمة {ip}:{port} - {errorMessage}");
                return false;
            }
            catch (Exception ex)
            {
                IsConnected = false;
                ConnectedIP = null;
                ConnectedPort = 0;
                errorMessage = ex.Message;
                AppLogger.Error($"استثناء أثناء الاتصال بجهاز البصمة {ip}:{port}", ex);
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
                ConnectedIP = null;
                ConnectedPort = 0;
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

        // 4.1 جلب عنوان IP ومعلومات الشبكة من ذاكرة جهاز البصمة
        public static bool GetDeviceNetworkInfo(out string ip, out string mac, out string mask, out string gateway, out string errorMessage)
        {
            ip = string.Empty;
            mac = string.Empty;
            mask = string.Empty;
            gateway = string.Empty;
            errorMessage = string.Empty;

            if (!IsConnected)
            {
                errorMessage = "الجهاز غير متصل حالياً.";
                return false;
            }

            try
            {
                // 1. محاولة قراءة IP عبر دالة GetDeviceIP المباشرة
                string devIp = string.Empty;
                if (zk.GetDeviceIP(1, ref devIp) && !string.IsNullOrWhiteSpace(devIp))
                {
                    ip = devIp.Trim();
                }

                // 2. إذا لم تتوفر، محاولة قراءتها عبر GetSysOption
                if (string.IsNullOrWhiteSpace(ip))
                {
                    string optIp = string.Empty;
                    if (zk.GetSysOption(1, "IPAddress", out optIp) && !string.IsNullOrWhiteSpace(optIp))
                    {
                        ip = optIp.Trim();
                    }
                }

                // 3. قراءة الماك أدرس
                string devMac = string.Empty;
                if (zk.GetDeviceMAC(1, ref devMac))
                {
                    mac = devMac.Trim();
                }

                // 4. قراءة قناع الشبكة والبوابة إن توفرا
                string optMask = string.Empty;
                if (zk.GetSysOption(1, "NetMask", out optMask)) mask = optMask.Trim();

                string optGw = string.Empty;
                if (zk.GetSysOption(1, "GATEIPAddress", out optGw)) gateway = optGw.Trim();

                if (!string.IsNullOrWhiteSpace(ip))
                    return true;

                int err = 0;
                zk.GetLastError(ref err);
                errorMessage = $"تعذر قراءة الـ IP من الجهاز. رمز الخطأ: {err}";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        // 4.2 البحث واكتشاف أجهزة البصمة المتصلة بالشبكة وجلب عنوان IP الخاص بها (للتوافق)
        public static bool DiscoverDeviceIP(out string discoveredIp, out string discoveredMac, out string rawInfo, out string errorMessage)
        {
            discoveredIp = string.Empty;
            discoveredMac = string.Empty;
            rawInfo = string.Empty;
            errorMessage = string.Empty;

            try
            {
                var list = DiscoverBiometricDevices();
                if (list != null && list.Count > 0)
                {
                    discoveredIp = list[0].IP;
                    discoveredMac = list[0].MAC;
                    rawInfo = $"Device={list[0].DeviceName}, SN={list[0].SerialNumber}, MAC={list[0].MAC}, IP={list[0].IP}";
                    return true;
                }

                errorMessage = "لم يتم العثور على أجهزة بصمة تبث على الشبكة.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// اكتشاف شامل ومتعدد المسارات لأجهزة البصمة عبر الشبكة (UDP Broadcast + فحص ARP + مسح سريع للمنفذ 4370)
        /// دون اشتراط أي اتصال مسبق.
        /// </summary>
        public static List<DiscoveredDeviceInfo> DiscoverBiometricDevices(string customSubnet = null)
        {
            var discovered = new List<DiscoveredDeviceInfo>();
            var seenIps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // قطع أي اتصال نشط حالياً لضمان تحرير المقابس وعدم تضارب الاتصالات
            Disconnect();

            // المسار 1: فحص بث UDP باستخدام ZK SDK عبر كافة كروت الشبكة النشطة
            try
            {
                var broadcastAddresses = GetBroadcastAddresses();
                foreach (var bcast in broadcastAddresses)
                {
                    string buf = string.Empty;
                    bool ok = zk.SearchDevice("UDP", bcast, out buf, 65536);
                    if (ok && !string.IsNullOrWhiteSpace(buf))
                    {
                        var dev = ParseZkSearchBuffer(buf);
                        if (dev != null && !string.IsNullOrWhiteSpace(dev.IP) && seenIps.Add(dev.IP))
                        {
                            dev.Method = "بث UDP (بروتوكول ZKTeco)";
                            discovered.Add(dev);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.Warn("استثناء أثناء فحص بث UDP: " + ex.Message);
            }

            // المسار 2: فحص جدول ARP لنظام Windows للبحث عن عناوين MAC المصنعية الخاصة بـ ZKTeco
            try
            {
                var arpDevices = GetArpZkDevices();
                foreach (var arpDev in arpDevices)
                {
                    if (seenIps.Add(arpDev.IP))
                    {
                        arpDev.Method = "فحص جدول العناوين الفيزيائية (ARP)";
                        discovered.Add(arpDev);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.Warn("استثناء أثناء فحص جدول ARP: " + ex.Message);
            }

            // المسار 3: مسح سريع ومتوازي على المنفذ 4370 (TCP Probe) لكافة النطاقات المتصلة وZKTeco الافتراضية
            try
            {
                var candidateIps = GetCandidateIpsToScan(customSubnet);
                var openPortIps = ScanPort4370Parallel(candidateIps);

                foreach (var ip in openPortIps)
                {
                    if (seenIps.Add(ip))
                    {
                        var dev = new DiscoveredDeviceInfo
                        {
                            IP = ip,
                            Port = 4370,
                            DeviceName = "جهاز بصمة ZKTeco",
                            Method = "فحص مباشر للمنفذ 4370"
                        };
                        discovered.Add(dev);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.Warn("استثناء أثناء المسح السريع للمنفذ 4370: " + ex.Message);
            }

            // المسار 4: الاتصال بالأجهزة المكتشفة لجلب بياناتها التفصيلية (الاسم، السيريال، الماك الحقيقي)
            foreach (var dev in discovered)
            {
                EnrichDeviceInfo(dev);
            }

            return discovered;
        }

        /// <summary>
        /// ترجمة رموز أخطاء ZKTeco إلى رسائل عربية واضحة ومفيدة
        /// </summary>
        public static string GetFriendlyErrorMessage(int errCode)
        {
            switch (errCode)
            {
                case -6:
                    return "رمز الخطأ (-6): كلمة اتصال الجهاز (Comm Key) غير متطابقة أو الجهاز محمي بكلمة سر.";
                case -4:
                    return "رمز الخطأ (-4): انتهت مهلة الاتصال - تعذر الوصول إلى عنوان IP المحدد.";
                case -3:
                    return "رمز الخطأ (-3): خطأ في مقبس الشبكة (Socket Error).";
                case -2:
                    return "رمز الخطأ (-2): خطأ في المعاملات أو المنفذ المحدد.";
                case -1:
                    return "رمز الخطأ (-1): تعذر تحميل مكتبات الاتصال التابعة لـ ZKTeco.";
                case -7:
                    return "رمز الخطأ (-7): الجهاز لم يستجب لأمر الاتصال.";
                default:
                    return $"رمز الخطأ: {errCode}";
            }
        }

        private static void EnrichDeviceInfo(DiscoveredDeviceInfo dev)
        {
            if (string.IsNullOrWhiteSpace(dev.IP)) return;

            try
            {
                var testZk = new zkemkeeper.CZKEMClass();
                int currentKey = ConfigHelper.GetCommKeyInt();
                testZk.SetCommPassword(currentKey);

                bool connected = testZk.Connect_Net(dev.IP, dev.Port > 0 ? dev.Port : 4370);
                if (!connected)
                {
                    int err = 0;
                    testZk.GetLastError(ref err);
                    if (err == -6)
                    {
                        dev.IsPasswordProtected = true;
                        int[] commonKeys = new int[] { 0, 1234, 123456, 1, 888888, 9999, 1111, 4370, 123, 6666, 7777, 8888, 12345, 2000, 2024, 2025, 2026 };
                        foreach (var k in commonKeys)
                        {
                            if (k == currentKey) continue;
                            testZk.SetCommPassword(k);
                            if (testZk.Connect_Net(dev.IP, dev.Port > 0 ? dev.Port : 4370))
                            {
                                dev.CommKey = k;
                                connected = true;
                                break;
                            }
                        }
                    }
                }

                if (connected)
                {
                    try
                    {
                        string ip = string.Empty;
                        if (testZk.GetDeviceIP(1, ref ip) && !string.IsNullOrWhiteSpace(ip))
                            dev.IP = ip.Trim();

                        string mac = string.Empty;
                        if (testZk.GetDeviceMAC(1, ref mac) && !string.IsNullOrWhiteSpace(mac))
                            dev.MAC = mac.Trim();

                        string sn = string.Empty;
                        if (testZk.GetSerialNumber(1, out sn) && !string.IsNullOrWhiteSpace(sn))
                            dev.SerialNumber = sn.Trim();

                        string name = string.Empty;
                        if (testZk.GetSysOption(1, "~DeviceName", out name) && !string.IsNullOrWhiteSpace(name))
                            dev.DeviceName = name.Trim();
                        else if (testZk.GetSysOption(1, "Platform", out name) && !string.IsNullOrWhiteSpace(name))
                            dev.DeviceName = name.Trim();

                        string mask = string.Empty;
                        if (testZk.GetSysOption(1, "NetMask", out mask) && !string.IsNullOrWhiteSpace(mask))
                            dev.SubnetMask = mask.Trim();

                        string gw = string.Empty;
                        if (testZk.GetSysOption(1, "GATEIPAddress", out gw) && !string.IsNullOrWhiteSpace(gw))
                            dev.Gateway = gw.Trim();

                        string fw = string.Empty;
                        if (testZk.GetFirmwareVersion(1, ref fw) && !string.IsNullOrWhiteSpace(fw))
                            dev.Firmware = fw.Trim();
                    }
                    finally
                    {
                        testZk.Disconnect();
                    }
                }
            }
            catch { }
        }

        private static List<string> GetBroadcastAddresses()
        {
            var broadcasts = new List<string> { "255.255.255.255", "192.168.1.255", "192.168.0.255", "192.168.20.255" };
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up || ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                        continue;

                    var ipProps = ni.GetIPProperties();
                    foreach (var u in ipProps.UnicastAddresses)
                    {
                        if (u.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            var ipBytes = u.Address.GetAddressBytes();
                            var maskBytes = u.IPv4Mask?.GetAddressBytes();
                            if (maskBytes != null && maskBytes.Length == 4)
                            {
                                var bcastBytes = new byte[4];
                                for (int i = 0; i < 4; i++)
                                    bcastBytes[i] = (byte)(ipBytes[i] | ~maskBytes[i]);
                                string bcast = new IPAddress(bcastBytes).ToString();
                                if (!broadcasts.Contains(bcast)) broadcasts.Add(bcast);
                            }
                        }
                    }
                }
            }
            catch { }
            return broadcasts;
        }

        private static List<DiscoveredDeviceInfo> GetArpZkDevices()
        {
            var list = new List<DiscoveredDeviceInfo>();
            try
            {
                var psi = new ProcessStartInfo("arp", "-a")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true
                };

                using (var proc = Process.Start(psi))
                {
                    if (proc != null)
                    {
                        string output = proc.StandardOutput.ReadToEnd();
                        proc.WaitForExit(1000);

                        var matches = Regex.Matches(output, @"([0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3})\s+([0-9a-fA-F]{2}[-:][0-9a-fA-F]{2}[-:][0-9a-fA-F]{2}[-:][0-9a-fA-F]{2}[-:][0-9a-fA-F]{2}[-:][0-9a-fA-F]{2})");
                        foreach (Match m in matches)
                        {
                            string ip = m.Groups[1].Value.Trim();
                            string mac = m.Groups[2].Value.Trim().Replace('-', ':').ToUpperInvariant();

                            // التحقق مما إذا كان عنوان الماك يبدأ ببادئة ZKTeco المسجلة دولياً
                            if (mac.StartsWith("00:17:61") || mac.StartsWith("E0:62:90") || mac.StartsWith("00:0B:91"))
                            {
                                list.Add(new DiscoveredDeviceInfo
                                {
                                    IP = ip,
                                    MAC = mac,
                                    Port = 4370,
                                    DeviceName = "جهاز بصمة ZKTeco (عبر MAC)"
                                });
                            }
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        private static List<string> GetCandidateIpsToScan(string customSubnet)
        {
            var ips = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 1. عناوين ZKTeco المصنعية الشائعة جداً
            string[] commonZkDefaults = new string[]
            {
                "192.168.1.201", "192.168.1.202", "192.168.1.200", "192.168.1.203", "192.168.1.250",
                "192.168.0.201", "192.168.0.202", "192.168.0.200",
                "192.168.20.201", "192.168.20.200", "192.168.20.20", "192.168.20.202",
                "10.0.0.201"
            };
            foreach (var cip in commonZkDefaults) ips.Add(cip);

            // 2. إذا حدد المستخدم نطاقاً مخصصاً (مثلاً: 192.168.1 أو 192.168.20)
            if (!string.IsNullOrWhiteSpace(customSubnet))
            {
                string basePrefix = customSubnet.Trim().TrimEnd('.');
                var parts = basePrefix.Split('.');
                if (parts.Length == 3)
                {
                    for (int i = 1; i <= 254; i++) ips.Add($"{basePrefix}.{i}");
                }
                else if (parts.Length == 4)
                {
                    ips.Add(basePrefix);
                }
            }

            // 3. إضافة النطاقات المتصلة حالياً بكروت الشبكة في الكمبيوتر
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up || ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                        continue;

                    var ipProps = ni.GetIPProperties();
                    foreach (var u in ipProps.UnicastAddresses)
                    {
                        if (u.Address.AddressFamily == AddressFamily.InterNetwork)
                        {
                            string localIp = u.Address.ToString();
                            var p = localIp.Split('.');
                            if (p.Length == 4)
                            {
                                string prefix = $"{p[0]}.{p[1]}.{p[2]}";
                                for (int i = 1; i <= 254; i++)
                                {
                                    ips.Add($"{prefix}.{i}");
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            return ips.ToList();
        }

        private static List<string> ScanPort4370Parallel(List<string> candidateIps)
        {
            var openIps = new ConcurrentBag<string>();
            if (candidateIps == null || candidateIps.Count == 0) return openIps.ToList();

            Parallel.ForEach(candidateIps, new ParallelOptions { MaxDegreeOfParallelism = 80 }, ip =>
            {
                try
                {
                    using (var client = new TcpClient())
                    {
                        var ar = client.BeginConnect(ip, 4370, null, null);
                        if (ar.AsyncWaitHandle.WaitOne(180, false))
                        {
                            client.EndConnect(ar);
                            openIps.Add(ip);
                        }
                    }
                }
                catch { }
            });

            return openIps.Distinct().ToList();
        }

        private static DiscoveredDeviceInfo ParseZkSearchBuffer(string buf)
        {
            if (string.IsNullOrWhiteSpace(buf)) return null;

            var dev = new DiscoveredDeviceInfo();
            var matchIp = Regex.Match(buf, @"IP=([0-9\.]+)");
            if (matchIp.Success) dev.IP = matchIp.Groups[1].Value.Trim();

            var matchMac = Regex.Match(buf, @"MAC=([0-9a-fA-F:]+)");
            if (matchMac.Success) dev.MAC = matchMac.Groups[1].Value.Trim();

            var matchSn = Regex.Match(buf, @"SN=([^\s\t\r\n]+)");
            if (matchSn.Success) dev.SerialNumber = matchSn.Groups[1].Value.Trim();

            var matchDev = Regex.Match(buf, @"Device=([^\s\t\r\n]+)");
            if (matchDev.Success) dev.DeviceName = matchDev.Groups[1].Value.Trim();

            var matchMask = Regex.Match(buf, @"Mask=([0-9\.]+)");
            if (matchMask.Success) dev.SubnetMask = matchMask.Groups[1].Value.Trim();

            var matchGw = Regex.Match(buf, @"Gate=([0-9\.]+)");
            if (matchGw.Success) dev.Gateway = matchGw.Groups[1].Value.Trim();

            if (string.IsNullOrWhiteSpace(dev.DeviceName)) dev.DeviceName = "جهاز بصمة ZKTeco";

            return !string.IsNullOrWhiteSpace(dev.IP) ? dev : null;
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
