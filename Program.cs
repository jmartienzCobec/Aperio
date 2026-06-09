using System.IO;
using System.Text;
using Aperio.Configuration;
using Aperio.Models;
using Aperio.Services;

if (args.Length < 1)
{
    Console.WriteLine("Usage: docgen <repo-path> [provider] [model-id]");
    Console.WriteLine("  API keys are read from appsettings.json (or environment variables).");
    Console.WriteLine("  Provider: openai | anthropic | gemini");
    return;
}

string repoPath = args[0];
string? providerArg = args.Length > 1 ? args[1].ToLowerInvariant() : null;
string? modelArg = args.Length > 2 ? args[2] : null;

if (!Directory.Exists(repoPath))
{
    Console.WriteLine($"Error: Directory {repoPath} does not exist.");
    return;
}

var settings = AppConfiguration.Load();
var configuredProviders = GetConfiguredProviders(settings);

if (configuredProviders.Count == 0)
{
    Console.WriteLine("Error: No API keys found. Set keys in appsettings.json under Ai:OpenAi, Ai:Anthropic, or Ai:Gemini.");
    return;
}

string? provider = providerArg;
if (provider is not null && !IsKnownProvider(provider))
{
    Console.WriteLine($"Error: Unknown provider '{providerArg}'. Use openai, anthropic, or gemini.");
    return;
}

if (provider is not null && !configuredProviders.Any(p => p.Key == provider))
{
    Console.WriteLine($"Error: Provider '{provider}' has no API key in appsettings.json.");
    return;
}

provider ??= SelectionMenu.SelectProvider(configuredProviders);
if (provider is null)
    return;

string apiKey = AppConfiguration.GetApiKey(settings, provider)!;
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine($"Error: API key for {provider} is empty.");
    return;
}

Console.WriteLine($"Fetching available models from {provider}...");
IReadOnlyList<ModelOption> availableModels;
try
{
    availableModels = await ModelCatalog.ListChatModelsAsync(provider, apiKey);
}
catch (Exception ex)
{
    Console.WriteLine($"Error listing models from {provider}: {ex.Message}");
    return;
}

string? modelId = modelArg;
if (modelId is not null && !availableModels.Any(m => m.Id.Equals(modelId, StringComparison.OrdinalIgnoreCase)))
{
    Console.WriteLine($"Warning: '{modelId}' was not in the API model list; proceeding anyway.");
    modelId = modelArg;
}
else
{
    modelId ??= SelectionMenu.SelectModel(availableModels)?.Id;
}

if (string.IsNullOrWhiteSpace(modelId))
    return;

Console.WriteLine($"[1/3] Initializing {provider} engine with {modelId}...");
var engine = new DocumentationEngine(provider, apiKey, modelId);

Console.WriteLine("[2/3] Scanning code repository...");
var project = CodeScanner.ScanProject(repoPath);

var combinedDocs = new StringBuilder();

foreach (var file in project.Files)
{
    Console.WriteLine($" -> Documenting: {file.RelativePath}");
    try
    {
        string analysis = await engine.DocumentChunkAsync(file);
        combinedDocs.AppendLine($"""
            <article class="bg-white p-6 rounded-lg shadow-sm border border-gray-200">
                <h2 class="text-2xl font-bold text-gray-900 mb-4 border-b pb-2">{file.RelativePath}</h2>
                <div class="prose max-w-none text-gray-700">
                    {analysis}
                </div>
            </article>
            """);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[!](Error analyzing {file.RelativePath}): {ex.Message}");
    }
}

Console.WriteLine("[3/3] Assembling HTML Document...");
string absoluteOutputHtml = HtmlGenerator.GeneratePage(project.ProjectName, combinedDocs.ToString());

string outputPath = Path.Combine(repoPath, "intelligent_docs.html");
await File.WriteAllTextAsync(outputPath, absoluteOutputHtml);

Console.WriteLine($"\nSuccess! Documentation written to: {outputPath}");

static List<(string Key, string Label)> GetConfiguredProviders(AppSettings settings)
{
    var providers = new List<(string Key, string Label)>();
    if (!string.IsNullOrWhiteSpace(settings.Ai.OpenAi.ApiKey))
        providers.Add(("openai", "OpenAI"));
    if (!string.IsNullOrWhiteSpace(settings.Ai.Anthropic.ApiKey))
        providers.Add(("anthropic", "Anthropic"));
    if (!string.IsNullOrWhiteSpace(settings.Ai.Gemini.ApiKey))
        providers.Add(("gemini", "Gemini"));
    return providers;
}

static bool IsKnownProvider(string provider) =>
    provider is "openai" or "anthropic" or "gemini";
