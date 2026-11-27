# ADR-002 · Zone-based environment strategy with Managed Environments

| Field | Value |
|---|---|
| Status | Accepted |
| Date | 2026-02-02 |
| Deciders | Platform owner, security architect |

## Context
The tenant has 140 environments, many created by trials, and a default environment holding 900 apps and flows with no ownership. Auditors flagged uncontrolled data movement through personal flows.

## Options considered
1. **Lock down creation entirely**: stops innovation and drives shadow IT.
2. **Leave it open and monitor**: the risk remains.
3. **Three zones** (personal productivity, departmental, enterprise), with environment routing, Managed Environments and DLP per zone.

## Decision
Option 3. New makers are routed to personal developer environments. Promotion to departmental or enterprise zones goes through an intake request. All non-default environments are Managed Environments inside environment groups with rules.

## Consequences
- **Positive:** clear ownership, risk-proportionate controls, a measurable governance posture.
- **Negative:** Managed Environments require premium licensing for users of those environments.
- **Follow-up:** clean up the default environment over 90 days with business justification requests.

*Engineer Verduga*
