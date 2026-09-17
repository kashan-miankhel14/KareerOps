# ADR-007-Logical-DB-Ownership — Use One SQL Server Instance with Logical Schema Ownership Initially

**Status:** Accepted

## Decision
Services share a physical SQL Server database instance but own separate schemas/tables.

## Context
Cost efficient for personal/portfolio deployment while preserving service boundaries.

## Consequences
Physical isolation can be introduced later if scale or organization requires it. Logical ownership includes tenant-aware access policies from the first hosted migration.
