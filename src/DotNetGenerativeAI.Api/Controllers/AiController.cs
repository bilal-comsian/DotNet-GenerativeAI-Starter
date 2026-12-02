using DotNetGenerativeAI.Api.Models;
using DotNetGenerativeAI.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNetGenerativeAI.Api.Controllers;

[ApiController]
[Route("api/ai")]
public sealed class AiController(IAiService aiService) : ControllerBase
{
    [HttpPost("chat")]
    [ProducesResponseType<ChatResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ChatResponse>> Chat(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        var answer = await aiService.AskAsync(request.Prompt, cancellationToken);
        return Ok(new ChatResponse(answer));
    }
}
