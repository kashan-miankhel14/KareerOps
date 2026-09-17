# Personas and Use Cases

## Persona A — Individual Candidate

Needs a single place for opportunities, resumes, applications, recruiter communication, deadlines, and career evidence.

Key use cases:

- paste a job URL and receive a structured opportunity;
- review eligibility and fit;
- generate an evidence-backed resume variant;
- approve and send an email application;
- track application state;
- receive assessment/interview actions;
- monitor follow-up opportunities;
- review analytics.

## Persona B — Career Coach

An invited workspace member who reviews a candidate's pipeline and proposes actions without directly changing verified facts or executing external actions unless the candidate explicitly delegates a permitted action.

## Persona C — University Career Office

Later-stage SaaS customer. Manages many students with strict data isolation, consent-aware delegated access, and limited staff roles.

## Critical use cases

### UC-01 Manual job intake
User provides a URL or job text. KareerOps stores raw source, extracts structured fields, flags uncertainty, deduplicates, and creates an opportunity.

### UC-02 Match evaluation
System runs hard eligibility rules, semantic/skill fit, preference alignment, and confidence calculation. The user can inspect the reasoning.

### UC-03 Resume generation
System selects only permitted claims from the Truth Layer, creates structured resume JSON, compiles a PDF, and stores a generation manifest.

### UC-04 Email application
System drafts an email, attaches the selected resume, asks for approval, sends through Gmail, stores external message/thread identifiers, and records the application.

### UC-05 Recruiter response
Incoming message is correlated to an application, classified, and converted into state changes and action items.

### UC-06 GitHub evidence proposal
A repository change suggests a new capability. The system creates proposed evidence; nothing becomes verified until approval.

### UC-07 Follow-up
If an application has no response after policy-defined time, the system prepares but does not automatically send a follow-up unless a user rule explicitly permits it.
