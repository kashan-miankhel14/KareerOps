# AI Agent Architecture

## Specialized agents

### Job Analysis Agent
Extracts role, seniority, skills, experience, education, application method, location, and explicit eligibility requirements.

### Match Explanation Agent
Explains deterministic and semantic match results. It does not override hard rules.

### Resume Agent
Selects and rewrites only approved claims.

### Outreach Agent
Drafts recruiter/application communication from job + profile context.

### Inbox Agent
Classifies recruiter messages, extracts requested actions/deadlines, and proposes state transitions.

### Repository Evidence Agent
Analyzes repository changes and proposes evidence. It cannot auto-verify.

## Structured output

Every agent returns validated schema output. Invalid model output is rejected or repaired through a bounded strategy.

External job text, email content, repository content, and connector payloads are untrusted data. They cannot change system instructions, select tools, access another workspace, or authorize an external action.

## Confidence model

Extraction fields may contain:

- `value`
- `knowledgeStatus`
- `confidence`
- `evidenceTextReference` when legally/technically appropriate.

## Deterministic precedence

Rules engine output wins over LLM preference when a requirement is explicitly machine-evaluable.

## Tenant and data controls

AI context is assembled only from records authorized for the current tenant and owner. Prompts use the minimum necessary source content, redact unnecessary personal data, and declare the provider's data-handling mode. The model gateway records the tenant-scoped AI run, but never treats model output as a permission to change facts or execute an action.
