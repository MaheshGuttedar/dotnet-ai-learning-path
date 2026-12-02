# Level 2 - Structured Output

Turn unstructured text into a typed C# record with `GetResponseAsync<T>`.

## Concepts
- Typed output is what makes LLMs usable inside real systems (workflows, databases, APIs).
- Small local models can fail the schema: always handle `TryGetResult` returning false (retry or fall back).
- Prefer enums over free strings for categories so downstream code stays safe.

## Run
```bash
dotnet run
```

## Exercises
1. Add a `SuggestedReply` field and a `List<string> Keywords` field.
2. Add a retry loop (max 2 retries) when `TryGetResult` fails.
3. Run 10 sample tickets and measure how often the schema is valid with a small vs a large model.
4. Validate output with `System.ComponentModel.DataAnnotations` before trusting it.
