# ADR-009-AI-Gateway — Route LLM Calls Through an Internal Model Gateway

**Status:** Accepted

## Decision
Centralize provider/model routing, prompt versioning, cost tracking, schema validation, and retries.

## Context
Improves governance, observability, provider portability, and cost control.

## Consequences
Adds one internal abstraction but prevents scattered provider logic. It also becomes the enforcement point for tenant-scoped context assembly, provider data policy, and usage metering.
