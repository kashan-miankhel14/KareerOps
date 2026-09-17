# ADR-014-SQL-Server-2025 — Use SQL Server 2025 as the Primary Database and Vector Store

**Status:** Accepted

## Decision

Use SQL Server 2025 as KareerOps's canonical relational database and initial vector store. Use SQL Server schemas for logical service ownership, EF Core SQL Server migrations for .NET-owned data, native `VECTOR` columns for embeddings, and SQL Server vector functions for similarity work.

## Context

The project owner has a SQL Server 2025 container available locally and intends to learn the platform while building. Amazon RDS for SQL Server supports SQL Server 2025 and its AI/vector capabilities, which allows a managed production deployment without introducing a separate vector database for the first product.

## Consequences

The local Docker environment, starter schema, architecture, deployment plan, and tests target SQL Server 2025. SQL Server Developer Edition is limited to local development and testing. Production uses Amazon RDS for SQL Server with a production-eligible license model. Reassess vector-query performance before depending on preview or approximate-search capabilities at scale.
