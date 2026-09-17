# Data Architecture

## Initial physical topology

Use one SQL Server 2025 instance for cost control, with logical schemas:

- `identity`
- `billing`
- `profile`
- `opportunity`
- `application`
- `communication`
- `workflow`
- `ai`
- `audit`
- `readmodel`

## Tenant-first ownership fields

Every tenant-owned aggregate includes `tenant_id`; candidate-owned aggregates also include `owner_user_id`. The first hosted deployment creates a one-member tenant workspace for each account. Authorization is enforced by tenant-aware repositories and policies from the first migration.

Do not add `tenant_id` to a small lookup table only when ownership is safely derivable from a tenant-scoped parent and the table cannot be independently queried or mutated.

## Data categories

### Canonical relational data
SQL Server 2025.

### Semantic vectors
SQL Server 2025 native `VECTOR` columns and vector functions. Measure recall, latency, and query cost before enabling approximate vector search features in production.

### Short-lived cache and locks
Redis.

### Binary artifacts
S3/MinIO: resume PDFs and permitted source snapshots. Keys include tenant and owner namespaces; downloads use short-lived, tenant-authorized URLs.

### Event transport
RabbitMQ. RabbitMQ is not the system of record.

## Migration policy

- EF Core SQL Server migrations for .NET-owned schemas.
- Alembic only for Python-owned persistence if required; it must target an explicitly owned SQL Server schema or independent store.
- Never allow two services to manage the same table migration history.
