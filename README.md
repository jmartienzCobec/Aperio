# Aperio

CLI tool that scans a code repository and generates AI-powered HTML documentation.

## Setup

1. Clone the repo and restore packages:

   ```bash
   dotnet restore
   ```

2. Copy the example config and add your API keys:

   ```bash
   cp appsettings.example.json appsettings.json
   ```

   Or on Windows: `copy appsettings.example.json appsettings.json`

3. Run:

   ```bash
   dotnet run -- <repo-path> [provider] [model-id]
   ```

   Providers: `openai`, `anthropic`, `gemini`. API keys live in `appsettings.json` (not committed).
