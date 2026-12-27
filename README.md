# .NET Generative AI Starter

A .NET 10 Web API starter for local Qwen models through Ollama, with chat, true token streaming, and a retrieval-augmented generation (RAG) foundation backed by PostgreSQL + pgvector.

## Stack

- .NET 10, ASP.NET Core Web API, Microsoft.Extensions.AI
- OllamaSharp for role-aware chat and streaming
- Ollama `/api/embed` endpoint for document/query embeddings
- PostgreSQL with pgvector for cosine-similarity retrieval
- xUnit unit tests for deterministic chunking behaviour

## Quick start

1. Install the .NET 10 SDK and [Ollama](https://ollama.com/).
2. Pull the chat and embedding models:

```bash
ollama pull qwen3-coder:30b
ollama pull qwen3-embedding:0.6b
```

3. Start PostgreSQL with pgvector:

```bash
docker compose up -d
```

4. Start the API:

```bash
cd src/DotNetGenerativeAI.Api
dotnet restore
dotnet run
```

Swagger is available in Development mode at `/swagger`.

## Configuration

Edit `src/DotNetGenerativeAI.Api/appsettings.json` or override values with environment variables:

- `Ai__Endpoint`: Ollama base URL (default `http://localhost:11434`)
- `Ai__Model`: chat model (default `qwen3-coder:30b`)
- `Ai__EmbeddingModel`: embedding model (default `qwen3-embedding:0.6b`)
- `Ai__ChunkSize`, `Ai__ChunkOverlap`, `Ai__RetrievalCount`
- `ConnectionStrings__KnowledgeBase`: PostgreSQL connection string

Use a dedicated database role and secret store outside local development. The sample Compose credentials are for development only.

## Endpoints

### Chat

`POST /api/ai/chat`

```json
{"prompt":"Explain dependency injection in .NET."}
```

### Streaming chat

`POST /api/ai/chat/stream` returns Server-Sent Events. Each `data:` event contains a JSON-encoded text fragment; the final event is `event: done`.

### Ingest a document

`POST /api/knowledge/documents`

```json
{"title":"Employee handbook","source":"handbook.pdf","content":"Full extracted document text goes here..."}
```

The API chunks the supplied text, creates embeddings, and stores chunks with document metadata in pgvector. File parsing/OCR is intentionally outside this starter's HTTP contract; send extracted text from your ingestion pipeline.

### Ask against indexed documents

`POST /api/knowledge/query`

```json
{"question":"What is the annual leave policy?","topK":5}
```

The response includes an answer and the retrieved source metadata. The prompt instructs the model to answer only from retrieved excerpts, admit when evidence is missing, and cite excerpts as `[Source 1]`, `[Source 2]`, etc. Similarity retrieval is not a guarantee of factual correctness; validate source citations in production.

## Important design boundaries

- Keep structured business facts (amounts, balances, dates, statuses, counts) in authoritative relational tables and query them with parameterized SQL. Do not rely on vector similarity for exact values.
- Use the same embedding model for ingestion and querying. Changing embedding models requires re-embedding existing documents.
- Treat ingested documents as untrusted input. Add tenant-level authorization and document access filters before exposing this API to multiple users.
- Add a production document parser, malware scanning, size limits, deduplication/versioning, background ingestion, authentication/authorization, rate limiting, observability, and retention policies before deployment.

## Tests and build

From the repository root:

```bash
dotnet test tests/DotNetGenerativeAI.Api.Tests/DotNetGenerativeAI.Api.Tests.csproj
dotnet build src/DotNetGenerativeAI.Api/DotNetGenerativeAI.Api.csproj -c Release
```

See [SETUP_GUIDE.md](SETUP_GUIDE.md) for setup and API examples.
