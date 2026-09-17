# Action and Approval Engine

## ActionItem

Fields:

- id;
- owner user;
- type;
- priority;
- title/description;
- related entity type/id;
- due date;
- status;
- generated source;
- deduplication key.
- tenant id and owner user id.

Priorities:
`LOW | MEDIUM | HIGH | URGENT`

## Action generation examples

- strong match discovered → review opportunity;
- prepared application → approve application;
- recruiter requests assessment → complete assessment;
- interview invitation → review/confirm interview;
- application silent for policy period → review follow-up;
- GitHub analyzer finds new capability → verify evidence.

## ApprovalRequest

Approval types:

- send email;
- submit application;
- verify evidence;
- update profile fact;
- use newly proposed resume claim;
- send follow-up;
- confirm calendar event.

Approval records are immutable history. Approval execution must validate that the underlying object has not materially changed since approval; otherwise request re-approval.

An advisor can propose an approval request if workspace policy allows it, but a candidate-owned external action or factual change requires the candidate's own approval. Approval UI shows what will happen, the exact target version, evidence impact, and expiry.

## Current implementation

Phase 4 implements the first action type: `ReviewOpportunity`. An explainable fit assessment creates this action once per tenant, owner, and opportunity through a unique deduplication key. The candidate can list and complete it; completion is idempotent.

Phase 6 implements `SubmitApplication` approvals for manual external application recording. A candidate approves an exact fingerprinted package before `Applied` can be recorded. The status change uses an expected-state conditional update, so a stale, expired, or duplicate decision returns a conflict and cannot create a second submission record.
