# Level 6 - Advanced Roadmap (demo to production)

Apply these items on top of Level 4 (RAG) or Level 5 (agent). Tick them off as you build.

## 1. Quality and evaluation
- [ ] Golden dataset: 30-50 questions with expected answers and source documents
- [ ] Retrieval metrics: hit rate@k and MRR
- [ ] Answer metrics: groundedness / faithfulness, relevance (LLM-as-judge plus spot human review)
- [ ] Run evals in CI and fail the build on regressions (`Microsoft.Extensions.AI.Evaluation`)

## 2. Retrieval upgrades
- [ ] Real vector store (pgvector, Qdrant, Azure AI Search) instead of in-memory
- [ ] Hybrid search (keyword BM25 plus vector) and reranking
- [ ] Better chunking (by headings / semantic), metadata filters (tenant, doc type, date)
- [ ] Query rewriting and conversation-aware retrieval

## 3. Safety and guardrails
- [ ] Prompt-injection defences: treat retrieved text as data, never as instructions
- [ ] PII redaction before sending to the model and before logging
- [ ] Output validation (schema, allowed values) and refusal handling
- [ ] Per-user authorization on retrieved documents (never leak across tenants)
- [ ] Rate limiting and per-user token budgets

## 4. Observability and cost
- [ ] OpenTelemetry traces via `UseOpenTelemetry()` on the chat client
- [ ] Log prompts, token usage, latency, and tool calls (with PII care)
- [ ] Response caching (`UseDistributedCache()`), prompt caching where supported
- [ ] Model routing: small model for easy tasks, large model for hard ones

## 5. Agents and integration
- [ ] Multi-step agents with a bounded loop and human approval for risky actions
- [ ] Expose and consume tools via **Model Context Protocol (MCP)** (official C# SDK)
- [ ] Orchestrate with Microsoft Agent Framework / Semantic Kernel; compare with the plain `IChatClient` approach
- [ ] Background processing for long jobs (queues, Kafka, workers)

## 6. Production delivery
- [ ] Dockerfile and `docker-compose` (app + vector DB + Ollama for local)
- [ ] Config via environment / Key Vault; no secrets in the repo
- [ ] Resilience: timeouts, retries with backoff, circuit breaker, fallbacks
- [ ] Deploy to Azure Container Apps or Kubernetes; health checks and autoscaling

## Reading list
- Microsoft Learn: .NET AI documentation and `Microsoft.Extensions.AI` overview
- `dotnet/ai-samples` and `microsoft/semantic-kernel` repositories
- Model Context Protocol docs and the C# SDK
- OWASP Top 10 for LLM Applications
