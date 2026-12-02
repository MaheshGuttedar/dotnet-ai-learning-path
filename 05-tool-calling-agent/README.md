# Level 5 - Tool Calling Agent

The model chooses to call your C# methods; `UseFunctionInvocation` executes them and returns results to the model.

## Concepts
- `[Description]` attributes are what the model reads to decide when and how to call a tool; write them well.
- Tools that **change state** (refund, delete, send) need guardrails: validation, authorization, confirmation, audit logs.
- Not every local model supports tool calling; use one that does (e.g. `llama3.1`/`llama3.2`, or a hosted model).

## Run
```bash
dotnet run
```

## Exercises
1. Add a `SearchKnowledgeBase` tool that calls your Level 4 RAG endpoint.
2. Require explicit user confirmation before `RequestRefund` runs (approval step).
3. Log every tool call (name, args, result, duration) with `ILogger`.
4. Add a max-iterations limit on `FunctionInvokingChatClient` (`MaximumIterationsPerRequest`).
5. Try the Microsoft Agent Framework / Semantic Kernel version and compare.
