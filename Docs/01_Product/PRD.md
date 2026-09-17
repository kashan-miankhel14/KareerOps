# Product Requirements Document — KareerOps

## 1. Product statement

KareerOps is a career operations SaaS for candidates and their authorized supporters. It continuously helps a candidate discover, qualify, prepare, execute, and monitor career opportunities while preserving candidate control over consequential actions.

## 2. Problem

Job searching is fragmented across portals, company sites, email, resumes, notes, calendars, spreadsheets, GitHub, and follow-ups. Candidates repeatedly perform the same tasks: finding roles, deciding eligibility, tailoring applications, tracking responses, remembering deadlines, and maintaining factual resume consistency.

## 3. Product goals

KareerOps shall:

- centralize opportunities and application state;
- evaluate eligibility separately from fit;
- generate application material only from verified evidence;
- surface prioritized next actions;
- reduce repetitive manual work;
- preserve user approval for external or factual changes;
- learn from outcome analytics;
- remain auditable and explainable;
- protect workspaces, personal data, and integrations with tenant-scoped authorization from the first hosted release.

## 4. Non-goals for v1

- mass auto-application;
- anti-bot bypassing;
- automatic factual resume changes;
- automatic interview acceptance;
- payroll, HRIS, or recruiter ATS replacement;
- job-board or professional-network replacement;
- unauthorized scraping, browser automation, or auto-application on third-party platforms;
- building twenty microservices solely for architecture signaling.

## 5. Product position

KareerOps complements discovery products such as job boards and professional networks. Its value begins after discovery: it turns an opportunity into an explainable decision, truthful preparation, an approved action, and learning from the result.

## 6. Primary user

A software/technology candidate managing applications across private companies, government opportunities, graduate programs, internships, training, and professional-development programs.

## 7. Primary jobs-to-be-done

1. Show me opportunities relevant to my career goals.
2. Tell me whether I am actually eligible.
3. Explain why a role fits or does not fit.
4. Prepare a truthful role-specific application package.
5. Tell me what I need to do next.
6. Track communication, deadlines, stages, and follow-ups.
7. Keep my professional profile synchronized with verified evidence.
8. Show me what is working in my job search.

## 8. Success metrics

Product metrics:

- percentage of discovered opportunities successfully normalized;
- percentage of AI extractions passing validation;
- time from opportunity discovery to prepared application;
- approval turnaround time;
- response, assessment, interview, and offer conversion rates;
- percentage of generated claims with complete provenance;
- duplicate opportunity rate after deduplication;
- missed-deadline rate;
- user corrections per 100 AI outputs;
- activation: workspace completes profile, intake, match, and first prepared/recorded application;
- weekly action completion rate and returning active workspaces.

Engineering metrics:

- p95 API latency;
- event processing delay;
- DLQ rate;
- failed integration calls;
- resume compilation success rate;
- AI structured-output validation failure rate;
- error-budget consumption.

## 9. Product principles

- Truth before optimization.
- Human judgment over consequential actions.
- Deterministic rules before LLM guesses.
- Unknown is better than fabricated certainty.
- Integrations are connectors, not core-domain dependencies.
- Events are contracts.
- Every important mutation is auditable.
- One useful vertical slice before platform breadth.
