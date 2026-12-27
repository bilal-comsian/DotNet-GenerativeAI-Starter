using System.Net.Http.Json;
using System.Text.Json.Serialization;
using DotNetGenerativeAI.Api.Options;
namespace DotNetGenerativeAI.Api.Services;
public interface IEmbeddingService{Task<float[]> GenerateAsync(string text,CancellationToken cancellationToken);}
public sealed class OllamaEmbeddingService(HttpClient client,AiOptions options):IEmbeddingService
{
 public async Task<float[]> GenerateAsync(string text,CancellationToken ct)
 {
  using var response=await client.PostAsJsonAsync("api/embed",new{model=options.EmbeddingModel,input=text},ct);
  response.EnsureSuccessStatusCode();
  var payload=await response.Content.ReadFromJsonAsync<EmbeddingResponse>(cancellationToken:ct);
  var vector=payload?.Embeddings?.FirstOrDefault();
  if(vector is null||vector.Length==0)throw new InvalidOperationException("Ollama returned an empty embedding. Verify Ai:EmbeddingModel.");
  return vector;
 }
 private sealed record EmbeddingResponse([property:JsonPropertyName("embeddings")]float[][]? Embeddings);
}