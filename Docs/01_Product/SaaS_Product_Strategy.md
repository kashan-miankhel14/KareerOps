# SaaS Product Strategy

## SaaS model from first hosted release

Every account receives a workspace at signup. A workspace starts with one member, but all tenant-owned data, storage paths, usage, audit records, and background work carry `tenant_id` and `owner_user_id` from the first production migration. This creates a real SaaS boundary without forcing organization administration into the first user experience.

## Customer sequence

1. **Candidate workspace:** opportunity intake, evidence-backed preparation, action queue, application history, and personal analytics.
2. **Coach workspace:** candidate-authorized access, comments and recommendations, shared review queues, and candidate-controlled approvals.
3. **Institution workspace:** managed members, scoped staff roles, reporting, retention controls, and enterprise support.

## Commercial sequencing

Validate willingness to pay with the candidate workflow before implementing payments. The first paid offer should charge for ongoing value: application preparation capacity, active opportunity monitoring, advanced analytics, and storage/history. Do not charge for basic ownership of a user's profile or for exporting their data.

Introduce billing only after the product measures AI, storage, connector, and support cost per workspace. Entitlements must be enforced server-side and fail safely: users retain read/export access when a paid entitlement expires, while new metered work pauses with a clear explanation.

## Product release gates

The first public beta needs all of the following:

- workspace isolation proven by automated API, worker, and artifact-download tests;
- privacy notice, terms, support contact, export, deletion, and retention behavior published;
- audit history for approvals and external actions;
- backup restore drill completed; and
- metering visible to operators, even before customer billing begins.

## Success signals

The product is ready to broaden when a meaningful share of activated workspaces repeatedly complete the loop from opportunity intake to a prepared or recorded application, return for actions, and report that the evidence and next-action views reduce their effort. Shipping more connectors is not a substitute for those signals.
