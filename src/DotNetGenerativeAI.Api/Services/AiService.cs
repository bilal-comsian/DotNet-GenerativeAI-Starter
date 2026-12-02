using Microsoft.Extensions.AI;

namespace DotNetGenerativeAI.Api.Services;

public sealed class AiService(IChatClient chatClient) : IAiService
{
    public async Task<string> AskAsync(string prompt, CancellationToken cancellationToken)
    {
        try
        {
            var response = await chatClient.GetResponseAsync(
                prompt,
                cancellationToken: cancellationToken);
            
            return response.Text ?? string.Empty;
        }
        catch (Exception ex)
        {
            // Log or handle the error appropriately
            return $"Error processing request: {ex.Message}";
        }
    }
}
