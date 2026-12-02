# DotNet Generative AI Starter

This is a .NET Web API application that demonstrates using generative AI services through the Microsoft.Extensions.AI abstraction. It currently supports OpenAI but can be configured to work with other providers like Qwen.

## Getting Started

### Prerequisites
- .NET 10 SDK
- A compatible AI service endpoint and API key

### Configuration

The application uses configuration from `appsettings.json` to determine the AI provider settings:

```json
{
  "Ai": {
    "Endpoint": "http://localhost:11434",
    "Model": "qwen3-coder:30b",  
    "ApiKey": ""
  }
}
```

### Using with Qwen

To use this application with Qwen models:

1. **For local Qwen models using Ollama**:
   - Set the endpoint to `http://localhost:11434` 
   - Set the model to the name of your Qwen model (e.g., `qwen2:7b`, `qwen2:14b`, or `qwen3-coder:30b`)
   - No API key is required for local models
   - Make sure Ollama service is running (`ollama serve`)

2. **For remote Qwen services**:
   - Set the endpoint to the Qwen service URL
   - Set the model to the appropriate Qwen model name
   - Provide your API key in the `ApiKey` field

### Running the Application

```bash
dotnet run --environment Qwen
```

The application will start and listen on the default port (typically 5000 or 5001).

## API Endpoints

- **POST** `/api/ai/chat`
  - Sends a chat prompt to the AI service
  - Request body: `{ "prompt": "your question here" }`
  - Response: `{"answer": "AI response text"}`

## Building and Deployment

```bash
dotnet build
dotnet publish -c Release
```

## Architecture

The application follows a clean architecture pattern with:
- Controller layer for handling HTTP requests
- Service layer for business logic  
- Options layer for configuration management
- Microsoft.Extensions.AI abstraction for easy provider switching