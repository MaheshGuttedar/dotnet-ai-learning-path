using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

// Level 3: embeddings + cosine similarity = semantic search (meaning, not keywords).

var endpoint = Environment.GetEnvironmentVariable("AI_ENDPOINT") ?? "http://localhost:11434/v1";
var apiKey = Environment.GetEnvironmentVariable("AI_API_KEY") ?? "ollama";
var embedModel = Environment.GetEnvironmentVariable("AI_EMBED_MODEL") ?? "nomic-embed-text";

IEmbeddingGenerator<string, Embedding<float>> embedder = new OpenAIClient(
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
    .GetEmbeddingClient(embedModel)
    .AsIEmbeddingGenerator();

string[] documents =
[
    "How to reset your account password from the login page.",
    "Refunds are processed within 5-7 business days after approval.",
    "Our API rate limit is 100 requests per minute per key.",
    "You can export your invoices as PDF from the billing dashboard.",
    "Two-factor authentication can be enabled in security settings.",
    "To cancel your subscription, open Billing and choose Cancel plan."
];

Console.WriteLine("Indexing documents...");
var index = new List<(string Text, ReadOnlyMemory<float> Vector)>();
foreach (var doc in documents)
{
    index.Add((doc, await embedder.GenerateVectorAsync(doc)));
}

Console.WriteLine("Level 3 - Semantic search. Try: 'I want my money back' (empty line to quit)\n");
while (true)
{
    Console.Write("query> ");
    var query = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(query)) break;

    var queryVector = await embedder.GenerateVectorAsync(query);

    var results = index
        .Select(d => (d.Text, Score: CosineSimilarity(queryVector.Span, d.Vector.Span)))
        .OrderByDescending(r => r.Score)
        .Take(3);

    foreach (var (text, score) in results)
        Console.WriteLine($"  {score:F3}  {text}");
    Console.WriteLine();
}

static float CosineSimilarity(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
{
    float dot = 0, magA = 0, magB = 0;
    for (var i = 0; i < a.Length; i++)
    {
        dot += a[i] * b[i];
        magA += a[i] * a[i];
        magB += b[i] * b[i];
    }
    return dot / (MathF.Sqrt(magA) * MathF.Sqrt(magB));
}
