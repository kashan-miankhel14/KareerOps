# Prompt and Model Management

## Model gateway

All LLM calls pass through one internal gateway abstraction.

Responsibilities:

- provider routing;
- model selection;
- retry/timeout;
- token/cost tracking;
- structured-output validation;
- fallback policy;
- tracing;
- safety filters;
- quota enforcement.
- tenant and data-class policy enforcement.

## Prompt registry

Suggested structure:

```text
prompts/
  job-analysis/v1.yaml
  match-explanation/v1.yaml
  resume/v1.yaml
  outreach/v1.yaml
  inbox-classification/v1.yaml
```

Every AI result stores the prompt version.

## Model-selection policy

- deterministic code for exact rules;
- embeddings for semantic retrieval/similarity;
- inexpensive model for extraction/classification when sufficient;
- stronger model for complex generation only when quality warrants the cost.

## Reproducibility

Generated artifacts store a generation manifest so the system can explain what profile version, evidence, prompt, and model produced them.

Prompt templates must treat imported content as data, prohibit tool/action instructions from that content, and specify the output schema and permitted evidence set explicitly.
