namespace DotNetGenerativeAI.Api.Services;
public sealed class DocumentChunker
{
 public IReadOnlyList<string> Split(string content,int chunkSize,int overlap)
 {
  if(string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Document content is required.",nameof(content));
  if(chunkSize<100) throw new ArgumentOutOfRangeException(nameof(chunkSize));
  if(overlap<0||overlap>=chunkSize) throw new ArgumentOutOfRangeException(nameof(overlap));
  var normalized=string.Join(' ',content.Split((char[]?)null,StringSplitOptions.RemoveEmptyEntries));
  var chunks=new List<string>(); var start=0;
  while(start<normalized.Length)
  {
   var end=Math.Min(start+chunkSize,normalized.Length);
   if(end<normalized.Length){var boundary=normalized.LastIndexOf(' ',end-1,end-start);if(boundary>start+chunkSize/2)end=boundary;}
   var chunk=normalized[start..end].Trim();if(chunk.Length>0)chunks.Add(chunk);
   if(end==normalized.Length)break;
   start=Math.Max(end-overlap,start+1);
  }
  return chunks;
 }
}