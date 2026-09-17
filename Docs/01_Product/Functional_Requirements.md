# Functional Requirements

## Identity and integrations

- FR-001 Authenticate user.
- FR-001a Create a tenant workspace at signup and resolve workspace membership server-side for every request.
- FR-001b Support `OWNER`, `MEMBER`, and `ADVISOR` roles; the candidate remains the default owner of career data and approvals.
- FR-002 Connect/disconnect Gmail through OAuth.
- FR-003 Connect/disconnect GitHub through OAuth or GitHub App.
- FR-004 Store integration permissions and token metadata securely.
- FR-005 Revoke integration access and delete local metadata on request.

## Version 1 Decision Studio

- FR-006 Serve the responsive Decision Studio at `/app`.
- FR-007 Provide independent complete dark and light themes and retain the candidate's local theme preference.
- FR-008 Provide clear empty, loading, and error states for profile, opportunity, evidence, resume, approval, and application workflows.

## Candidate profile and evidence

- FR-010 Create/edit candidate profile.
- FR-011 Store employment, education, skills, projects, certifications, preferences, and evidence.
- FR-012 Version candidate profile.
- FR-013 Distinguish proposed, verified, rejected, and revoked evidence.
- FR-014 Map generated claims to evidence.
- FR-015 Prevent generation of unpermitted claims.

## Opportunities

- FR-020 Ingest manual URLs/text.
- FR-021 Ingest through connectors.
- FR-022 Store raw source snapshot where permitted.
- FR-023 Normalize opportunity data.
- FR-024 Detect duplicates.
- FR-025 Track source, freshness, published date, expiry, and application method.
- FR-026 Support jobs, internships, trainee programs, training, scholarships, certifications, assessments, and government opportunities.
- FR-027 Record source type, import permission basis, source URL, and capture time; reject connector work that lacks an approved source policy.

## Matching

- FR-030 Evaluate hard eligibility rules.
- FR-031 Calculate technical/role fit.
- FR-032 Calculate preference alignment.
- FR-033 Produce confidence values.
- FR-034 Explain strong, partial, missing, and uncertain areas.
- FR-035 Store scoring inputs and scoring version.

## Action and approval

- FR-040 Generate prioritized action items.
- FR-041 Support due dates and urgency.
- FR-042 Create reusable approval requests.
- FR-043 Preserve approval history.
- FR-044 Prevent expired/revoked approvals from executing side effects.

## Resumes

- FR-050 Manage resume variants.
- FR-051 Generate structured resume JSON.
- FR-052 Compile through isolated LaTeX worker.
- FR-053 Version generated resumes.
- FR-054 Show evidence behind generated bullets.
- FR-055 Restore previous versions.

## Applications

- FR-060 Prepare application packages.
- FR-061 Record external/manual applications.
- FR-062 Send approved email applications.
- FR-063 Track a formal application state machine.
- FR-064 Store application state history.
- FR-065 Prevent accidental duplicate applications according to configurable policy.

## Communications

- FR-070 Store recruiter/contact records.
- FR-071 Correlate email threads with applications.
- FR-072 Classify recruiter messages.
- FR-073 Extract deadlines and requested actions.
- FR-074 Suggest replies subject to approval.

## Analytics

- FR-080 Track funnel metrics.
- FR-081 Compare resume variants and sources.
- FR-082 Track time-to-response and stage conversion.
- FR-083 Track AI costs and correction rates.
- FR-084 Meter workspace usage required for capacity, abuse prevention, and future entitlements.
