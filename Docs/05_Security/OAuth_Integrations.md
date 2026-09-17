# OAuth Integration Design

## Principles

- Never collect provider passwords.
- Request the smallest scope that enables the feature.
- Store encrypted refresh tokens only when long-lived access is required.
- Keep token metadata separate from business-domain records.
- Disconnecting an integration revokes local authorization immediately and provider authorization when supported.
- Connection records carry `tenant_id`, `owner_user_id`, granted scopes, provider account identifier, consent time, and last successful use; credentials are never shared across tenants.

## Gmail

Initial scopes should focus only on features implemented: send approved messages and read/correlate recruitment-related messages if the product truly needs inbox access. A public Gmail integration requires a production OAuth review plan before launch; do not request broader mailbox access for convenience.

## GitHub

Prefer GitHub App permissions for production SaaS where practical because permissions can be narrowly scoped to repositories and events.

## Callback security

- PKCE where applicable;
- state validation;
- exact redirect URI registration;
- secure cookies/session binding;
- no credentials in query-string logs.
- callback session bound to tenant and initiating user.
