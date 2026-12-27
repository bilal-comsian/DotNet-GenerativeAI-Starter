using System.ComponentModel.DataAnnotations;
namespace DotNetGenerativeAI.Api.Models;
public sealed class ChatRequest{[Required,MinLength(1),MaxLength(8000)]public string Prompt{get;init;}=string.Empty;}
public sealed record ChatResponse(string Answer);