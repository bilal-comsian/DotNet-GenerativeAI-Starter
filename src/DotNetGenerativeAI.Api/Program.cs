using DotNetGenerativeAI.Api.Options;
using DotNetGenerativeAI.Api.Services;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var ai = builder.Configuration.GetSection(AiOptions.SectionName).Get<AiOptions>() ?? new();
if (!Uri.TryCreate(ai.Endpoint, UriKind.Absolute, out var endpoint))
    throw new InvalidOperationException("Configure a valid Ai:Endpoint.");
if (string.IsNullOrWhiteSpace(ai.Model))
    throw new InvalidOperationException("Configure Ai:Model.");

builder.Services.AddSingleton(ai);
builder.Services.AddSingleton<IChatClient>(provider =>
{
    // Use our custom Ollama client
    return new OllamaChatClient(ai.Endpoint, ai.Model);
});
builder.Services.AddScoped<IAiService, AiService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
