# Setting up DotNet Generative AI Starter with Qwen

This guide explains how to configure and run the application with Qwen models, either locally using Ollama or remotely.

## Prerequisites

1. **.NET 10 SDK** installed
2. **Ollama** installed (for local Qwen models) or access to a Qwen API endpoint (for remote models)

## Using Local Qwen Models with Ollama

### 1. Install and Run Ollama

If you don't have Ollama installed:

```bash
# Download and install Ollama from https://ollama.com/download
```

### 2. Pull a Qwen Model

Run this in your terminal:

```bash
ollama pull qwen2:7b
```

### 3. Run Ollama Server

Ollama should run automatically after installation, but to ensure it's running:

```bash
ollama serve
```

### 4. Configure the Application

Update `appsettings.json` or create `appsettings.Qwen.json` with:

```json
{
  "Ai": {
    "Endpoint": "http://localhost:11434",
    "Model": "qwen2:7b",
    "ApiKey": ""
  }
}
```

### 5. Run the Application

Build and run the application:

```bash
dotnet build
dotnet run --environment Qwen
```

## Using Remote Qwen API

If you're using a hosted Qwen service:

1. Set the Endpoint to your Qwen API endpoint (e.g., `https://dashscope.aliyuncs.com/api/v1`)
2. Set the Model to the appropriate Qwen model name
3. Provide your API key in the `ApiKey` field

Example configuration for remote Qwen:
```json
{
  "Ai": {
    "Endpoint": "https://dashscope.aliyuncs.com/api/v1",
    "Model": "qwen-plus",
    "ApiKey": "your-api-key-here"
  }
}
```

## Testing the API

Once the application is running, you can test the chat endpoint with:

```bash
curl -X POST "http://localhost:5000/api/ai/chat" \
  -H "Content-Type: application/json" \
  -d '{"prompt": "What is the capital of France?"}'
```

## Expected Response

The API should return a JSON response like:
```json
{
  "answer": "The capital of France is Paris."
}
```

## Troubleshooting

### Connection Issues

If you get connection errors with local models:
1. Check if Ollama server is running (`ollama serve`)
2. Verify the endpoint in your configuration matches what Ollama is listening on
3. Try accessing `http://localhost:11434` directly in your browser to confirm Ollama is working

### Model Issues

If you get model loading errors:
1. Check that the model name in your configuration exactly matches the one pulled with Ollama
2. Use `ollama list` to see available models
3. Pull the required model if it's not installed

## Model Recommendations

For local Qwen models, consider these popular options:
- `qwen2:7b` - Good balance of performance and size
- `qwen2:14b` - Larger model with better performance 
- `qwen2:0.5b` - Smaller, fast model for testing

These setup guides allow you to use the application flexibly with either OpenAI or Qwen providers while maintaining the same codebase and user experience.