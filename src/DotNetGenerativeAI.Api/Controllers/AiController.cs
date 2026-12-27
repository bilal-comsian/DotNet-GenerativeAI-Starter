using System.Text.Json;
using DotNetGenerativeAI.Api.Models;
using DotNetGenerativeAI.Api.Services;
using Microsoft.AspNetCore.Mvc;
namespace DotNetGenerativeAI.Api.Controllers;
[ApiController][Route("api/ai")]
public sealed class AiController(IAiService service):ControllerBase
{
 [HttpPost("chat")]
 public async Task<ActionResult<ChatResponse>> Chat(ChatRequest request,CancellationToken ct)=>Ok(new ChatResponse(await service.AskAsync(request.Prompt,ct)));
 [HttpPost("chat/stream")][Produces("text/event-stream")]
 public async Task Stream(ChatRequest request,CancellationToken ct)
 {
  Response.ContentType="text/event-stream";
  await foreach(var update in service.StreamAsync(request.Prompt,ct))
  {
   if(string.IsNullOrEmpty(update.Text))continue;
   await Response.WriteAsync($"data: {JsonSerializer.Serialize(update.Text)}\n\n",ct);
   await Response.Body.FlushAsync(ct);
  }
  await Response.WriteAsync("event: done\ndata: {}\n\n",ct);
 }
}