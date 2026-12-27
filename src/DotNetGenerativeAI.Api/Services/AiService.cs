using Microsoft.Extensions.AI;
namespace DotNetGenerativeAI.Api.Services;
public interface IAiService{Task<string> AskAsync(string prompt,CancellationToken ct);IAsyncEnumerable<ChatResponseUpdate> StreamAsync(string prompt,CancellationToken ct);}
public sealed class AiService(IChatClient client,ILogger<AiService> logger):IAiService
{
 public async Task<string> AskAsync(string prompt,CancellationToken ct)
 {
  try{return (await client.GetResponseAsync([new ChatMessage(ChatRole.User,prompt)],cancellationToken:ct)).Text??string.Empty;}
  catch(OperationCanceledException)when(ct.IsCancellationRequested){throw;}
  catch(Exception ex){logger.LogError(ex,"Chat completion failed.");throw;}
 }
 public async IAsyncEnumerable<ChatResponseUpdate> StreamAsync(string prompt,[System.Runtime.CompilerServices.EnumeratorCancellation]CancellationToken ct)
 {
  await foreach(var update in client.GetStreamingResponseAsync([new ChatMessage(ChatRole.User,prompt)],cancellationToken:ct))yield return update;
 }
}