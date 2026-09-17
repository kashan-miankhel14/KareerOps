# Notification Strategy

## Channels

- in-app first;
- email optional;
- push later;
- Telegram/WhatsApp only through supported, policy-compliant integrations.

## Priority

`LOW | MEDIUM | HIGH | URGENT`

## Notification principles

- Prefer action-oriented notifications.
- Deduplicate repeated alerts.
- Do not send urgency without a real deadline/condition.
- Quiet hours and per-channel preferences should be supported before SaaS scale.
- A notification includes only the minimum information necessary to act; sensitive source or profile content stays inside an authenticated workspace view.
- Workspace members receive notifications only for records their role permits them to access.

Phase 7 persists each request in `workflow.notification_requests` with a channel, delivery status, retry metadata, related entity, and read timestamp. The current API exposes the in-app feed and unread count; email delivery remains an adapter in a later integration phase.

## Examples

URGENT: Assessment deadline in 24 hours.

HIGH: Recruiter requested interview availability.

MEDIUM: No response for 7 days; follow-up draft available.
