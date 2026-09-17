# AI Governance and Evaluation

## AI run record

Store:

- use case;
- provider/model;
- prompt version;
- schema version;
- token counts;
- latency;
- cost estimate;
- success/failure;
- correction signal where available.
- tenant and owner context;
- source-data classification and redaction outcome.

## Evaluation suites

Maintain datasets for:

1. job classification;
2. skill extraction;
3. experience requirement extraction;
4. eligibility concern extraction;
5. recruiter email classification;
6. resume factual-grounding checks;
7. duplicate/semantic similarity thresholds.

## Release gate

Prompt/model changes must not ship if they materially reduce:

- schema-valid output rate;
- factual grounding;
- critical requirement recall;
- classification precision for high-impact categories.

## Hallucination policy

A fabricated candidate fact is a critical severity defect.

## Human correction loop

User edits can be captured as evaluation examples, but should not silently retrain or modify canonical evidence.

## Provider controls

Before a provider is enabled for production, document where it processes data, retention/training terms, available privacy controls, and the data classes it may receive. Production prompts use the minimum necessary candidate and opportunity data. Customer content is never used to train KareerOps models without separate, explicit consent and a documented legal basis.
