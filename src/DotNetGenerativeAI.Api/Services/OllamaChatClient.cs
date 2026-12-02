using System.Text.Json;
using System.Runtime.CompilerServices;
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
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var prompt = string.Join("\n", messages.Select(message => message.Text));
        using var httpClient = new HttpClient();
        
        var requestBody = new
        {
            model = _model,
            prompt = prompt,
            stream = false
        };
        
        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, null, "application/json");
        
        var response = await httpClient.PostAsync($"{_endpoint}/api/generate", content, cancellationToken);
        response.EnsureSuccessStatusCode();
        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        
        using var doc = JsonDocument.Parse(responseJson);
        var responseText = doc.RootElement.GetProperty("response").GetString() ?? string.Empty;
        
        return new ChatResponse(new ChatMessage(ChatRole.Assistant, responseText));
    }
    
    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var response = await GetResponseAsync(messages, options, cancellationToken);
        yield return new ChatResponseUpdate(ChatRole.Assistant, response.Text);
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