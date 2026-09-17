# ADR-001-PostgreSQL — Superseded by SQL Server 2025

**Status:** Superseded by ADR-014

## Superseded decision

This ADR originally selected PostgreSQL and pgvector for relational and semantic-vector storage.

## Historical context

The original rationale was a strong relational model, transactional guarantees, mature .NET/Python support, cost efficiency, and a vector extension.

## Consequences
This historical decision is replaced by SQL Server 2025 and its native vector capabilities. The tenant, schema-ownership, migration, and indexing requirements remain in force.
