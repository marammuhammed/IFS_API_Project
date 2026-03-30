using System.Text.Json;

namespace ApiFramework.Configuration;

/// <summary>
/// Base URL order: environment JSONPLACEHOLDER_BASE_URL, else appsettings.json.
/// </summary>
public static class AppConfig
{
    public static string GetBaseUrl()
    {
        var fromEnv = Environment.GetEnvironmentVariable("JSONPLACEHOLDER_BASE_URL");
        if (!string.IsNullOrWhiteSpace(fromEnv))
            return fromEnv.Trim().TrimEnd('/');

        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var json = File.ReadAllText(path);
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement
            .GetProperty("JsonPlaceholder")
            .GetProperty("BaseUrl")
            .GetString()!
            .TrimEnd('/');
    }
}
