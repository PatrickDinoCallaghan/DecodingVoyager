using System;
using System.Configuration;
using System.IO;

namespace DecodingVoyager
{
    internal static class Settings
    {
        public static string PathFor(string key)
        {
            var value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(value))
                throw new ConfigurationErrorsException($"Set {key} in App.config.");

            string path = Environment.ExpandEnvironmentVariables(value);
            return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path));
        }
    }
}
