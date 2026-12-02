namespace DotNetGenerativeAI.Api.Services;

public interface IAiService
{
    Task<string> AskAsync(string prompt, CancellationToken cancellationToken);
}
