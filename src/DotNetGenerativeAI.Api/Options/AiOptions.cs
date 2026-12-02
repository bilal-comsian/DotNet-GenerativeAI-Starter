namespace DotNetGenerativeAI.Api.Options;

public sealed class AiOptions
{
    public const string SectionName = "Ai";
    public string Endpoint { get; init; } = "https://api.openai.com/v1";
    public string Model { get; init; } = "gpt-4.1-mini";
    public string ApiKey { get; init; } = string.Empty;
}
