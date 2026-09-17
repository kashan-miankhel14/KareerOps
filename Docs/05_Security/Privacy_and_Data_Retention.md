# Privacy and Data Retention

## Data minimization

Store only data required for product functionality. Prefer references and metadata over complete copies of external mailbox/repository content where possible.

## Suggested retention categories

- Profile/evidence: until user deletes or revokes.
- Generated resumes: until deleted by user; keep version metadata as configured.
- Email metadata: configurable; do not retain unrelated mailbox content.
- OAuth credentials: until disconnect/revocation.
- AI request logs: redact PII where possible and use shorter retention.
- Audit events: longer retention, but avoid unnecessary message bodies.

## User controls

- export profile;
- delete profile;
- delete generated resumes;
- disconnect integrations;
- delete stored email metadata;
- revoke evidence;
- revoke AI access to selected data classes where feasible.

## SaaS controls

Each workspace can identify its owner and authorized members. Access changes take effect promptly for interactive APIs, artifact downloads, and queued work. Account and workspace deletion use a documented lifecycle: verify the request, revoke integrations, make data inaccessible, complete deletion according to the published retention schedule, and record the outcome without retaining unnecessary content.

## SaaS readiness

Before public SaaS launch, publish clear Terms, Privacy Policy, subprocessors/providers list, retention policy, account deletion process, and a privacy contact. Record where each AI and integration provider processes data and what customer content it receives.
