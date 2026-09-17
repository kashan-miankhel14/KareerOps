# Production launch decisions

## Product shape

Build a responsive web application first. The main workflows—reading job details, comparing requirements, editing evidence, reviewing resumes, and approving applications—benefit from a full screen and keyboard. Make the approval inbox, deadlines, and application status easy to use on a phone. Add installability and web push only after people use those mobile workflows. Consider native iOS/Android apps when repeated user behavior shows a need for mobile-specific capabilities that the web experience cannot satisfy. The first hosted release remains a tenant-scoped SaaS: every signup creates a one-member workspace.

## First useful release

For the first release, a user can:

1. create a profile with verified evidence;
2. paste job text or a URL and correct the extracted details;
3. see hard eligibility, fit, uncertainty, and the evidence for each conclusion;
4. prepare and edit a truthful application package;
5. approve the package and record an application completed outside KareerOps;
6. see the next action and its deadline.

Manual entry and correction are permanent fallbacks when a source blocks extraction or an AI result is wrong. External sending, inbox reading, broad crawling, and multi-tenant billing come after this loop works reliably.

## Early architecture

Keep the documented domain and ownership boundaries, but begin with a co-deployed core API, web app, and background worker where slow work requires it. Use SQL Server 2025 as the system of record and vector store, and S3 for generated files. Preserve each logical service's module boundary, contracts, migrations, and owner context so a deployment split does not become a rewrite. Add Python, RabbitMQ, Redis, and separate runtime services when a measured requirement justifies each one. Preserve idempotent commands and audit records from the start so the deployment can evolve safely.

## Production release gates

- Authentication and authorization protect every user-owned record and artifact.
- Users can inspect and correct AI extraction and generated claims before use.
- External actions require a current, specific approval and have duplicate-send protection.
- Production has HTTPS, secret management, request limits, structured error logging, and health checks.
- Database and artifact backups have been restored successfully in a test environment.
- Users can export and delete their data; retention and provider use are documented.
- Basic end-to-end checks cover intake, correction, matching, approval, and application recording.

## Validation and mobile decision

Test the complete loop with a small group of target candidates before broad connector work. Record time from job intake to a usable application package, corrections needed per package, and whether users return to act on suggested next steps. Ask which steps they actually perform on a phone. Build native apps only if those observations show a repeated need beyond a responsive web app.

## AWS credit window

Treat the remaining AWS credit period as a launch runway rather than a permanent hosting plan. Before deployment, check the account's actual credit balance, expiry, eligible services, region, and paid/free plan status. Estimate the entire monthly system, including database, compute, storage, network, logs, and AI provider costs. Set billing alerts and review costs weekly. Favor a small deployable footprint; defer EKS and continuously running services that do not support the first release. Keep deployment and backup/restore instructions portable so the product can continue after credits expire.
