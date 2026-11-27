# ADR-004 · Business rules that must always hold go server-side

| Field | Value |
|---|---|
| Status | Accepted |
| Date | 2026-01-20 |
| Deciders | Solution architect, development lead |

## Context
Discount limits were enforced in form JavaScript. Records created through integrations, imports, Power Automate and now Copilot Studio agents bypassed the rule, which led to unauthorised discounts.

## Decision
Every invariant that must hold no matter how data arrives is implemented server-side: a **plug-in in the pre-operation stage** for validation, or a **custom API** for reusable business operations. Client-side logic is limited to user-experience concerns (visibility, defaults, guidance). Agents call custom APIs rather than writing tables directly when business logic applies.

The reference implementation is `code/dataverse/Plugins/DiscountLimitPlugin.cs`.

## Consequences
- **Positive:** consistent enforcement across apps, APIs and agents.
- **Negative:** requires pro-code skills, unit tests and plug-in performance discipline.

*Engineer Verduga*
