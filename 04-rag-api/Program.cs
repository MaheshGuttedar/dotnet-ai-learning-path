using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

// Level 4: minimal Retrieval-Augmented Generation (RAG) API.
//   POST /ingest  { "source": "faq.md", "text": "..." }   -> chunk + embed + store
//   POST /ask     { "question": "..." }                   -> retrieve top chunks + grounded answer

var builder = WebApplication.CreateBuilder(args);

var endpoint = Environment.GetEnvironmentVariable("AI_ENDPOINT") ?? "http://localhost:11434/v1";
var apiKey = Environment.GetEnvironmentVariable("AI_API_KEY") ?? "ollama";
var chatModel = Environment.GetEnvironmentVariable("AI_CHAT_MODEL") ?? "llama3.2";
var embedModel = Environment.GetEnvironmentVariable("AI_EMBED_MODEL") ?? "nomic-embed-text";

var openAi = new OpenAIClient(
    new ApiKeyCredential(apiKey),
    new OpenAIClientOptions { Endpoint = new Uri(endpoint) });

builder.Services.AddSingleton<IChatClient>(openAi.GetChatClient(chatModel).AsIChatClient());
builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(
    openAi.GetEmbeddingClient(embedModel).AsIEmbeddingGenerator());
builder.Services.AddSingleton<VectorStore>();

var app = builder.Build();

app.MapPost("/ingest", async (IngestRequest req, VectorStore store,
    IEmbeddingGenerator<string, Embedding<float>> embedder) =>
{
    var chunks = Chunker.Split(req.Text, maxChars: 800, overlap: 100).ToList();
    foreach (var chunk in chunks)
    {
        var vector = await embedder.GenerateVectorAsync(chunk);
        store.Add(new Chunk(req.Source, chunk, vector));
    }
    return Results.Ok(new { req.Source, chunks = chunks.Count, total = store.Count });
});

app.MapPost("/ask", async (AskRequest req, VectorStore store, IChatClient chat,
    IEmbeddingGenerator<string, Embedding<float>> embedder) =>
{
    var queryVector = await embedder.GenerateVectorAsync(req.Question);
    var top = store.Search(queryVector, k: 4);
    if (top.Count == 0)
        return Results.Ok(new { answer = "No documents ingested yet.", sources = Array.Empty<string>() });

    var context = string.Join("\n\n", top.Select((c, i) => $"[{i + 1}] ({c.Source}) {c.Text}"));
    var messages = new List<ChatMessage>
    {
        new(ChatRole.System,
            "Answer ONLY using the numbered context. Cite sources like [1]. " +
            "If the answer is not in the context, say you do not know."),
        new(ChatRole.User, $"Context:\n{context}\n\nQuestion: {req.Question}")
    };

    var response = await chat.GetResponseAsync(messages, new ChatOptions { Temperature = 0 });
    return Results.Ok(new { answer = response.Text, sources = top.Select(c => c.Source).Distinct() });
});

app.Run();

record IngestRequest(string Source, string Text);
record AskRequest(string Question);
record Chunk(string Source, string Text, ReadOnlyMemory<float> Vector);

static class Chunker
{
    public static IEnumerable<string> Split(string text, int maxChars, int overlap)
    {
        for (var start = 0; start < text.Length; start += maxChars - overlap)
        {
            var length = Math.Min(maxChars, text.Length - start);
            yield return text.Substring(start, length);
            if (start + length >= text.Length) yield break;
        }
    }
}

// In-memory store. Level 4 exercise: replace with pgvector or Qdrant.
class VectorStore
{
    private readonly List<Chunk> _chunks = new();
    private readonly object _lock = new();

    public int Count { get { lock (_lock) return _chunks.Count; } }

    public void Add(Chunk chunk) { lock (_lock) _chunks.Add(chunk); }

    public List<Chunk> Search(ReadOnlyMemory<float> query, int k)
    {
        lock (_lock)
        {
            return _chunks
                .OrderByDescending(c => Cosine(query.Span, c.Vector.Span))
                .Take(k)
                .ToList();
        }
    }

    private static float Cosine(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        float dot = 0, ma = 0, mb = 0;
        for (var i = 0; i < a.Length; i++) { dot += a[i] * b[i]; ma += a[i] * a[i]; mb += b[i] * b[i]; }
        return dot / (MathF.Sqrt(ma) * MathF.Sqrt(mb));
    }
}
