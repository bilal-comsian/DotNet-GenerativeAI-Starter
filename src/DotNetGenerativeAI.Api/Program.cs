using DotNetGenerativeAI.Api.Options;
using DotNetGenerativeAI.Api.Services;
using Microsoft.Extensions.AI;
using Npgsql;
using OllamaSharp;
using Pgvector;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();builder.Services.AddEndpointsApiExplorer();builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
var ai=builder.Configuration.GetSection(AiOptions.SectionName).Get<AiOptions>()??new();
builder.Services.AddSingleton(ai);
builder.Services.AddOptions<AiOptions>().Bind(builder.Configuration.GetSection(AiOptions.SectionName))
 .Validate(o=>Uri.TryCreate(o.Endpoint,UriKind.Absolute,out _),"Ai:Endpoint must be an absolute URL.")
 .Validate(o=>!string.IsNullOrWhiteSpace(o.Model),"Ai:Model is required.")
 .Validate(o=>!string.IsNullOrWhiteSpace(o.EmbeddingModel),"Ai:EmbeddingModel is required.")
 .Validate(o=>o.ChunkSize>=100&&o.ChunkOverlap>=0&&o.ChunkOverlap<o.ChunkSize,"Chunk settings are invalid.")
 .ValidateOnStart();
builder.Services.AddSingleton<IChatClient>(_=>new OllamaApiClient(new Uri(ai.Endpoint),ai.Model));
builder.Services.AddHttpClient<IEmbeddingService,OllamaEmbeddingService>(c=>{c.BaseAddress=new Uri(ai.Endpoint.TrimEnd('/')+"/");c.Timeout=TimeSpan.FromSeconds(ai.RequestTimeoutSeconds);});
var cs=builder.Configuration.GetConnectionString("KnowledgeBase")??throw new InvalidOperationException("ConnectionStrings:KnowledgeBase is required.");
var dsb=new NpgsqlDataSourceBuilder(cs);dsb.UseVector();builder.Services.AddSingleton(dsb.Build());
builder.Services.AddSingleton<DocumentChunker>();builder.Services.AddScoped<IAiService,AiService>();builder.Services.AddScoped<IKnowledgeStore,PostgresKnowledgeStore>();builder.Services.AddScoped<IKnowledgeService,KnowledgeService>();
var app=builder.Build();app.UseExceptionHandler();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.UseHttpsRedirection();app.MapControllers();
await using(var scope=app.Services.CreateAsyncScope())await scope.ServiceProvider.GetRequiredService<IKnowledgeStore>().InitializeAsync(CancellationToken.None);
app.Run();
public partial class Program { }