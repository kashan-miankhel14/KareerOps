# Coding Standards

## General

- Explicit domain names over abbreviations.
- UTC timestamps internally.
- UUID/ULID identifiers consistently.
- No business decisions hidden in controllers.
- No direct external provider calls from domain entities.
- Every side-effecting command is traceable.
- Tenant and owner context are required at service, repository, job, event, artifact, and audit boundaries; never accept them as authorization from a client payload.

## .NET

- Nullable reference types enabled.
- Async I/O.
- Dependency injection via interfaces at external boundaries.
- FluentValidation or equivalent at API boundaries.
- EF Core configurations kept explicit.
- Use result/problem details patterns consistently.

## Python

- Type hints required for public interfaces.
- Pydantic schemas at service boundaries.
- Ruff/Black-equivalent formatting/linting policy.
- Async clients for external I/O when justified.

## API

- Validate all external input.
- Pagination on unbounded collections.
- No provider-specific response leaked directly to frontend.
