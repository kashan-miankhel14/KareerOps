# Authentication Setup

Read [Authorization and Transactional Email Plan](AUTHORIZATION_AND_EMAIL_PLAN.md) before configuring the user pool. It defines the current no-cost Cognito email configuration, the later optional sender-branding upgrade, and API authorization responsibilities.

## Selected approach

Use Amazon Cognito as the production OpenID Connect provider. The Core API validates bearer JWTs using the configured issuer and audience. It never accepts a workspace identifier as proof of access; it resolves the authenticated subject and validates an active workspace membership in SQL Server.

## Required configuration

Set these environment variables in the API runtime after creating the Cognito user pool and app client:

```text
Authentication__Jwt__Authority=https://cognito-idp/{region}.amazonaws.com/{userPoolId}
Authentication__Jwt__Audience={appClientId}
ConnectionStrings__KareerOps={SQL Server connection string}
```

Do not commit these values or a database password. The local `.env` file is ignored by Git; AWS Secrets Manager supplies production values.

## Workspace selection

Clients may send `X-KareerOps-Workspace` to choose among workspaces they already belong to. The API verifies the JWT subject, parses the selector, and queries only active memberships for that subject. A malformed selector returns a client error; a workspace without an active membership is not disclosed.

## Before public access

- configure Cognito redirect URIs and logout URIs for the actual web domains;
- enable the chosen MFA and account-recovery policy;
- verify issuer, audience, expiration, and invalid-subject behavior with real Cognito tokens;
- create an integration test that proves a user cannot access another workspace.
