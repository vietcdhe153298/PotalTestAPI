using System.Configuration;

namespace SupermarketInventoryChecker.Configuration;

internal static class AppConfiguration
{
    public static ConnectionStringSettings GetConnectionString(string name) =>
        ConfigurationManager.ConnectionStrings[name]
        ?? throw new ConfigurationErrorsException($"Connection string '{name}' was not found.");

    public static string GetAppSettingOrDefault(string key, string defaultValue) =>
        ConfigurationManager.AppSettings[key] ?? defaultValue;
}
