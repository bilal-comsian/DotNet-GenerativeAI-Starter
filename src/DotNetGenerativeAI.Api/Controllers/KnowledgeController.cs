using DotNetGenerativeAI.Api.Models;
using DotNetGenerativeAI.Api.Services;
using Microsoft.AspNetCore.Mvc;
namespace DotNetGenerativeAI.Api.Controllers;
[ApiController][Route("api/knowledge")]
public sealed class KnowledgeController(IKnowledgeService service):ControllerBase
{
 [HttpPost("documents")]
 public async Task<ActionResult<IngestDocumentResponse>> Ingest(IngestDocumentRequest request,CancellationToken ct)
 {
  var result=await service.IngestAsync(request.Title,request.Content,request.Source,ct);
  return StatusCode(StatusCodes.Status201Created,result);
 }
 [HttpPost("query")]
 public async Task<ActionResult<KnowledgeResponse>> Query(KnowledgeQueryRequest request,CancellationToken ct)
  =>Ok(await service.QueryAsync(request.Question,request.TopK,ct));
}