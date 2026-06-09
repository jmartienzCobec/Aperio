# Aperio

CLI tool that scans a code repository and generates AI-powered HTML documentation.

## Setup

1. Clone the repo and restore packages:

   ```bash
   dotnet restore
   ```

2. Create `appsettings.json` in the project root (if missing after clone) and add your API keys:

   ```json
   {
     "Ai": {
       "OpenAi": { "ApiKey": "" },
       "Anthropic": { "ApiKey": "" },
       "Gemini": { "ApiKey": "" }
     }
   }
   ```

   A blank `appsettings.json` was committed to the repo for reference; local edits with real keys are gitignored and will not be pushed.

3. Run:

   ```bash
   dotnet run -- <repo-path> [provider] [model-id]
   ```

   Providers: `openai`, `anthropic`, `gemini`.
