# Risk Register

| Risk | Probability | Impact | Mitigation |
|---|---:|---:|---|
| Scope explosion | High | High | Vertical slices; strict MVP gates |
| Too many services too early | Medium | High | Keep seven logical boundaries; combine deployments if needed |
| AI fabricated facts | Medium | Critical | Truth Layer + claim policies + evaluation |
| Unauthorized source automation or source instability | High | High | Connector permission register, official APIs/agreements first, manual fallback, kill switches |
| Gmail/GitHub permission complexity | Medium | High | Least privilege, staged integration scopes |
| Duplicate sends/events | Medium | Critical | Outbox/inbox/idempotency |
| Cloud cost creep | Medium | Medium | Budgets, tags, no forced K8s |
| Tenant isolation defect | Medium | Critical | Tenant boundary from first migration; API, job, event, AI, and artifact isolation tests |
| Overfitted scoring | Medium | Medium | Explanations, versioned weights, user feedback |
| Project never reaches usable state | Medium | High | First vertical slice before broad connectors |
| SaaS lacks willingness to pay | Medium | High | Validate repeated candidate loop completion and retention before billing/platform expansion |
| AWS credits expire before sustainable cost model | High | Medium | Cost budgets, minimal footprint, portability, and a documented post-credit hosting plan |
