using Microsoft.Extensions.Configuration;

namespace Harbour.Common
{
    // Set once at startup so any class can read settings without having them injected.
    public static class AppConfig
    {
        public static IConfiguration Configuration { get; set; }

        public static string Get(string key, string fallback)
        {
            var value = Configuration == null ? null : Configuration[key];
            return string.IsNullOrEmpty(value) ? fallback : value;
        }
    }
}
