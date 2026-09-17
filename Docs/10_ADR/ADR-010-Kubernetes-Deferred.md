# ADR-010-Kubernetes-Deferred — Do Not Require Kubernetes for Initial Hosted Deployment

**Status:** Accepted

## Decision
Use cost-effective containers for live portfolio deployment while maintaining Kubernetes/Helm as a supported target.

## Context
Avoids unnecessary cost and operations while preserving DevOps demonstration value.

## Consequences
Kubernetes can become primary later when justified by measured scale, availability, or operational requirements; the AWS credit window is not a reason to add it early.
