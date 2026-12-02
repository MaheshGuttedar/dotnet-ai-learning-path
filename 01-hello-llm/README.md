# Level 1 - Hello LLM

Console chat with streaming and conversation memory using `IChatClient`.

## Concepts
- `IChatClient` is the provider-neutral interface. Swap Ollama / OpenAI / Azure OpenAI without changing app code.
- An LLM is **stateless**: "memory" is you resending the message list every turn.
- Streaming (`GetStreamingResponseAsync`) improves perceived latency.

## Run
```bash
dotnet run
```

## Exercises
1. Change the system prompt to a different persona and compare answers.
2. Pass `new ChatOptions { Temperature = 0 }` as the second argument and note how output stabilises.
3. Trim history to the last N messages to control cost and context length.
4. Print token usage from the final streaming update (`update.Contents` of type `UsageContent`).
