using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

// Level 1: talk to an LLM from C#, with streaming and conversation history.

var endpoint = Environment.GetEnvironmentVariable("AI_ENDPOINT") ?? "http://localhost:11434/v1";
var apiKey = Environment.GetEnvironmentVariable("AI_API_KEY") ?? "ollama";
var model = Environment.GetEnvironmentVariable("AI_CHAT_MODEL") ?? "llama3.2";

IChatClient client = new OpenAIClient(
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
    .GetChatClient(model)
    .AsIChatClient();

// The system prompt sets behaviour. History is just a list you keep and resend each turn.
var history = new List<ChatMessage>
{
    new(ChatRole.System, "You are a concise mentor who explains .NET concepts with short examples.")
};

Console.WriteLine("Level 1 - Hello LLM. Type a question (empty line to quit).\n");

while (true)
{
    Console.Write("you> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) break;

    history.Add(new ChatMessage(ChatRole.User, input));

    Console.Write("ai > ");
    var reply = new System.Text.StringBuilder();
    await foreach (var update in client.GetStreamingResponseAsync(history))
    {
        Console.Write(update.Text);
        reply.Append(update.Text);
    }
    Console.WriteLine("\n");

    history.Add(new ChatMessage(ChatRole.Assistant, reply.ToString()));
}
