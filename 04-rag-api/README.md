# Level 4 - RAG API

Retrieval-Augmented Generation behind ASP.NET Core minimal APIs: ingest documents, then ask grounded questions.

## Flow
```
/ingest: text -> chunks -> embeddings -> vector store
/ask:    question -> embedding -> top-k chunks -> prompt with context -> LLM answer + sources
```

## Run
```bash
dotnet run
# in another terminal
curl -X POST http://localhost:5000/ingest -H "Content-Type: application/json" \
  -d '{"source":"faq.md","text":"Refunds are processed within 5-7 business days after approval."}'
curl -X POST http://localhost:5000/ask -H "Content-Type: application/json" \
  -d '{"question":"How long do refunds take?"}'
```
(Use the port printed by `dotnet run`.)

## Concepts
- RAG reduces hallucination by grounding answers in retrieved text and asking for citations.
- Chunk size and overlap strongly affect answer quality; tune them against real questions.
- Temperature 0 keeps answers consistent; instruct "say you do not know" when context is missing.

## Exercises
1. Swap `VectorStore` for **pgvector** or **Qdrant** (add a `docker-compose.yml`).
2. Add an `/ingest` endpoint that accepts file upload (PDF/Markdown).
3. Add a **similarity threshold** and refuse to answer below it.
4. Write 20 question/expected-answer pairs and an eval endpoint that scores hit rate (see Level 6).
5. Add streaming answers with Server-Sent Events.
