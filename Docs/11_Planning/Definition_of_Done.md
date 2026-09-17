# Definition of Done

A story is done when:

- acceptance criteria pass;
- unit tests exist for business logic;
- integration tests cover persistence/external boundary when relevant;
- logs/metrics/traces exist for important workflows;
- authorization is enforced server-side;
- tenant and owner isolation are tested for every tenant-owned API, job, event, AI run, and artifact access path;
- errors use standard problem responses;
- events/contracts are versioned if changed;
- migrations are included and reviewed;
- no secrets/PII leak in logs;
- documentation/ADR is updated for architectural changes;
- UI handles empty/loading/error states;
- external side effects are idempotent and approval-safe;
- CI is green.
- source permission basis is documented for new connector or imported third-party data.
