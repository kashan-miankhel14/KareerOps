# Domain Model

## Core aggregates

### TenantWorkspace
The commercial and authorization boundary. It has a plan, status, usage policy, and one or more members. A newly registered candidate receives a one-member workspace.

### WorkspaceMembership
Defines the actor's role within a tenant: `OWNER`, `MEMBER`, `ADVISOR`, or future scoped institutional roles. It grants access; it does not transfer ownership of candidate facts or external credentials.

### CandidateProfile
Contains identity-independent professional information and references versioned evidence. It belongs to a tenant and has a primary owner user.

### Evidence
A source-backed statement or artifact that may support one or more claims.

### Claim
A normalized professional assertion such as `skill: Terraform` or `employment duration: X`.

### Opportunity
A normalized career opportunity independent of source.

### MatchAssessment
Versioned eligibility, fit, preference alignment, confidence, and explanation.

### Application
A user's attempt to pursue an opportunity, governed by a state machine.

### ActionItem
A prioritized item the user should review or complete.

### ApprovalRequest
A generic human-in-the-loop gate for side effects or factual changes.

### ResumeVariant / ResumeVersion
A named strategy and its immutable generated artifacts.

### CommunicationThread
A recruiter/application-related conversation reference and metadata.

### IntegrationConnection
OAuth/provider connection metadata and permissions.

### UsageLedger
An append-only record of metered work such as AI runs, artifact storage, connector calls, and background processing. It supports quotas, abuse controls, and future billing without making the billing provider the source of truth.

## Important enums

Evidence status:
`PROPOSED | VERIFIED | REJECTED | REVOKED`

Knowledge status:
`KNOWN | INFERRED | UNCERTAIN | UNKNOWN`

Approval status:
`PENDING | APPROVED | REJECTED | EXPIRED | CANCELLED | EXECUTED`

Application status:
`DISCOVERED | MATCHED | SHORTLISTED | PREPARED | AWAITING_APPROVAL | APPLIED | SCREENING | ASSESSMENT | INTERVIEW | OFFER | REJECTED | WITHDRAWN | CLOSED`

Action status:
`OPEN | IN_PROGRESS | COMPLETED | DISMISSED | EXPIRED`

Workspace role:
`OWNER | MEMBER | ADVISOR | SUPPORT_READONLY`
