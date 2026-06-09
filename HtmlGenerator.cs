using System.Text;

public static class HtmlGenerator
{
    public static string GeneratePage(string projectName, string documentBodyHtml)
    {
        return $$"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <title>{{projectName}} Documentation</title>
            <script src="https://cdn.tailwindcss.com"></script>
        </head>
        <body class="bg-gray-50 text-gray-800">
            <div class="max-w-5xl mx-auto px-4 py-8">
                <header class="mb-12 border-b pb-6">
                    <h1 class="text-4xl font-extrabold text-indigo-900">{{projectName}}</h1>
                    <p class="text-sm text-gray-500 mt-2">Generated dynamically via Intelligent Code Scanning</p>
                </header>
                <main class="space-y-12">
                    {{documentBodyHtml}}
                </main>
            </div>
        </body>
        </html>
        """;
    }
}
