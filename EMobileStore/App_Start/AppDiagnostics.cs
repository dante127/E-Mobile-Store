using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Web.Hosting;

namespace EMobileStore
{
    /// <summary>
    /// Writes operational errors to the configured trace listeners and to a
    /// small rotating file under App_Data/logs. File logging is best-effort so
    /// diagnostics can never take down the application.
    /// </summary>
    public static class AppDiagnostics
    {
        private const long MaxLogBytes = 1024 * 1024;
        private static readonly object Sync = new object();
        private static volatile bool fileLoggingDisabled;

        public static void Error(string message, Exception exception)
        {
            Write("ERROR", message, exception);
        }

        public static void Warning(string message)
        {
            Write("WARN", message, null);
        }

        private static void Write(string level, string message, Exception exception)
        {
            var entry = string.Format(
                CultureInfo.InvariantCulture,
                "{0:O} [{1}] {2}{3}{4}",
                DateTime.UtcNow,
                level,
                message,
                exception == null ? string.Empty : Environment.NewLine,
                exception == null ? string.Empty : exception.ToString());

            if (level == "ERROR")
            {
                Trace.TraceError("{0}", entry);
            }
            else
            {
                Trace.TraceWarning("{0}", entry);
            }

            if (fileLoggingDisabled)
            {
                return;
            }

            try
            {
                var directory = HostingEnvironment.MapPath("~/App_Data/logs");
                if (string.IsNullOrEmpty(directory))
                {
                    return;
                }

                lock (Sync)
                {
                    Directory.CreateDirectory(directory);
                    var path = Path.Combine(directory, "emobile-store.log");
                    var file = new FileInfo(path);
                    if (file.Exists && file.Length >= MaxLogBytes)
                    {
                        var previous = path + ".1";
                        if (File.Exists(previous))
                        {
                            File.Delete(previous);
                        }

                        File.Move(path, previous);
                    }

                    File.AppendAllText(path, entry + Environment.NewLine);
                }
            }
            catch (Exception logException)
            {
                fileLoggingDisabled = true;
                Trace.TraceError("File logging was disabled: {0}", logException);
            }
        }
    }
}
