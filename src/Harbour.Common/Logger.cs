using System;

namespace Harbour.Common
{
    public static class Logger
    {
        public static void Log(string message)
        {
            if (AppConfig.Get("Harbour:LogLevel", "Info") == "Off") return;
            Console.WriteLine(DateTime.Now.ToString("s") + " " + message);
        }
    }
}
