# Setup guide

## Prerequisites

- .NET 10 SDK
- Ollama
- Docker Desktop or PostgreSQL with the pgvector extension

## Local setup

Pull both models:

```bash
ollama pull qwen3-coder:30b
ollama pull qwen3-embedding:0.6b
```

Start PostgreSQL:

```bash
docker compose up -d
```

The default API connection string targets the Compose database. Override `ConnectionStrings__KnowledgeBase` for a separately managed PostgreSQL instance.

Run the API:

```bash
cd src/DotNetGenerativeAI.Api
dotnet restore
dotnet run
```

At startup, the application enables the pgvector extension and creates the `knowledge_chunks` table if it does not exist. The database user therefore needs permission to install the extension on first run, or an administrator should provision it beforehand.

## API examples

Chat:

```bash
curl -X POST http://localhost:5000/api/ai/chat -H "Content-Type: application/json" -d '{"prompt":"What is RAG?"}'
```

Ingest extracted text:

```bash
curl -X POST http://localhost:5000/api/knowledge/documents -H "Content-Type: application/json" -d '{"title":"Policy handbook","source":"policy-handbook","content":"Paste extracted text here."}'
```

Ask a grounded question:

```bash
curl -X POST http://localhost:5000/api/knowledge/query -H "Content-Type: application/json" -d '{"question":"What does the policy say about leave?","topK":5}'
```

## Configuration

Use environment variables for deployment:

- `Ai__Endpoint`
- `Ai__Model`
- `Ai__EmbeddingModel`
- `ConnectionStrings__KnowledgeBase`

Never commit real credentials. The values in appsettings and Compose are local-development defaults.

## Operational notes

- Chat and embedding model names must exist in the Ollama installation.
- Ingestion and query embeddings must use the same model and vector dimensions.
- Large document parsing, OCR, retries, and batch ingestion belong in a background worker for production.
- Secure endpoints with authentication and enforce per-user/per-tenant document filters before production use.
- For exact numeric or transactional questions, query the source-of-truth database using parameterized SQL instead of semantic retrieval.
