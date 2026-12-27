using DotNetGenerativeAI.Api.Models;
namespace DotNetGenerativeAI.Api.Services;
public sealed record RetrievedChunk(Guid DocumentId,string Title,string? Source,int ChunkIndex,string Content,double Similarity);
public interface IKnowledgeStore
{
 Task InitializeAsync(CancellationToken ct);
 Task SaveDocumentAsync(Guid id,string title,string? source,IReadOnlyList<(string Content,float[] Embedding)> chunks,CancellationToken ct);
 Task<IReadOnlyList<RetrievedChunk>> SearchAsync(float[] embedding,int topK,CancellationToken ct);
}
public interface IKnowledgeService
{
 Task<IngestDocumentResponse> IngestAsync(string title,string content,string? source,CancellationToken ct);
 Task<KnowledgeResponse> QueryAsync(string question,int? topK,CancellationToken ct);
}