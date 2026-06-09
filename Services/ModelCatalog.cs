using Anthropic.SDK;
using Aperio.Models;
using Google.GenAI;
using Google.GenAI.Types;
using OpenAI.Models;

namespace Aperio.Services;

/// <summary>
/// Fetches chat-capable models from each provider's list-models API.
/// OpenAI: GET /v1/models (filtered for chat completions).
/// Anthropic: GET /v1/models with pagination.
/// Gemini: GET /v1beta/models (filtered for generateContent).
/// </summary>
public static class ModelCatalog
{
    private static readonly string[] OpenAiChatPrefixes = ["gpt-", "chatgpt-", "o1", "o3", "o4", "ft:gpt-"];
    private static readonly string[] OpenAiChatBlacklist = [
        "embedding", "moderation", "whisper", "dall-e", "tts", "realtime",
        "audio", "transcribe", "davinci", "babbage", "ada", "instruct", "search", "sora"
    ];

    public static async Task<IReadOnlyList<ModelOption>> ListChatModelsAsync(string provider, string apiKey)
    {
        return provider switch
        {
            "openai" => await ListOpenAiChatModelsAsync(apiKey),
            "anthropic" => await ListAnthropicChatModelsAsync(apiKey),
            "gemini" => await ListGeminiChatModelsAsync(apiKey),
            _ => throw new ArgumentException($"Provider '{provider}' is not supported.")
        };
    }

    private static async Task<IReadOnlyList<ModelOption>> ListOpenAiChatModelsAsync(string apiKey)
    {
        var client = new OpenAIModelClient(apiKey);
        var response = await client.GetModelsAsync();

        var models = response.Value
            .Where(m => IsOpenAiChatModel(m.Id))
            .Select(m => new ModelOption(m.Id, m.Id))
            .OrderBy(m => m.Id, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return models;
    }

    private static bool IsOpenAiChatModel(string modelId)
    {
        if (string.IsNullOrWhiteSpace(modelId))
            return false;

        var id = modelId.ToLowerInvariant();
        if (!OpenAiChatPrefixes.Any(prefix => id.StartsWith(prefix, StringComparison.Ordinal)))
            return false;

        return !OpenAiChatBlacklist.Any(blocked => id.Contains(blocked, StringComparison.Ordinal));
    }

    private static async Task<IReadOnlyList<ModelOption>> ListAnthropicChatModelsAsync(string apiKey)
    {
        var client = new AnthropicClient(apiKey);
        var models = new List<ModelOption>();
        string? afterId = null;

        while (true)
        {
            var page = await client.Models.ListModelsAsync(beforeId: null, afterId: afterId, limit: 1000);
            if (page.Models is not null)
            {
                foreach (var model in page.Models)
                {
                    var displayName = string.IsNullOrWhiteSpace(model.DisplayName) ? model.Id : model.DisplayName;
                    models.Add(new ModelOption(model.Id, displayName));
                }
            }

            if (!page.HasMore)
                break;

            afterId = page.LastId;
            if (string.IsNullOrWhiteSpace(afterId))
                break;
        }

        return models
            .DistinctBy(m => m.Id, StringComparer.OrdinalIgnoreCase)
            .OrderBy(m => m.DisplayName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static async Task<IReadOnlyList<ModelOption>> ListGeminiChatModelsAsync(string apiKey)
    {
        using var client = new Client(vertexAI: false, apiKey: apiKey);
        var config = new ListModelsConfig { PageSize = 100 };
        var pager = await client.Models.ListAsync(config);

        var models = new List<ModelOption>();
        await foreach (var model in pager)
        {
            if (!SupportsGenerateContent(model))
                continue;

            var id = NormalizeGeminiModelId(model.Name);
            if (string.IsNullOrWhiteSpace(id))
                continue;

            var displayName = string.IsNullOrWhiteSpace(model.DisplayName) ? id : model.DisplayName;
            models.Add(new ModelOption(id, displayName));
        }

        return models
            .DistinctBy(m => m.Id, StringComparer.OrdinalIgnoreCase)
            .OrderBy(m => m.DisplayName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool SupportsGenerateContent(Model model)
    {
        if (model.SupportedActions is null)
            return model.Name?.Contains("gemini", StringComparison.OrdinalIgnoreCase) == true;

        return model.SupportedActions.Any(action =>
            action.Equals("generateContent", StringComparison.OrdinalIgnoreCase));
    }

    private static string NormalizeGeminiModelId(string? resourceName)
    {
        if (string.IsNullOrWhiteSpace(resourceName))
            return "";

        const string prefix = "models/";
        return resourceName.StartsWith(prefix, StringComparison.Ordinal)
            ? resourceName[prefix.Length..]
            : resourceName;
    }
}
