using System.Text.Json;
using Microsoft.Extensions.AI;

namespace DotNetGenerativeAI.Api.Services;

public class OllamaChatClient : IChatClient
{
    private readonly string _endpoint;
    private readonly string _model;
    
    public OllamaChatClient(string endpoint, string model)
    {
        _endpoint = endpoint;
        _model = model;
    }
    
    public async Task<ChatResponse> GetResponseAsync(
        string prompt, 
        ChatRequestOptions? options = null, 
        CancellationToken cancellationToken = default)
    {
        using var httpClient = new HttpClient();
        
        // Create the request body for Ollama
        var requestBody = new
        {
            model = _model,
            prompt = prompt,
            stream = false
        };
        
        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, null, "application/json");
        
        // Call Ollama endpoint (which is OpenAI-compatible)
        var response = await httpClient.PostAsync($"{_endpoint}/api/generate", content, cancellationToken);
        var responseJson = await response.Content.ReadAsStringAsync();
        
        // Parse the response
        using var doc = JsonDocument.Parse(responseJson);
        var responseText = doc.RootElement.GetProperty("response").GetString() ?? string.Empty;
        
        return new ChatResponse(responseText);
    }
    
    public async IAsyncEnumerable<ChatResponse> GetStreamedResponseAsync(
        string prompt, 
        ChatRequestOptions? options = null, 
        CancellationToken cancellationToken = default)
    {
        // For simplicity, we'll just yield the regular response
        var response = await GetResponseAsync(prompt, options, cancellationToken);
        yield return response;
    }
    
    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        // We'll just use the first message as a prompt for simplicity
        var prompt = string.Join("\n", messages.Select(m => m.Content));
        return GetResponseAsync(prompt, null, cancellationToken);
    }
    
    public IAsyncEnumerable<ChatResponse> GetStreamedResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var prompt = string.Join("\n", messages.Select(m => m.Content));
        return GetStreamedResponseAsync(prompt, null, cancellationToken);
    }
    
    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        return null;
    }
    
    public void Dispose()
    {
        // Nothing to dispose
    }
}