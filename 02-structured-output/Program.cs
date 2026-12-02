using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

// Level 2: ask the model for a typed C# object instead of free text.

var endpoint = Environment.GetEnvironmentVariable("AI_ENDPOINT") ?? "http://localhost:11434/v1";
var apiKey = Environment.GetEnvironmentVariable("AI_API_KEY") ?? "ollama";
var model = Environment.GetEnvironmentVariable("AI_CHAT_MODEL") ?? "llama3.2";

IChatClient client = new OpenAIClient(
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
    .GetChatClient(model)
    .AsIChatClient();

var ticket = """
    Hi, I was charged twice for my subscription this month and nobody replied to my last two emails.
    This is really frustrating, I need a refund today or I will cancel. - Priya (priya@example.com)
    """;

// The generic overload adds a JSON schema for TicketAnalysis and deserialises the reply.
var response = await client.GetResponseAsync<TicketAnalysis>(
    $"Analyse this support ticket and fill the fields.\n\n{ticket}");

if (response.TryGetResult(out var analysis))
{
    Console.WriteLine($"Customer : {analysis.CustomerName} <{analysis.Email}>");
    Console.WriteLine($"Category : {analysis.Category}");
    Console.WriteLine($"Sentiment: {analysis.Sentiment}");
    Console.WriteLine($"Urgent   : {analysis.IsUrgent}");
    Console.WriteLine($"Summary  : {analysis.Summary}");
}
else
{
    Console.WriteLine("Model did not return valid JSON for the schema. Raw text:");
    Console.WriteLine(response.Text);
}

public enum TicketCategory { Billing, Technical, Account, Other }
public enum Sentiment { Positive, Neutral, Negative }

public record TicketAnalysis(
    string CustomerName,
    string Email,
    TicketCategory Category,
    Sentiment Sentiment,
    bool IsUrgent,
    string Summary);
