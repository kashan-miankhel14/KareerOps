# Authorization and Transactional Email Plan

## Decisions

| Concern | Service | Purpose |
|---|---|---|
| Identity | Amazon Cognito User Pool | Sign-up, sign-in, password reset, email verification, MFA later, and JWT issuance |
| Application authorization | KareerOps Core API + SQL Server | Workspace membership, owner scoping, roles, and tenant data isolation |
| Outbound transactional email | Cognito default email now; Amazon SES later | Send verification and password-reset messages without configuration now; brand the sender later |
| Domain DNS | Namecheap now; Route 53 later if chosen | No current identity DNS records; publish SES domain-verification and DKIM records only for the branding upgrade |

## Current free build configuration

Use this configuration until KareerOps needs branded sender identity or more than a small private alpha:

- use an Amazon Cognito Lite or Essentials user pool with direct email/password sign-in;
- keep Cognito's default email delivery setting;
- verification and password-reset messages come from `no-reply@verificationemail.com`;
- do not configure SES, Route 53, a custom sender, a support mailbox, SMS MFA, advanced security features, or a custom Cognito domain;
- keep direct Cognito users within the current free tier and use email verification only.

This requires no DNS change and no additional purchase. The default Cognito email option has a 50-message daily account quota, which is sufficient for development and a small invite-only test.

## What happens when a user signs up

```mermaid
sequenceDiagram
    participant U as Candidate
    participant W as Web app
    participant C as Cognito
    participant A as Core API
    participant D as SQL Server

    U->>W: Sign up with email and password
    W->>C: Cognito sign-up request
    C-->>U: Code from no-reply@verificationemail.com
    U->>W: Submit verification result
    W->>C: Confirm sign-up
    C-->>W: Signed access token
    W->>A: API request with Bearer access token
    A->>C: Validate issuer, audience, expiry, and signature using Cognito keys
    A->>D: Resolve active workspace membership for token subject
    D-->>A: Authorized workspace context or denial
```

## Current implementation

The Core API already has these controls:

- ASP.NET JWT bearer authentication validates token issuer, audience, expiry, and signature;
- the token `sub` claim becomes the internal user identifier;
- `X-KareerOps-Workspace` is only a workspace selection request, never proof of access;
- the API queries active workspace membership server-side;
- all profile, evidence, claim, opportunity, assessment, and action queries include the active tenant and authenticated owner;
- a missing, revoked, or foreign membership returns an authorization denial.

The currently configured integration-test authentication is test-only and never used in a deployed environment.

## Later branded sender addresses

Use these addresses only after choosing the branded-sender upgrade:

- **From:** `no-reply@kareerops.com` for verification, password-reset, and security emails.
- **Reply-To:** `support@kareerops.com` once a real support mailbox exists.

Amazon SES sends email but does not provide a normal inbox. `support@kareerops.com` therefore needs a mailbox provider such as Google Workspace, Zoho Mail, Microsoft 365, or another provider you choose. `no-reply@kareerops.com` only needs to be an SES-verified sending identity.

These are a later production-branding upgrade, not a current requirement.

## AWS setup order

### Free build path

1. Create a Cognito user pool with the Lite or Essentials plan and email/password sign-in.
2. Require email verification with a code.
3. Leave email delivery on the Cognito default sender.
4. Create a public app client for the future web application; do not create a client secret.
5. Configure the two Core API JWT environment variables and test with one personal test address.

### Branded-sender upgrade path

1. Choose the AWS Region for both Cognito and SES. Keep them in the same Region when available.
2. In Amazon SES, create a domain identity for `kareerops.com`.
3. Copy SES's DKIM CNAME records into Namecheap Advanced DNS. Wait until SES reports the domain as verified.
4. In SES, request production access before public beta. While in the SES sandbox, messages can only go to verified recipients and sending is limited.
5. Create a Cognito User Pool using email as the sign-in identifier; require email verification; start with code verification; require a strong password policy; keep MFA optional until the user flow is tested.
6. Create a public Cognito app client for the web application. Do not generate a client secret for a browser-based public client.
7. Configure the user pool to send through the verified SES identity using `no-reply@kareerops.com` and set the reply-to address once the support mailbox exists.
8. Copy the user pool issuer and app-client ID into the Core API environment:

   ```text
   Authentication__Jwt__Authority=https://cognito-idp.<region>.amazonaws.com/<user-pool-id>
   Authentication__Jwt__Audience=<app-client-id>
   ```

9. Test sign-up, verification, sign-in, password reset, API authorization, revoked workspace denial, and email delivery using a test address.

## Deployment secrets and boundaries

- Store Cognito configuration and production database credentials in AWS Secrets Manager or ECS task secrets, never Git or `.env` files.
- The browser stores only its user session/token according to the selected web framework's secure session approach; it never receives database credentials or AWS administrative credentials.
- The Core API accepts Cognito **access tokens** only and must enforce `token_use=access` before production launch.
- Cognito authentication alone does not grant access to customer data. KareerOps membership and role checks remain the final authorization decision.

## Deferred decisions

- managed support-mailbox provider;
- optional MFA requirement after sign-in flow testing;
- custom Cognito hosted domain versus application-owned sign-in pages;
- Route 53 DNS hosting versus retaining Namecheap DNS.
