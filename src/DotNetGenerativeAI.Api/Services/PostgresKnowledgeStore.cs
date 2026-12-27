using Npgsql;
using Pgvector;
namespace DotNetGenerativeAI.Api.Services;
public sealed class PostgresKnowledgeStore(NpgsqlDataSource dataSource):IKnowledgeStore
{
 public async Task InitializeAsync(CancellationToken ct)
 {
  await using(var setup=await dataSource.OpenConnectionAsync(ct))
  await using(var ext=new NpgsqlCommand("CREATE EXTENSION IF NOT EXISTS vector;",setup))
   await ext.ExecuteNonQueryAsync(ct);
  await dataSource.ReloadTypesAsync(ct);
  await using var conn=await dataSource.OpenConnectionAsync(ct);
  const string sql="""
  CREATE TABLE IF NOT EXISTS knowledge_chunks(
   id bigserial PRIMARY KEY,document_id uuid NOT NULL,title varchar(300) NOT NULL,
   source varchar(1000),chunk_index integer NOT NULL,content text NOT NULL,
   embedding vector NOT NULL,created_at timestamptz NOT NULL DEFAULT now(),
   UNIQUE(document_id,chunk_index));
  CREATE INDEX IF NOT EXISTS ix_knowledge_chunks_document_id ON knowledge_chunks(document_id);
  CREATE INDEX IF NOT EXISTS ix_knowledge_chunks_embedding ON knowledge_chunks USING hnsw (embedding vector_cosine_ops);
  """;
  await using var cmd=new NpgsqlCommand(sql,conn);await cmd.ExecuteNonQueryAsync(ct);
 }
 public async Task SaveDocumentAsync(Guid id,string title,string? source,IReadOnlyList<(string Content,float[] Embedding)> chunks,CancellationToken ct)
 {
  await using var conn=await dataSource.OpenConnectionAsync(ct);await using var tx=await conn.BeginTransactionAsync(ct);
  const string sql="""
  INSERT INTO knowledge_chunks(document_id,title,source,chunk_index,content,embedding)
  VALUES(@id,@title,@source,@index,@content,@embedding)
  ON CONFLICT(document_id,chunk_index) DO UPDATE SET title=EXCLUDED.title,source=EXCLUDED.source,content=EXCLUDED.content,embedding=EXCLUDED.embedding;
  """;
  for(var i=0;i<chunks.Count;i++)
  {
   await using var cmd=new NpgsqlCommand(sql,conn,tx);
   cmd.Parameters.AddWithValue("id",id);cmd.Parameters.AddWithValue("title",title);
   cmd.Parameters.AddWithValue("source",(object?)source??DBNull.Value);cmd.Parameters.AddWithValue("index",i);
   cmd.Parameters.AddWithValue("content",chunks[i].Content);cmd.Parameters.AddWithValue("embedding",new Vector(chunks[i].Embedding));
   await cmd.ExecuteNonQueryAsync(ct);
  }
  await tx.CommitAsync(ct);
 }
 public async Task<IReadOnlyList<RetrievedChunk>> SearchAsync(float[] embedding,int topK,CancellationToken ct)
 {
  const string sql="""
  SELECT document_id,title,source,chunk_index,content,1-(embedding <=> @embedding) AS similarity
  FROM knowledge_chunks ORDER BY embedding <=> @embedding LIMIT @topK;
  """;
  var results=new List<RetrievedChunk>();await using var conn=await dataSource.OpenConnectionAsync(ct);
  await using var cmd=new NpgsqlCommand(sql,conn);
  cmd.Parameters.AddWithValue("embedding",new Vector(embedding));cmd.Parameters.AddWithValue("topK",topK);
  await using var reader=await cmd.ExecuteReaderAsync(ct);
  while(await reader.ReadAsync(ct))results.Add(new RetrievedChunk(reader.GetGuid(0),reader.GetString(1),reader.IsDBNull(2)?null:reader.GetString(2),reader.GetInt32(3),reader.GetString(4),reader.GetDouble(5)));
  return results;
 }
}