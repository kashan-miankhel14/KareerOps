# Kubernetes and Helm

## Purpose

Kubernetes is a deployment target and learning showcase, not an MVP prerequisite.

It becomes a production option only after the simpler deployment has clear scale, availability, or operations requirements that justify its cost and maintenance.

## Resources

- Deployment;
- Service;
- Ingress/Gateway;
- ConfigMap;
- Secret references;
- HPA;
- CronJob/Job;
- PodDisruptionBudget for important services;
- NetworkPolicy where supported.

## Helm

Use one umbrella chart or a small set of reusable service charts. Keep environment differences in values files.

## Probe standard

- liveness: process is healthy;
- readiness: service can handle traffic;
- startup: for slow-starting services when needed.
