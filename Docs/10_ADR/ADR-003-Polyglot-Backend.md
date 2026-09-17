# ADR-003-Polyglot-Backend — Use .NET for Core Business Services and Python for AI/Crawling

**Status:** Accepted

## Decision
Use ASP.NET Core for core domain APIs/workflows and FastAPI/Python for AI and crawling workloads.

## Context
Each ecosystem matches its strongest domain while demonstrating integration discipline.

## Consequences
Cross-language contracts must be explicit and versioned. Both runtimes enforce the same tenant, source-policy, and AI-data handling contracts at their boundaries.
