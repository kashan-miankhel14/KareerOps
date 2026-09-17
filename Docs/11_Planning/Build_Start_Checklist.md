# Build Start Checklist

## Week 1 target

- [ ] Create GitHub repository `kareerops`.
- [ ] Add `apps`, `services`, `packages`, `infra`, `tests`, `docs` folders.
- [ ] Create solution/workspace files.
- [ ] Create SQL Server 2025 + RabbitMQ + Redis + MinIO Docker Compose.
- [ ] Create ASP.NET gateway, profile service, opportunity service.
- [ ] Create tenant workspace/membership migration and tenant-resolution middleware.
- [ ] Create FastAPI intelligence service.
- [ ] Add health endpoints.
- [ ] Add OpenTelemetry logging/tracing baseline.
- [x] Add GitHub Actions build/test workflow and manual private-preview EC2 deployment workflow.
- [ ] Implement CandidateProfile migration.
- [ ] Implement Evidence migration.
- [ ] Implement Opportunity migration.
- [ ] Seed one candidate profile and one sample job.
- [ ] Seed two workspaces and verify that neither can access the other's data.

## First demonstrable feature

By the end of the first functional milestone, a user should be able to:

1. enter a job description;
2. see structured extracted requirements;
3. compare the job with the candidate profile;
4. see eligibility, fit, preference alignment, and confidence separately;
5. create an action item to review/apply;
6. record an application.

Do not start Gmail, GitHub, Kubernetes, or broad external connector work before this works end to end.
