using System;
using System.IO;
using System.Text;

namespace DF_Manager.Helpers
{
    /// <summary>
    /// سجل أخطاء وتشخيص بسيط وآمن (لا يوقف البرنامج عند فشل الكتابة)
    /// </summary>
    public static class AppLogger
    {
        private static readonly object SyncRoot = new object();

        private static string LogDirectory
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "DF_Manager",
                    "logs");
            }
        }

        public static void Info(string message)
        {
            Write("INFO", message, null);
        }

        public static void Warn(string message)
        {
            Write("WARN", message, null);
        }

        public static void Error(string message, Exception exception = null)
        {
            Write("ERROR", message, exception);
        }

        private static void Write(string level, string message, Exception exception)
        {
            try
            {
                lock (SyncRoot)
                {
                    Directory.CreateDirectory(LogDirectory);
                    string filePath = Path.Combine(LogDirectory, $"app-{DateTime.Now:yyyyMMdd}.log");

                    var builder = new StringBuilder();
                    builder.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
                           .Append(" [").Append(level).Append("] ")
                           .Append(message ?? string.Empty);

                    if (exception != null)
                    {
                        builder.AppendLine().Append(exception);
                    }

                    File.AppendAllText(filePath, builder.AppendLine().ToString(), Encoding.UTF8);
                }
            }
            catch
            {
                // لا يجب أن يتسبب السجل نفسه في إيقاف النظام
            }
        }
    }
}
