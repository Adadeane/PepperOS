// Startup diagnostics: appends timestamped lines to pepperos-startup.log
// in the app's LocalState folder, so a launch crash can be located after
// the fact via the Device Portal file explorer. Every call is fire-and-
// forget and never throws: logging must never be the thing that kills
// the app.

using System;
using System.IO;
using Windows.Storage;

namespace PepperOS
{
    internal static class StartupLog
    {
        private const string FileName = "pepperos-startup.log";

        public static void Write(string line)
        {
            try
            {
                // LocalFolder is the on-disk LocalState directory.
                string path = Path.Combine(ApplicationData.Current.LocalFolder.Path, FileName);
                File.AppendAllText(path, DateTimeOffset.UtcNow.ToString("o") + " " + line + "\r\n");
            }
            catch
            {
                // Logging must never crash the app.
            }
        }

        public static void WriteException(string where, Exception ex)
        {
            try
            {
                string hresult = "unknown";
                try { hresult = "0x" + ex.HResult.ToString("X8"); } catch { }
                Write(where + " EXCEPTION: " + ex.GetType().FullName
                    + " HResult=" + hresult
                    + " Message=" + ex.Message
                    + " Stack=" + ex.StackTrace);
            }
            catch
            {
                // Logging must never crash the app.
            }
        }
    }
}
