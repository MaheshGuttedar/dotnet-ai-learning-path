# .NET AI Learning Path

A hands-on path from **"call an LLM from C#"** to **production-grade AI features**, using the official
[`Microsoft.Extensions.AI`](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai) abstractions
so every level works with OpenAI, Azure OpenAI, or a **free local model via Ollama**.

> Status: learning repo, built level by level. Each level is a small, runnable console app / minimal API.

## Levels

| Level | Folder | You learn | Key APIs |
|---|---|---|---|
| 1 | [`01-hello-llm`](01-hello-llm) | Chat completion, system prompts, streaming, conversation history | `IChatClient`, `GetStreamingResponseAsync` |
| 2 | [`02-structured-output`](02-structured-output) | Get typed C# objects back instead of free text | `GetResponseAsync<T>` |
| 3 | [`03-embeddings-search`](03-embeddings-search) | Embeddings, cosine similarity, semantic search | `IEmbeddingGenerator` |
| 4 | [`04-rag-api`](04-rag-api) | Retrieval-Augmented Generation behind an ASP.NET Core minimal API | chunking, retrieval, grounded prompts |
| 5 | [`05-tool-calling-agent`](05-tool-calling-agent) | Let the model call your C# methods (function calling) | `AIFunctionFactory`, `UseFunctionInvocation` |
| 6 | [`06-advanced-roadmap`](06-advanced-roadmap) | Evals, guardrails, observability, MCP, multi-agent, deployment | checklist + reading list |

## Setup (once)

1. Install the [.NET 9 SDK](https://dotnet.microsoft.com/download).
2. Pick **one** provider and set environment variables (every level reads the same ones):

**Option A - free, local (Ollama)**
```bash
ollama pull llama3.2
ollama pull nomic-embed-text
export AI_ENDPOINT=http://localhost:11434/v1
export AI_API_KEY=ollama
export AI_CHAT_MODEL=llama3.2
export AI_EMBED_MODEL=nomic-embed-text
```

**Option B - OpenAI**
```bash
export AI_ENDPOINT=https://api.openai.com/v1
export AI_API_KEY=sk-...
export AI_CHAT_MODEL=gpt-4o-mini
export AI_EMBED_MODEL=text-embedding-3-small
```

3. Run a level:
```bash
cd 01-hello-llm && dotnet run
```

Never commit API keys; read them from environment variables (or `dotnet user-secrets`) only.

## How to use this repo for upskilling

- Do one level per sitting. Read the level README, run it, then do the **Exercises** at the bottom.
- Keep a short `NOTES.md` per level of what surprised you.
- Level 6 is a checklist of what separates a demo from a production feature. Build the items one by one
  on top of Level 4 or 5.

## Requirements per level

.NET 9 SDK, and either Ollama or an OpenAI-compatible key. NuGet packages are restored automatically.

## License

MIT
