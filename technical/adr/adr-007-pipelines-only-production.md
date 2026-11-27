# ADR-007 · Production changes only through pipelines

| Field | Value |
|---|---|
| Status | Accepted |
| Date | 2026-01-08 |
| Deciders | Platform owner, release manager |

## Context
Hotfixes made directly in production created unmanaged layers that blocked later upgrades and could not be traced.

## Decision
Production environments receive **managed solutions through pipelines only**. Makers and developers have no customisation privileges in production. Emergency fixes follow the hotfix branch process through the same pipeline with an expedited approval.

## Consequences
- **Positive:** traceability; no active-layer conflicts; reproducible environments.
- **Negative:** emergency changes take minutes longer.

*Engineer Verduga*
