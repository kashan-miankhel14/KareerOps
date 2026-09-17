# Truth Layer and Evidence Provenance

## Purpose

The Truth Layer is the most important trust boundary in KareerOps. AI never receives permission to invent candidate facts.

## Data model

### Evidence
- id
- type
- source
- source_reference
- description
- status
- captured_at
- valid_from / valid_to
- metadata

### Claim
- id
- tenant_id / owner_user_id
- claim_type
- subject
- normalized_value
- status
- confidence

### ClaimEvidence
Many-to-many mapping between claims and evidence.

### Verification
Stores approver, method, timestamp, notes, and revocation history.

### GeneratedClaim
Stores exact wording used in a generated artifact and references the underlying claims.

### GenerationManifest
Stores artifact id, profile version, opportunity id, model/prompt versions, source claim ids, and timestamp.

## Claim policy examples

Employment duration must derive from verified date records.

Certification claims require verified certificate/manual record.

Technical skill claims may be supported by approved project evidence, approved employment evidence, verified certification, or manually approved candidate statement.

## Enforcement model

The Resume Agent does not decide whether a claim is permitted. It requests an allowlist from the Truth Layer, then generates only from that allowlist.

## User experience

Every generated resume bullet should support `View Evidence`, showing the facts and sources that allowed the sentence.

Claims and evidence may be visible to an advisor only through a workspace policy. A delegated viewer cannot verify, revoke, or use a claim in an external action unless a separately recorded candidate approval allows it.
