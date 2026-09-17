# Incident Response

## Severity

- SEV-1: security breach, cross-user exposure, destructive corruption, uncontrolled external actions.
- SEV-2: major user workflow unavailable, widespread send/generation failures.
- SEV-3: degraded component, delayed queue, isolated connector failure.

## Response flow

Detect → Contain → Communicate → Recover → Verify → Postmortem.

## Security incident immediate actions

- revoke compromised credentials;
- disable affected integration or feature flag;
- preserve audit evidence;
- stop automated side effects;
- assess exposure scope.
- identify affected tenants, data categories, and external actions; involve the published privacy/security contact when required.

## Postmortem

Every SEV-1/2 receives a blameless written postmortem with timeline, impact, root cause, contributing factors, fixes, owners, and follow-up dates.
