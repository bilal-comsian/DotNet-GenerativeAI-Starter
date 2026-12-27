using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
namespace DotNetGenerativeAI.Api.Services;
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger,IProblemDetailsService writer):IExceptionHandler
{
 public async ValueTask<bool> TryHandleAsync(HttpContext context,Exception exception,CancellationToken ct)
 {
  if(exception is OperationCanceledException && context.RequestAborted.IsCancellationRequested)return false;
  var unavailable=exception is HttpRequestException or TaskCanceledException;
  var status=unavailable?503:500;
  logger.LogError(exception,"Request failed. TraceId: {TraceId}",context.TraceIdentifier);
  context.Response.StatusCode=status;
  var details=new ProblemDetails{Status=status,Title=unavailable?"AI or database dependency unavailable":"An unexpected error occurred",Detail=context.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment()?exception.Message:"The request could not be completed. Check server logs using the trace ID."};
  details.Extensions["traceId"]=context.TraceIdentifier;
  return await writer.TryWriteAsync(new ProblemDetailsContext{HttpContext=context,ProblemDetails=details});
 }
}