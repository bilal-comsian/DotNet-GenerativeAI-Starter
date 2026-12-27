namespace DotNetGenerativeAI.Api.Options;
public sealed class AiOptions
{
 public const string SectionName = "Ai";
 public string Endpoint { get; init; } = "http://localhost:11434";
 public string Model { get; init; } = "qwen3-coder:30b";
 public string EmbeddingModel { get; init; } = "qwen3-embedding:0.6b";
 public int RequestTimeoutSeconds { get; init; } = 180;
 public int ChunkSize { get; init; } = 1200;
 public int ChunkOverlap { get; init; } = 200;
 public int RetrievalCount { get; init; } = 5;
}