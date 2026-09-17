# Workflow and State Machines

## Application state machine

Typical forward flow:

`DISCOVERED → MATCHED → SHORTLISTED → PREPARED → AWAITING_APPROVAL → APPLIED → SCREENING → ASSESSMENT → INTERVIEW → OFFER`

Terminal/alternate states:

`REJECTED | WITHDRAWN | CLOSED`

Every transition stores:

- previous state;
- new state;
- reason;
- source (`USER`, `EMAIL_AGENT`, `SYSTEM_RULE`, `IMPORT`);
- actor;
- correlation/event id;
- timestamp.

For actions initiated by a workspace member, history also records tenant and membership role. An advisor may propose or comment according to policy, but cannot silently approve a candidate-owned factual change or external action.

## Approval state machine

`PENDING → APPROVED → EXECUTED`

Alternatives:

`PENDING → REJECTED`

`PENDING → EXPIRED`

`APPROVED → CANCELLED` if execution is not yet performed and policy permits revocation.

## Evidence state machine

`PROPOSED → VERIFIED`

or

`PROPOSED → REJECTED`

Verified evidence may later become `REVOKED` but should remain in history.

## Action lifecycle

`OPEN → IN_PROGRESS → COMPLETED`

or

`OPEN → DISMISSED/EXPIRED`

Actions may be regenerated if the underlying condition remains unresolved.
