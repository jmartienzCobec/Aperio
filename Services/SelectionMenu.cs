using Aperio.Models;

namespace Aperio.Services;

public static class SelectionMenu
{
    public static string? SelectProvider(IReadOnlyList<(string Key, string Label)> providers)
    {
        if (providers.Count == 0)
        {
            Console.WriteLine("No providers configured. Add API keys to appsettings.json.");
            return null;
        }

        if (providers.Count == 1)
            return providers[0].Key;

        Console.WriteLine();
        Console.WriteLine("Select AI provider:");
        for (int i = 0; i < providers.Count; i++)
            Console.WriteLine($"  {i + 1}. {providers[i].Label}");

        return PromptSelection(providers.Select(p => p.Key).ToList(), "provider");
    }

    public static ModelOption? SelectModel(IReadOnlyList<ModelOption> models)
    {
        if (models.Count == 0)
        {
            Console.WriteLine("No chat models returned by the provider API.");
            return null;
        }

        Console.WriteLine();
        Console.WriteLine($"Available chat models ({models.Count} from API):");
        for (int i = 0; i < models.Count; i++)
        {
            var model = models[i];
            if (model.DisplayName.Equals(model.Id, StringComparison.OrdinalIgnoreCase))
                Console.WriteLine($"  {i + 1}. {model.Id}");
            else
                Console.WriteLine($"  {i + 1}. {model.DisplayName} ({model.Id})");
        }

        var index = PromptIndex(models.Count, "model");
        return index is null ? null : models[index.Value];
    }

    private static string? PromptSelection(IReadOnlyList<string> options, string label)
    {
        var index = PromptIndex(options.Count, label);
        return index is null ? null : options[index.Value];
    }

    private static int? PromptIndex(int count, string label)
    {
        while (true)
        {
            Console.Write($"Enter number for {label} (1-{count}), or q to quit: ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input) || input.Equals("q", StringComparison.OrdinalIgnoreCase))
                return null;

            if (int.TryParse(input, out int selection) && selection >= 1 && selection <= count)
                return selection - 1;

            Console.WriteLine($"Invalid selection. Enter a number between 1 and {count}.");
        }
    }
}
