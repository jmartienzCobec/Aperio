using Aperio.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.EnvironmentVariables;

namespace Aperio.Configuration;

public static class AppConfiguration
{
    public static AppSettings Load()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        var settings = new AppSettings();
        configuration.Bind(settings);
        return settings;
    }

    public static string? GetApiKey(AppSettings settings, string provider)
    {
        return provider switch
        {
            "openai" => settings.Ai.OpenAi.ApiKey,
            "anthropic" => settings.Ai.Anthropic.ApiKey,
            "gemini" => settings.Ai.Gemini.ApiKey,
            _ => null
        };
    }
}
