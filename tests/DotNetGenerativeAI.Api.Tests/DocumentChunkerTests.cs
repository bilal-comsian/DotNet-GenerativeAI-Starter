using Xunit;
using DotNetGenerativeAI.Api.Services;
namespace DotNetGenerativeAI.Api.Tests;
public sealed class DocumentChunkerTests
{
 private readonly DocumentChunker chunker=new();
 [Fact]public void Split_ReturnsOneChunk_WhenTextFits(){var r=chunker.Split("Small document.",100,10);Assert.Single(r);Assert.Equal("Small document.",r[0]);}
 [Fact]public void Split_CreatesOverlappingChunks_ForLongText(){var text=string.Join(' ',Enumerable.Repeat("word",100));var r=chunker.Split(text,120,20);Assert.True(r.Count>1);Assert.Contains(r[0].Split(' ').Last(),r[1]);}
 [Theory][InlineData("",100,10)][InlineData("content",50,10)][InlineData("content",100,100)]
 public void Split_RejectsInvalidInput(string text,int size,int overlap)=>Assert.ThrowsAny<ArgumentException>(()=>chunker.Split(text,size,overlap));
}