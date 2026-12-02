# .NET AI projects with a UI

Read these after (or alongside) the console levels. Run them and read the code.

| Level | Project | Where | Stack |
|---|---|---|---|
| Beginner | **AI Chat Web App** (RAG chat over your PDFs) | Official template: `dotnet new install Microsoft.Extensions.AI.Templates` then `dotnet new aichatweb -o MyChat` (run `-h` for options) | Blazor Server, Microsoft.Extensions.AI, vector store |
| Intermediate-Advanced | **eShopSupport** (support tickets: summarise, classify, sentiment, chat) | [My fork](https://github.com/MaheshGuttedar/eShopSupport) / [upstream dotnet/eShopSupport](https://github.com/dotnet/eShopSupport) | .NET 8, Aspire, Docker |
| Advanced (experimental) | **AgenticUI** (agent streaming UI in Blazor) | [My fork](https://github.com/MaheshGuttedar/AgenticUI) / [upstream danroth27/AgenticUI](https://github.com/danroth27/AgenticUI) | Blazor, ASP.NET Core agent server, Aspire, .NET 11 RC |

All credit to the original authors; the forks are unmodified copies for study.

## How to study each one
1. Run it, use the UI, and watch the requests in the browser dev tools.
2. Find where the prompt is built, where embeddings are created, and where the model is called.
3. Map it to the levels in this repo (chat = Level 1, search = Level 3, RAG = Level 4, tools/agents = Level 5).
4. Change one thing (a prompt, a tool, a chunk size) and note the effect in a `NOTES.md`.

## Next step
Build your own Blazor UI for Levels 1-5 in this repo (planned: `AiLearning.Web`).
