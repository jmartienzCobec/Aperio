using Anthropic.SDK;
using Aperio.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

public class DocumentationEngine
{
    private readonly IChatCompletionService _chatCompletion;

    public DocumentationEngine(string provider, string apiKey, string modelId)
    {
        var builder = Kernel.CreateBuilder();

        switch (provider.ToLowerInvariant())
        {
            case "openai":
                builder.AddOpenAIChatCompletion(modelId, apiKey);
                break;
            case "anthropic":
                var anthropicClient = new AnthropicClient(apiKey);
                var chatClient = new ChatClientBuilder(anthropicClient.Messages)
                    .ConfigureOptions(options => options.ModelId = modelId)
                    .Build();
                builder.Services.AddSingleton<IChatCompletionService>(chatClient.AsChatCompletionService());
                break;
            case "gemini":
                builder.AddGoogleAIGeminiChatCompletion(modelId, apiKey);
                break;
            default:
                throw new ArgumentException($"Provider '{provider}' is not supported. Use openai, anthropic, or gemini.");
        }

        var kernel = builder.Build();
        _chatCompletion = kernel.GetRequiredService<IChatCompletionService>();
    }

    public async Task<string> DocumentChunkAsync(string filename, string fileContent)
    {
        return await DocumentChunkAsync(new FileMetadata
        {
            RelativePath = filename,
            Content = fileContent
        });
    }

    public async Task<string> DocumentChunkAsync(FileMetadata file)
    {
        var structureSummary = BuildStructureSummary(file);

        var prompt = $"""
            Analyze the following source code file: "{file.RelativePath}".
            Extract the core feature implementations and high-level business logic.
            Output HTML fragments wrapped in clean structural tags (e.g., <section>, <h3>, <p>, <ul>).
            Do not output a full HTML page, and do not use markdown blocks.
            {structureSummary}

            Source Code:
            ```
            {file.Content}
            ```
            """;

        var chatHistory = new ChatHistory();
        chatHistory.AddUserMessage(prompt);

        var result = await _chatCompletion.GetChatMessageContentAsync(chatHistory);
        return result.Content ?? string.Empty;
    }

    private static string BuildStructureSummary(FileMetadata file)
    {
        if (file.Types.Count == 0)
            return "";

        var lines = file.Types.Select(t =>
            $"- {t.Kind} {t.Name}: {string.Join(", ", t.Members)}");

        return $"""
            
            Detected structure (from static analysis):
            {string.Join(Environment.NewLine, lines)}
            """;
    }
}
