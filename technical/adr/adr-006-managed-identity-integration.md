# ADR-006 · Managed identities and certificates instead of client secrets

| Field | Value |
|---|---|
| Status | Accepted |
| Date | 2026-02-18 |
| Deciders | Security architect, integration architect |

## Context
Integration app registrations used client secrets stored in pipeline variables and configuration files. Two secrets expired unnoticed and caused outages, and one was found in a Git history.

## Decision
Azure workloads authenticate to Dataverse and F&O with **managed identities**, and plug-ins that call Azure use Power Platform managed identity. Where a managed identity is not possible, use **certificate credentials** stored in Key Vault with automated rotation. Client secrets are prohibited for new integrations. Secret scanning is enforced in all repositories.

## Consequences
- **Positive:** no secret sprawl, no expiry outages.
- **Negative:** migration effort for existing integrations.

*Engineer Verduga*
