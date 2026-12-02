# DotNet Generative AI Starter

A .NET Web API that sends chat prompts to a local Qwen model served by Ollama.

## Prerequisites

- .NET 10 SDK
- [Ollama](https://ollama.com/) with a Qwen model downloaded

## Configuration

The default configuration is in `src/DotNetGenerativeAI.Api/appsettings.json`:

```json
{
  "Ai": {
    "Endpoint": "http://localhost:11434",
    "Model": "qwen3-coder:30b",
    "ApiKey": ""
  }
}
```

The `Qwen` environment configuration in `src/DotNetGenerativeAI.Api/appsettings.Qwen.json` uses `qwen2:7b` instead. Ollama runs locally at `http://localhost:11434`, so no API key is needed. Change `Ai:Model` to the exact name of a model available in your Ollama installation.

## Run

From the repository root, download the model configured in the default settings and start the API:

```bash
ollama pull qwen3-coder:30b
cd src/DotNetGenerativeAI.Api
dotnet run
```

To use the `appsettings.Qwen.json` configuration instead, download its model and set the environment to `Qwen`:

```bash
ollama pull qwen2:7b
dotnet run --environment Qwen
```

Make sure the Ollama service is running before sending requests.

## API

- **POST** `/api/ai/chat`
- Request: `{"prompt":"your question here"}`
- Response: `{"answer":"AI response text"}`

## Build

Run these commands from `src/DotNetGenerativeAI.Api`:

```bash
dotnet build
dotnet publish -c Release
```
