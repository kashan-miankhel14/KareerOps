# Admin and Support Design

## Admin capabilities

- user/tenant lookup;
- subscription status;
- integration health;
- queue/DLQ visibility;
- audit trail access with strict support permissions;
- feature flags;
- abuse controls;
- account suspension/reactivation;
- data export/deletion workflow status.
- support-access grant history and expiry.

## Support principle

Support personnel should not casually view resume/email content. Build masked metadata views and require explicit elevated access for sensitive inspection.

Support access is tenant-scoped, time-bounded, justified, and written to the audit log. It must never permit an operator to approve an application, change candidate evidence, or send communication on a customer's behalf.
