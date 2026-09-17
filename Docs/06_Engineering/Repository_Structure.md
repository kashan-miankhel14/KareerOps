# Repository Structure

```text
kareerops/
  services/
    core-api/
      wwwroot/app/          # Version 1 Decision Studio
    resume-compiler/
    gateway/
    profile-service/
    opportunity-service/
    application-service/
    communication-service/
    intelligence-service/
    connector-service/
    usage-entitlements/
  workers/
    latex-worker/
    email-worker/
    github-worker/
    projection-worker/
  packages/
    contracts/
    event-schemas/
    shared-kernel/
    observability/
  prompts/
  infra/
    docker/
    terraform/
    helm/
    kubernetes/
  observability/
  tests/
    integration/
    contract/
    e2e/
    ai-evals/
  Docs/
  .github/workflows/
```

## Shared-kernel rule

Share only infrastructure primitives and stable contracts. Do not create one giant shared domain package that couples every service.

## Deployment rule

The directory names express logical ownership. Early production may package compatible .NET modules in one API deployment and workers in one worker deployment. Splitting a module into its own service requires preserving the same API/event contracts, schema ownership, tenant checks, and observability.

## Version 1 implementation map

- `services/core-api/wwwroot/app/` contains the responsive Decision Studio, its complete dark/light themes, and its API client.
- `services/core-api/` contains the co-deployed .NET 10 API, authorization boundary, migrations, and static host.
- `services/resume-compiler/` contains the isolated TeX worker boundary.
- `docker-compose.yml` provides local SQL Server and the opt-in `app` and `worker` profiles.
