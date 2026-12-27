using System.ComponentModel.DataAnnotations;
namespace DotNetGenerativeAI.Api.Models;
public sealed class IngestDocumentRequest
{
 [Required,MinLength(1),MaxLength(300)]public string Title{get;init;}=string.Empty;
 [Required,MinLength(1),MaxLength(200000)]public string Content{get;init;}=string.Empty;
 [MaxLength(1000)]public string? Source{get;init;}
}
public sealed class KnowledgeQueryRequest
{
 [Required,MinLength(1),MaxLength(4000)]public string Question{get;init;}=string.Empty;
 [Range(1,20)]public int? TopK{get;init;}
}
public sealed record IngestDocumentResponse(Guid DocumentId,int ChunksCreated);
public sealed record KnowledgeSource(Guid DocumentId,string Title,string? Source,int ChunkIndex,double Similarity);
public sealed record KnowledgeResponse(string Answer,IReadOnlyList<KnowledgeSource> Sources);
