# Level 3 - Embeddings and Semantic Search

Convert text to vectors and rank documents by cosine similarity.

## Concepts
- An **embedding** is a list of floats; similar meaning means vectors point in similar directions.
- Cosine similarity ranges roughly -1..1; higher means more similar.
- The query "I want my money back" matches the refund document even with no shared keywords.
- Always use the **same embedding model** for documents and queries.

## Run
```bash
dotnet run
```

## Exercises
1. Add 20 more documents and see where ranking breaks.
2. Add a minimum score threshold and return "no good match" below it.
3. Cache vectors to a JSON file so you do not re-embed on every run.
4. Replace the list with a real vector store (Qdrant, pgvector, Azure AI Search) in Level 4.
