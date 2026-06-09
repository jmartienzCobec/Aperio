namespace Aperio.Models;

public sealed class AppSettings
{
    public AiSettings Ai { get; set; } = new();
}

public sealed class AiSettings
{
    public ProviderCredentials OpenAi { get; set; } = new();
    public ProviderCredentials Anthropic { get; set; } = new();
    public ProviderCredentials Gemini { get; set; } = new();
}

public sealed class ProviderCredentials
{
    public string ApiKey { get; set; } = "";
}
