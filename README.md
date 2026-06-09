# Aperio

CLI tool that scans a code repository and generates AI-powered HTML documentation.

## Setup

1. Clone the repo and restore packages:

   ```bash
   dotnet restore
   ```

2. Add your API keys to `appsettings.json` (blank template is in the repo; local edits are not committed).

3. Run:

   ```bash
   dotnet run -- <repo-path> [provider] [model-id]
   ```

   Providers: `openai`, `anthropic`, `gemini`.
