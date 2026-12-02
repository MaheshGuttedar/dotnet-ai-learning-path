using System.ClientModel;
using System.ComponentModel;
using Microsoft.Extensions.AI;
using OpenAI;

// Level 5: tool (function) calling. The model decides WHEN to call your C# methods;
// the UseFunctionInvocation middleware runs them and feeds results back automatically.

var endpoint = Environment.GetEnvironmentVariable("AI_ENDPOINT") ?? "http://localhost:11434/v1";
var apiKey = Environment.GetEnvironmentVariable("AI_API_KEY") ?? "ollama";
var model = Environment.GetEnvironmentVariable("AI_CHAT_MODEL") ?? "llama3.2";

IChatClient client = new OpenAIClient(
        new ApiKeyCredential(apiKey),
        new OpenAIClientOptions { Endpoint = new Uri(endpoint) })
    .GetChatClient(model)
    .AsIChatClient()
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();

var options = new ChatOptions
{
    Tools =
    [
        AIFunctionFactory.Create(OrderTools.GetOrderStatus),
        AIFunctionFactory.Create(OrderTools.RequestRefund)
    ]
};

var history = new List<ChatMessage>
{
    new(ChatRole.System,
        "You are a support agent. Use the tools to look up orders and request refunds. " +
        "Never invent order data. Ask for the order id if missing.")
};

Console.WriteLine("Level 5 - Tool calling agent. Try: 'Where is order 1002 and can I get a refund?' (empty line to quit)\n");

while (true)
{
    Console.Write("you> ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) break;

    history.Add(new ChatMessage(ChatRole.User, input));
    var response = await client.GetResponseAsync(history, options);
    Console.WriteLine($"ai > {response.Text}\n");

    history.AddMessages(response); // keeps tool calls + results in history
}

static class OrderTools
{
    private static readonly Dictionary<int, (string Status, decimal Total)> Orders = new()
    {
        [1001] = ("Delivered", 49.99m),
        [1002] = ("Shipped", 129.00m),
        [1003] = ("Processing", 15.50m)
    };

    [Description("Gets the current status and total of an order by its numeric id.")]
    public static string GetOrderStatus([Description("The numeric order id")] int orderId)
        => Orders.TryGetValue(orderId, out var o)
            ? $"Order {orderId}: {o.Status}, total {o.Total:C}"
            : $"Order {orderId} not found.";

    [Description("Requests a refund for a delivered order. Only delivered orders are refundable.")]
    public static string RequestRefund([Description("The numeric order id")] int orderId)
    {
        if (!Orders.TryGetValue(orderId, out var o)) return $"Order {orderId} not found.";
        return o.Status == "Delivered"
            ? $"Refund of {o.Total:C} requested for order {orderId}."
            : $"Order {orderId} is {o.Status}; refunds are only possible after delivery.";
    }
}
