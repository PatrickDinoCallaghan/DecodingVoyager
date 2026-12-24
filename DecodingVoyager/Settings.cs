using System.Configuration;

namespace DecodingVoyager;

internal static class Settings
{
    public static string PathFor(string key)
    {
        var value = ConfigurationManager.AppSettings[key];
        if (string.IsNullOrWhiteSpace(value))
            throw new ConfigurationErrorsException($"Set {key} in App.config.");

        return Path.GetFullPath(Environment.ExpandEnvironmentVariables(value), AppContext.BaseDirectory);
    }
}
